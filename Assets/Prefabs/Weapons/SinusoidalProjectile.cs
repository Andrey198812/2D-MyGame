using UnityEngine;

public class SinusoidalProjectile : BaseProjectile
{
    [SerializeField] private float _frequency = 1f;
    [SerializeField] private float _amplitude = 1f;

    private float _originalY;
    private float _time;

    protected override void Start()
    {
        base.Start(); 

       
        if (_invertX)
        {
            _direction *= -1;
        }

        _originalY = _rigidbody.position.y;
    }

    protected override void FixedUpdate()
    {
        var position = _rigidbody.position;

        
        position.x += _direction * _speed * Time.fixedDeltaTime;

        
        position.y = _originalY + Mathf.Sin(_time * _frequency) * _amplitude;

        _rigidbody.MovePosition(position);

        _time += Time.fixedDeltaTime;
    }
}