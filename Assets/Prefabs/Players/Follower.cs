using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Follower : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Movement")]
    [SerializeField] private float followDistance = 3f;
    [SerializeField] private float moveSpeed = 3f;

    [SerializeField] Animator _animator;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }
    public void SetTarget(Transform target)
    {
        this.target = target;
    }
    private void FixedUpdate()
    {
        if (target == null)
            return;

        Vector2 direction = (target.position - transform.position);
        float distance = direction.magnitude;

        if (distance > followDistance)
        {
            _rb.velocity = direction.normalized * moveSpeed;

            _animator.SetBool("walking", true);

        }
        else
        {
            _animator.SetBool("walking", false);
            _rb.velocity = Vector2.zero;
        }
        _animator.SetFloat("movementX", _rb.velocity.x);
        _animator.SetFloat("movementY", _rb.velocity.y);
        if ((_rb.velocity.x != 0 || _rb.velocity.y != 0))
        {
            _animator.SetFloat("lastX", _rb.velocity.x);
            _animator.SetFloat("lastY", _rb.velocity.y);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, followDistance);
    }
}