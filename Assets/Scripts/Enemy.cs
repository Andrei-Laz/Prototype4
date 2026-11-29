using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Speed;
    public Rigidbody EnemyRb;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyRb = GetComponent<Rigidbody>();
        Player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookDirection = (Player.transform.position - transform.position).normalized;    
        EnemyRb.AddForce(lookDirection * Speed);

        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
