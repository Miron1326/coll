using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator;
    public string[] tagsToAnimateAndJumps;

    private float _playerSpeed = 8f;
    private float _playerJumpForce = 15f;

    private Rigidbody2D _rb;
    private Vector2 originalScale;
    private bool _playerJumped = false;
    private bool _jumpHolded;
    private bool isSquashing = false;
    private bool wasOnGround = false;
    private string typeUnderPlayer;

    private KeyCode _keyMovementLeft = KeyCode.A;
    private KeyCode _keyMovementRight = KeyCode.D;
    private KeyCode _keyJump = KeyCode.Space;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        //Анимации
        float moveX = 0f;
        if (Input.GetKey(_keyMovementLeft)) moveX = -1f;
        if (Input.GetKey(_keyMovementRight)) moveX = 1f;

        animator.SetFloat("Speed", Mathf.Abs(moveX));
        animator.SetBool("IsGrounded", IsGrounded());

        //Проверки

        bool isGrounded = IsGrounded();
        typeUnderPlayer = GetGroundUnderType();

        // ПРЫЖОК
        if (Input.GetKeyDown(_keyJump) && isGrounded)
        {

            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _playerJumpForce);

            switch (typeUnderPlayer)
            {
                case "Ground":
                    PlayerEvents.Jump();
                    break;
                case "Error":
                    PlayerEvents.JumpError();
                    break;
            }

            _playerJumped = true;

            if (!isSquashing)
            {
                StartCoroutine(JumpSquash());
            }
        }

        // ПРИЗЕМЛЕНИЕ
        if (isGrounded && !wasOnGround && !isSquashing)
        {
            StartCoroutine(LandingSquash());
        }

        wasOnGround = isGrounded;

        _jumpHolded = Input.GetKey(_keyJump);
    }

    private void FixedUpdate()
    {
        float moveX = 0f;
        animator.SetFloat("Speed", moveX);
        animator.SetBool("IsGrounded", IsGrounded());
        if (Input.GetKey(_keyMovementLeft)) moveX = -1f;
        if (Input.GetKey(_keyMovementRight)) moveX = 1f;

        _rb.linearVelocity = new Vector2(moveX * _playerSpeed, _rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        float radius = _jumpHolded ? 1f : 1.6f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            foreach (string tag in tagsToAnimateAndJumps)
            {
                if (hit.CompareTag(tag))
                {
                    _playerJumped = false;
                    return true;
                }
            }
        }
        return false;
    }

    private string GetGroundUnderType()
    {
        float radius = _jumpHolded ? 1f : 1.6f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            bool isValidTag = false;
            foreach (string tag in tagsToAnimateAndJumps)
            {
                if (hit.CompareTag(tag))
                {
                    isValidTag = true;
                    break;
                }
            }

            if (!isValidTag) continue;

            if (hit.transform.position.y < transform.position.y)
            {
                return hit.tag;
            }
        }

        return null;
    }

    System.Collections.IEnumerator JumpSquash()
    {
        isSquashing = true;

        float duration = 0.1f;
        float elapsed = 0f;
        Vector2 start = transform.localScale;
        Vector2 target = new Vector2(originalScale.x * 0.8f, originalScale.y * 1.2f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector2.Lerp(start, target, elapsed / duration);
            yield return null;
        }

        transform.localScale = originalScale;
        isSquashing = false;
    }

    System.Collections.IEnumerator LandingSquash()
    {
        isSquashing = true;

        float duration = 0.08f;

        //Сжатие
        float elapsed = 0f;
        Vector2 start = transform.localScale;
        Vector2 target = new Vector2(originalScale.x * 1.3f, originalScale.y * 0.7f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector2.Lerp(start, target, elapsed / duration);
            yield return null;
        }
        transform.localScale = target;

        //Расжатие
        elapsed = 0f;
        start = transform.localScale;
        target = new Vector2(originalScale.x * 0.85f, originalScale.y * 1.15f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector2.Lerp(start, target, elapsed / duration);
            yield return null;
        }
        transform.localScale = target;

        //Возврат
        elapsed = 0f;
        start = transform.localScale;
        target = originalScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector2.Lerp(start, target, elapsed / duration);
            yield return null;
        }
        transform.localScale = originalScale;

        isSquashing = false;
    }
}