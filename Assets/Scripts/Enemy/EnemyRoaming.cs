using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyRoaming : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    private Rigidbody2D rb;
    private Vector2 moveDir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDir *(moveSpeed *Time.fixedDeltaTime));
    }

    public void SetTargetPosition(Vector2 targetPosition)
    {
        moveDir = (targetPosition - rb.position).normalized;
    } 
}
