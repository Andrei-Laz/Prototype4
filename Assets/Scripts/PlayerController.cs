using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions _controls;
    public float PlayerSpeed = 150f;
    private Rigidbody _playerRb;
    public GameObject FocalPoint;

    void Awake()
    {
        _controls = new InputSystem_Actions();
        _playerRb = GetComponent<Rigidbody>();
        FocalPoint = GameObject.Find("FocalPoint");
    }

    private void OnEnable()
    {
        _controls.Player.Enable();
        Debug.Log(_controls.Player.Move);
    }

    void Update()
    {
        Vector2 moveInput = _controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y;
        _playerRb.AddForce(FocalPoint.transform.forward * forwardInput * PlayerSpeed * Time.deltaTime);
    }
}
