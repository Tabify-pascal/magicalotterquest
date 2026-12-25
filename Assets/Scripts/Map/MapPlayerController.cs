using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class MapPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 2f;

    [Header("Position")]
    [SerializeField] private Vector3 positionOffset =
        new Vector3(0f, 0.2f, 0f);

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public bool IsMoving { get; private set; }

    private static readonly int MoveX =
        Animator.StringToHash("MoveX");

    private static readonly int MoveY =
        Animator.StringToHash("MoveY");

    private static readonly int Moving =
        Animator.StringToHash("IsMoving");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position + positionOffset;
    }

    public void MoveTo(Vector3 destination, Action onArrival)
    {
        if (IsMoving)
            return;

        StartCoroutine(
            MoveRoutine(destination + positionOffset, onArrival)
        );
    }

    private IEnumerator MoveRoutine(
        Vector3 destination,
        Action onArrival
    )
    {
        IsMoving = true;

        Vector3 direction =
            (destination - transform.position).normalized;

        SetWalkingDirection(direction);

        animator.SetBool(Moving, true);

        while (Vector3.Distance(
            transform.position,
            destination
        ) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = destination;

        animator.SetBool(Moving, false);

        IsMoving = false;

        onArrival?.Invoke();
    }

    private void SetWalkingDirection(Vector3 direction)
    {
        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            // Horizontal movement.
            spriteRenderer.flipX = direction.x < 0;

            animator.SetFloat(MoveX, Mathf.Sign(direction.x));
            animator.SetFloat(MoveY, 0f);
        }
        else
        {
            // Vertical movement.
            spriteRenderer.flipX = false;

            animator.SetFloat(MoveX, 0f);
            animator.SetFloat(MoveY, Mathf.Sign(direction.y));
        }
    }
}