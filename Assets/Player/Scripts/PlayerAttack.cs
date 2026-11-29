using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackCooldown = 0.35f;
    private float nexAttackTime = 0f;
    public Transform attackPoint;
    public float attackRange = 0.8f;
    public LayerMask enemyLayer;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (attackPoint != null)
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float offsetX = Mathf.Abs(attackPoint.localPosition.x);

            if (moveX > 0f)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = false;
                }
                attackPoint.localPosition = new Vector3(offsetX, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
            else if (moveX < 0f)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = true;
                }
                attackPoint.localPosition = new Vector3(-offsetX, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nexAttackTime)
        {
            nexAttackTime = Time.time + attackCooldown;
            Debug.Log("Atacar");

            if (attackPoint != null)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
                foreach (Collider2D hit in hits)
                {
                    Debug.Log("Golpeo a: " + hit.name);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}