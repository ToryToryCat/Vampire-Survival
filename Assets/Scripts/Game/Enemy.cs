using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public RuntimeAnimatorController[] animCon;

    private Rigidbody2D target;
    private Rigidbody2D rigid;
    private Collider2D coll;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private WaitForFixedUpdate waitForFixedUpdate;

    private float speed;
    private float health;
    private float maxHealth;

    private bool isLive;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        waitForFixedUpdate = new WaitForFixedUpdate();
    }

    private void OnEnable()
    {
        isLive = true;
        coll.enabled = true;
        rigid.simulated = true;
        spriteRenderer.sortingOrder = 2;
        animator.SetBool("Dead", false);
        health = maxHealth;

        if (GameManager.Instance?.Player != null)
        {
            target = GameManager.Instance.Player.GetComponent<Rigidbody2D>();
        }
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.IsGameRunning)
        {
            return;
        }

        if (!isLive || animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"))
        {
            return;
        }

        if (target == null)
        {
            return;
        }

        Vector2 direction = target.position - rigid.position;
        Vector2 nextVector = direction.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVector);
        rigid.linearVelocity = Vector2.zero;
    }

    private void LateUpdate()
    {
        if (!GameManager.Instance.IsGameRunning || !isLive || target == null)
        {
            return;
        }

        spriteRenderer.flipX = target.position.x < rigid.position.x;
    }

    public void Init(SpawnData data)
    {
        if (animCon != null && data.spriteType < animCon.Length)
        {
            animator.runtimeAnimatorController = animCon[data.spriteType];
        }

        speed = data.speed;
        maxHealth = data.health;
        health = data.health;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isLive || !collision.CompareTag("Bullet"))
        {
            return;
        }

        Bullet bullet = collision.GetComponent<Bullet>();
        health -= bullet.damage;
        StartCoroutine(KnockBack());

        if (health > 0f)
        {
            animator.SetTrigger("Hit");
            AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Hit);
        }
        else
        {
            StartCoroutine(Dead());
        }
    }

    private IEnumerator KnockBack()
    {
        yield return waitForFixedUpdate;

        if (GameManager.Instance?.Player == null)
        {
            yield break;
        }

        Vector3 playerPosition = GameManager.Instance.Player.transform.position;
        Vector3 direction = transform.position - playerPosition;
        rigid.AddForce(direction.normalized * 3f, ForceMode2D.Impulse);
    }

    private IEnumerator Dead()
    {
        isLive = false;
        coll.enabled = false;
        rigid.simulated = false;
        spriteRenderer.sortingOrder = 1;
        animator.SetBool("Dead", true);

        GameManager.Instance.RegisterEnemyDefeat(1);

        if (GameManager.Instance.IsGameRunning)
        {
            AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Dead);
        }

        yield return new WaitForSeconds(1f);

        gameObject.SetActive(false);
    }
}
