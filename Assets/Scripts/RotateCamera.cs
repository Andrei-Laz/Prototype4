using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    private InputSystem_Actions _controls;
    public float rotationSpeed = 150f;
    
    void Awake()
    {
        _controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _controls.Player.Enable();
        Debug.Log(_controls.Player.Move);
    }

    void Update()
    {
        Vector2 moveInput = _controls.Player.Move.ReadValue<Vector2>();
        float horizontalInput = moveInput.x;
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}
