using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{

    private EnemyRoaming enemyroaming;
    private Vector2 startPosition;
    [SerializeField]private float roamWidth = 2f;
    [SerializeField] private float roamHeight = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        enemyroaming = GetComponent<EnemyRoaming>();
        startPosition = transform.position;
    }

    void Start(){
        StartCoroutine(RoamDirection());
    }

    // Update is called once per frame
    public IEnumerator RoamDirection()
    {
        while(true){
        Vector2 targetPosition = GetRoamingPosition();
        enemyroaming.SetTargetPosition(targetPosition);
        yield return new WaitForSeconds(2f);
        }

        
    }

    public Vector2 GetRoamingPosition(){
          float randomX = Random.Range(
             startPosition.x - roamWidth,
             startPosition.x + roamWidth);

          float randomY = Random.Range(
             startPosition.y - roamHeight,
             startPosition.y + roamHeight);

          return new Vector2(randomX, randomY);

      

    }
}
