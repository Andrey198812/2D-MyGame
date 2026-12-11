using UnityEngine;

public class Projectile : BaseProjectile
{
    protected override void Start()
    {
        base.Start();

        if (_invertX)
        {
            
            _direction *= -1;
        }
        else
        {
           
            var hero = FindObjectOfType<Hero>();
            if (hero != null)
            {
                var sr = hero.GetComponent<SpriteRenderer>();
                _direction = sr.flipX ? -1 : 1;
            }
        }
    }
}