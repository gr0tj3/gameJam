using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject player;
    public float bulletSpeed = 10f;
    public GameObject bullet;
    public Transform shootPoint;

    public LayerMask targetMask;

    public float timer = 0f;
    public float waitTime = 1f;

    //public ScoreManager script;
    //public System.Action onDeath;


    void Update()
    {
        Vector3 dir = (player.transform.position - transform.position).normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, Mathf.Infinity, targetMask);

        Debug.DrawRay(transform.position, transform.up, Color.red);

        if (hit.collider.CompareTag("Player"))
        {
            timer += Time.deltaTime;

            if (timer > waitTime)
            {
                OnShoot();
                timer = 0f;
            }
        }
        else
        {
            // Can't see player
        }

    }

    public void OnShoot()
    {
        GameObject Bullet = Instantiate(bullet, shootPoint.position, shootPoint.rotation);
        Bullet.GetComponent<Rigidbody2D>().AddForce(Bullet.transform.up * bulletSpeed, ForceMode2D.Impulse);
        Destroy(Bullet, 3f);
    }
}
