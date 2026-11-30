using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] InputAction moveAction;

    [SerializeField] InputAction hideAction;

    [SerializeField] InputAction stepAction;

    public InputAction MoveAction => moveAction;

    public InputAction HideAction => hideAction;

    public InputAction StepAction => stepAction;

    void OnEnable()
    {
        moveAction.Enable();
        hideAction.Enable();
        stepAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        hideAction.Disable();
        stepAction.Disable();
    }
}
