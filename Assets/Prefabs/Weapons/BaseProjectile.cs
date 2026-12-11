using UnityEngine;

public abstract class BaseProjectile : MonoBehaviour
{
    [SerializeField] protected float _speed = 10f;
    [SerializeField] protected bool _invertX; 

    protected Rigidbody2D _rigidbody;
    protected int _direction;

    protected virtual void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected virtual void Start()
    {
       
        _direction = transform.localScale.x > 0 ? 1 : -1;
    }

    protected virtual void FixedUpdate()
    {
        if (_rigidbody == null) return;

        var position = _rigidbody.position;
        position.x += _direction * _speed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(position);
    }
}