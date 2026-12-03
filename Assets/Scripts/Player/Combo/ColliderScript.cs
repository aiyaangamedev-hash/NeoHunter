using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class ColliderScript : MonoBehaviour
{

    [SerializeField] private int damageAmount = 4;
  
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.GetComponent<EnemyHealth>()){
            EnemyHealth enemyhealth = other.gameObject.GetComponent<EnemyHealth>();
            enemyhealth.OntakingDamage(damageAmount);       
        }
            
    }

}
