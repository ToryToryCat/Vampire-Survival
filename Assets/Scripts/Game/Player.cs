using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private RuntimeAnimatorController[] animatorControllers;

    private Vector2 inputVector;
    private float baseSpeed;

    private Rigidbody2D rigid;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Scanner scanner;
    private Hand[] hands;

    public Vector2 InputVector => inputVector;
    public Scanner Scanner => scanner;
    public Hand[] Hands => hands;
    public float CurrentSpeed => speed;
    public float BaseSpeed => baseSpeed;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        scanner = GetComponent<Scanner>();
        hands = GetComponentsInChildren<Hand>(true);
        baseSpeed = speed;
    }

    public void ConfigureForSession(int playerId)
    {
        float characterSpeedMultiplier = Character.GetSpeedMultiplier(playerId);
        speed = baseSpeed * characterSpeedMultiplier;

        if (animatorControllers != null && playerId < animatorControllers.Length)
        {
            animator.runtimeAnimatorController = animatorControllers[playerId];
        }

        animator.Rebind();
        animator.Update(0f);
        animator.SetFloat("Speed", 0f);
        spriteRenderer.flipX = false;

        foreach (Hand hand in hands)
        {
            if (hand != null)
            {
                hand.gameObject.SetActive(false);
            }
        }
    }

    public void ApplySpeedMultiplier(float multiplier)
    {
        speed = baseSpeed * multiplier;
    }

    public void OverrideSpeed(float absoluteSpeed)
    {
        speed = absoluteSpeed;
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.IsGameRunning)
        {
            return;
        }

        Vector2 nextVector = inputVector.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVector);
    }

    private void OnMove(InputValue value)
    {
        inputVector = value.Get<Vector2>();
        animator.SetFloat("Speed", inputVector.sqrMagnitude);

        if (!Mathf.Approximately(inputVector.x, 0f))
        {
            spriteRenderer.flipX = inputVector.x < 0f;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!GameManager.Instance.IsGameRunning)
        {
            return;
        }

        GameManager.Instance.ApplyPlayerDamage(10f * Time.deltaTime);
    }

    public void HandleDeath()
    {
        foreach (Hand hand in hands)
        {
            if (hand != null)
            {
                hand.gameObject.SetActive(false);
            }
        }

        animator.SetTrigger("Dead");
    }
}
