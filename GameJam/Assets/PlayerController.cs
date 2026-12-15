using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction mousePositionAction;

    private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector3 moveInput;
    private Vector2 mousePosition;

    public Transform ShootPoint;

    public GameObject bullet;
    public float bulletSpeed;

    public GameObject Container;

    //public System.Action onDeath;

    //public int health = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }


    public void OnMove(InputAction.CallbackContext ctx)
    {
        {
            moveInput = ctx.ReadValue<Vector2>();
        }
    }

    public void OnShoot(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            shoot();
        }
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            Debug.Log("I interact");
        }
    }

    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            Debug.Log("pauses");
        }
    }

    public void MousePosition(InputAction.CallbackContext ctx)
    {
        if (Camera.main != null)
        {
            mousePosition = Camera.main.ScreenToWorldPoint(ctx.ReadValue<Vector2>());

            Vector2 dir = mousePosition - (Vector2)transform.position;
            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    public void shoot()
    {
        GameObject bulletRef = Instantiate(bullet, ShootPoint.position, transform.rotation);

        Rigidbody2D rb = bulletRef.GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * bulletSpeed;
    }
}
