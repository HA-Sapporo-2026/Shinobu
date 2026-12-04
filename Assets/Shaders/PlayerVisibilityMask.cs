
using UnityEngine;

public class PlayerVisibilityMask : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rayOrigin;
    [SerializeField] private Material fullscreenMaterial;

    [Header("Raycast")]
    [SerializeField] private LayerMask wallLayers;

    [SerializeField, Min(0.1f)]
    private float viewDistance = 30f;

    [SerializeField]
    private float rayHeight = 0.2f;

    [SerializeField, Range(32, 256)]
    private int rayCount = 256;

    [SerializeField, Min(0f)]
    private float boundaryPadding = 0.25f;

    [Header("Texture")]
    [SerializeField, Range(64, 256)]
    private int textureSize = 256;

    [SerializeField, Range(0.02f, 0.2f)]
    private float updateInterval = 0.02f;

    [SerializeField, Min(0f)]
    private float rayChangeThreshold = 0.005f;

    [Header("Debug")]
    [SerializeField]
    private bool debugShowAllMask = false;

    // テクスチャの各ピクセルに対応する情報
    private struct PixelLookup
    {
        public float distanceSq;
        public float rayT;
        public int rayIndex;
        public bool insideCircle;
    }

    private PixelLookup[] pixelLookup;

    // Ray関連
    private Vector3[] rayDirections;
    private float[] rayDistances;
    private float[] lastUploadedRayDistances;

    // Texture関連
    private Texture2D visibilityTexture;
    private byte[] maskBytes;
    private Color32[] fallbackPixels;

    private bool useR8;

    private bool hasUploadedMask;
    private bool previousDebugMode;

    private float nextUpdateTime;

    private static readonly int VisibilityMaskID =
        Shader.PropertyToID("_VisibilityMask");

    private static readonly int CenterRadiusID =
        Shader.PropertyToID("_VisibilityCenterRadius");

    private static readonly Color32 VisibleColor =
        new Color32(255, 255, 255, 255);

    private static readonly Color32 HiddenColor =
        new Color32(0, 0, 0, 255);

    private void Awake()
    {
        if (rayOrigin == null)
            rayOrigin = transform;

        rayCount = Mathf.Max(8, rayCount);
        textureSize = Mathf.Max(16, textureSize);

        CreateRayData();
        CreatePixelLookup();
        CreateTexture();
    }

    // 毎フレーム実行
    private void LateUpdate()
    {
        if (rayOrigin == null ||
            fullscreenMaterial == null ||
            visibilityTexture == null)
        {
            return;
        }

        Vector3 position = rayOrigin.position;

        // 中心座標は毎フレーム更新する
        // これによりプレイヤーの移動に遅れず追従する
        fullscreenMaterial.SetVector(
            CenterRadiusID,
            new Vector4(
                position.x,
                position.z,
                viewDistance,
                0f
            )
        );

        // RaycastとTextureの更新頻度を制限
        if (Time.unscaledTime < nextUpdateTime)
            return;

        nextUpdateTime =
            Time.unscaledTime + updateInterval;

        // Raycastを更新
        UpdateRaycasts(position);

        // 前回から視界が変化したか確認
        bool debugChanged =
            previousDebugMode != debugShowAllMask;

        bool rayChanged =
            HasRayDistancesChanged();

        // Debug表示中は、切り替わったときだけTextureを更新
        if (debugShowAllMask)
        {
            if (hasUploadedMask && !debugChanged)
                return;
        }
        else
        {
            // 視界に変化がなければTextureを更新しない
            if (hasUploadedMask &&
                !debugChanged &&
                !rayChanged)
            {
                return;
            }
        }

        // 視界マスクを生成
        UpdateMask();

        // TextureをGPUに転送
        UploadTexture();

        // 今回のRaycast結果を保存
        for (int i = 0; i < rayCount; i++)
        {
            lastUploadedRayDistances[i] =
                rayDistances[i];
        }

        previousDebugMode = debugShowAllMask;
        hasUploadedMask = true;
    }

    // --------------------------------------------------
    // Rayの初期化
    // --------------------------------------------------

    private void CreateRayData()
    {
        rayDirections = new Vector3[rayCount];

        rayDistances = new float[rayCount];

        lastUploadedRayDistances =
            new float[rayCount];

        for (int i = 0; i < rayCount; i++)
        {
            float angle =
                2f * Mathf.PI * i / rayCount;

            rayDirections[i] = new Vector3(
                Mathf.Cos(angle),
                0f,
                Mathf.Sin(angle)
            );

            rayDistances[i] = viewDistance;

            lastUploadedRayDistances[i] = -1f;
        }
    }

    // --------------------------------------------------
    // ピクセル情報を事前計算
    // --------------------------------------------------

    private void CreatePixelLookup()
    {
        int pixelCount =
            textureSize * textureSize;

        pixelLookup =
            new PixelLookup[pixelCount];

        for (int y = 0; y < textureSize; y++)
        {
            float localZ =
                ((y + 0.5f) / textureSize * 2f - 1f)
                * viewDistance;

            for (int x = 0; x < textureSize; x++)
            {
                float localX =
                    ((x + 0.5f) / textureSize * 2f - 1f)
                    * viewDistance;

                int index =
                    y * textureSize + x;

                float distanceSq =
                    localX * localX +
                    localZ * localZ;

                PixelLookup lookup = new PixelLookup();

                lookup.distanceSq = distanceSq;

                lookup.insideCircle =
                    distanceSq <=
                    viewDistance * viewDistance;

                if (lookup.insideCircle)
                {
                    // 角度計算は最初の1回だけ
                    float angle =
                        Mathf.Atan2(localZ, localX);

                    if (angle < 0f)
                        angle += Mathf.PI * 2f;

                    float rayPosition =
                        angle / (Mathf.PI * 2f)
                        * rayCount;

                    lookup.rayIndex =
                        Mathf.FloorToInt(rayPosition);

                    lookup.rayIndex =
                        Mathf.Clamp(
                            lookup.rayIndex,
                            0,
                            rayCount - 1
                        );

                    lookup.rayT =
                        rayPosition -
                        Mathf.Floor(rayPosition);
                }

                pixelLookup[index] = lookup;
            }
        }
    }

    // --------------------------------------------------
    // Texture生成
    // --------------------------------------------------

    private void CreateTexture()
    {
        // R8が使用できれば1チャンネルTextureを使用する
        // 使用できない環境ではRGBA32にフォールバック
        useR8 =
            SystemInfo.SupportsTextureFormat(
                TextureFormat.R8
            );

        TextureFormat format =
            useR8
                ? TextureFormat.R8
                : TextureFormat.RGBA32;

        visibilityTexture = new Texture2D(
            textureSize,
            textureSize,
            format,
            false,
            true
        );

        visibilityTexture.name =
            "PlayerVisibilityMask";

        visibilityTexture.filterMode =
            FilterMode.Bilinear;

        visibilityTexture.wrapMode =
            TextureWrapMode.Clamp;

        int pixelCount =
            textureSize * textureSize;

        if (useR8)
        {
            maskBytes = new byte[pixelCount];
        }
        else
        {
            fallbackPixels =
                new Color32[pixelCount];
        }

        // ShaderにTextureを設定
        if (fullscreenMaterial != null)
        {
            fullscreenMaterial.SetTexture(
                VisibilityMaskID,
                visibilityTexture
            );
        }

        // 初期状態は黒
        UploadTexture();
    }

    // --------------------------------------------------
    // Raycast
    // --------------------------------------------------

    private void UpdateRaycasts(Vector3 position)
    {
        Vector3 rayStart =
            position + Vector3.up * rayHeight;

        for (int i = 0; i < rayCount; i++)
        {
            Vector3 direction =
                rayDirections[i];

            if (Physics.Raycast(
                rayStart,
                direction,
                out RaycastHit hit,
                viewDistance,
                wallLayers,
                QueryTriggerInteraction.Ignore))
            {
                rayDistances[i] = Mathf.Min(
                    hit.distance + boundaryPadding,
                    viewDistance
                );
            }
            else
            {
                rayDistances[i] = viewDistance;
            }
        }
    }

    // --------------------------------------------------
    // Raycast結果の変化確認
    // --------------------------------------------------

    private bool HasRayDistancesChanged()
    {
        for (int i = 0; i < rayCount; i++)
        {
            if (Mathf.Abs(
                rayDistances[i] -
                lastUploadedRayDistances[i]
            ) > rayChangeThreshold)
            {
                return true;
            }
        }

        return false;
    }

    // --------------------------------------------------
    // 視界マスク生成
    // --------------------------------------------------

    private void UpdateMask()
    {
        int pixelCount =
            textureSize * textureSize;

        // デバッグ用：全範囲を白くする
        if (debugShowAllMask)
        {
            for (int i = 0; i < pixelCount; i++)
            {
                WritePixel(i, true);
            }

            return;
        }

        for (int i = 0; i < pixelCount; i++)
        {
            PixelLookup lookup =
                pixelLookup[i];

            bool visible = false;

            if (lookup.insideCircle)
            {
                int rayIndex =
                    lookup.rayIndex;

                int nextIndex =
                    (rayIndex + 1) % rayCount;

                // 隣接するRayの距離を補間
                float boundaryDistance =
                    Mathf.Lerp(
                        rayDistances[rayIndex],
                        rayDistances[nextIndex],
                        lookup.rayT
                    );

                visible =
                    lookup.distanceSq <=
                    boundaryDistance * boundaryDistance;
            }

            WritePixel(i, visible);
        }
    }

    // --------------------------------------------------
    // ピクセル書き込み
    // --------------------------------------------------

    private void WritePixel(int index, bool visible)
    {
        if (useR8)
        {
            maskBytes[index] =
                visible ? (byte)255 : (byte)0;
        }
        else
        {
            fallbackPixels[index] =
                visible ? VisibleColor : HiddenColor;
        }
    }

    // --------------------------------------------------
    // TextureをGPUに転送
    // --------------------------------------------------

    private void UploadTexture()
    {
        if (useR8)
        {
            visibilityTexture.SetPixelData<byte>(
                maskBytes,
                0
            );
        }
        else
        {
            visibilityTexture.SetPixelData<Color32>(
                fallbackPixels,
                0
            );
        }

        // GPUに反映
        visibilityTexture.Apply(false, false);
    }

    // --------------------------------------------------
    // Gizmos
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        if (rayOrigin == null)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < rayCount; i++)
        {
            float angle =
                2f * Mathf.PI * i / rayCount;

            Vector3 direction = new Vector3(
                Mathf.Cos(angle),
                0f,
                Mathf.Sin(angle)
            );

            float distance =
                rayDistances != null &&
                i < rayDistances.Length
                    ? rayDistances[i]
                    : viewDistance;

            Vector3 start =
                rayOrigin.position +
                Vector3.up * rayHeight;

            Gizmos.DrawLine(
                start,
                start + direction * distance
            );
        }
    }

    // --------------------------------------------------
    // 破棄処理
    // --------------------------------------------------

    private void OnDestroy()
    {
        if (visibilityTexture != null)
        {
            Destroy(visibilityTexture);
        }
    }
}
