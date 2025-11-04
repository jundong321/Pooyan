using Unity.VisualScripting;
using UnityEngine;

public class Arrrow : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        // Destroy when off screen
        if (transform.position.x > 10f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Balloon"))
        {
            Destroy(gameObject);
            // Handle damage in enemy/balloon scripts
            other.GetComponent<Balloon>().Hit();
        }
    }
}
