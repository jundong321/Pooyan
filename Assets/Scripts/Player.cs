using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject arrowPrefab;
    public Transform shootPoint;
    public float shootCooldown = 1f;

    private float lastShootTime = -1f;
    private bool canShoot = true;

    private Vector2 movementInput;

    void Update()
    {
        // Movement using input value
        Vector3 move = new Vector2(0, movementInput.y) * moveSpeed * Time.deltaTime;
        transform.Translate(move);
        
        // Keep player in screen bounds
        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, -4f, 4f);
        transform.position = pos;
    }

    public void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    private void OnAttack(InputValue value)
    {
        if (canShoot && Time.time > lastShootTime + shootCooldown)
        {
            Shoot();
            lastShootTime = Time.time;
        }
    }

    private void Shoot()
    {
        Instantiate(arrowPrefab, shootPoint.position, Quaternion.identity);
    }
}
