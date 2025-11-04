using UnityEngine;

public class Balloon : MonoBehaviour
{
    public float moveSpeed = 2f;

    void Start()
    {
        moveSpeed += Random.Range(-0.5f, 0.5f);
    }


    void Update()
    {
        // Keep moving up
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        // Destroy when off screen
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    public void Hit()
    {
        Destroy(gameObject);
        GameManager.Instance.AddScore(100);
    }
}
