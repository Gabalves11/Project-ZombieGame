using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Entity : MonoBehaviour
{
    [SerializeField] private float StartingHealth;
    private float health;

    public float Health
    {
        get 
        { 
            return health; 
        }
        set
        {
            health = value;
            Debug.Log(Health);

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    
    void Start()
    {
        health = StartingHealth;
    }

}
