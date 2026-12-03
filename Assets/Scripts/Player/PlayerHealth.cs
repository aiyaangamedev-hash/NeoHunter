using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private int maxhealth;
   private int currentHealth;
   private Flash flash;

   private void Awake(){
    flash = GetComponent<Flash>();
   }

   private void Start(){
    currentHealth = maxhealth;
   }

   private void OnTriggerStay2D(Collider2D other){
    EnemyAI enemy = other.gameObject.GetComponent<EnemyAI>();

    if(enemy){
        
        TakeDamage(3);
        StartCoroutine(flash.flashrouting());

    }  
   }

    private void TakeDamage(int damage){
        currentHealth-=damage;
    }
   
}
