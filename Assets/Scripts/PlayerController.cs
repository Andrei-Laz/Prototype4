using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions _controls;
    public float PlayerSpeed = 150f;
    private Rigidbody _playerRb;
    public GameObject FocalPoint;
    public bool HasPowerup;
    private float PowerupStrength = 15.0f;
    public GameObject PowerupIndicator;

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

        PowerupIndicator.gameObject.transform.position = transform.position + new Vector3(0, -0.54f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            HasPowerup = true;
            PowerupIndicator.gameObject.SetActive(true);
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && HasPowerup)
        {
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = (collision.gameObject.transform.position - transform.position);

            Debug.Log("Player collided with: " + collision.gameObject.name + " with powerup set to " + HasPowerup);

            enemyRigidbody.AddForce(awayFromPlayer * PowerupStrength, ForceMode.Impulse);
        }
    }

    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        HasPowerup = false;
        PowerupIndicator.gameObject.SetActive(false);
    }
}