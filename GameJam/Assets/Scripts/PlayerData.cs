using System;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public GameObject Enemy;
    public GameObject Healing;
    private int PlayerDamage = 25;
    private int Playerhealth = 100;
    private int EnemyHealth = 100;
    private int EnemyDamage = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (EnemyHealth <= 0)
        {
            Destroy(Enemy);
            Debug.Log("killed");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("hit");
            EnemyHealth -= PlayerDamage;
            Debug.Log("Enemy Health: " + EnemyHealth);
            Playerhealth -= EnemyDamage;
            Debug.Log("Player Health: " + Playerhealth);

        }

        else if(collision.gameObject.CompareTag("Healing"))
        {
            Destroy(Healing);
            Playerhealth += 25;
            Debug.Log("Healed");
            Debug.Log("Player health: " + Playerhealth);


        }

       
    }

}
