using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private int StartingHealth = 3;
    private int CurrentHealth;
    private Flash flash;

    private void Awake(){
        flash = GetComponent<Flash>();
    }

    private void Start(){
        CurrentHealth = StartingHealth;
    }

    public void OntakingDamage(int damage){
        Debug.Log("Damage received!");
        CurrentHealth-=damage;
        
        StartCoroutine(flash.flashrouting());
        StartCoroutine(checkDeath());
        

    }

    private IEnumerator checkDeath(){
        yield return new WaitForSeconds(flash.gettimeforede());
        DetectDeath();
    }
    private void DetectDeath(){
        if(CurrentHealth <= 0f){
            Destroy(gameObject);
            Debug.Log("Death");
        }
    }

}
