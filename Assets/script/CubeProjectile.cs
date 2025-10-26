using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class CubeProjectile : MonoBehaviour
{
    public float damage = 15f;
    public float lifeTime = 5f;
    public bool stickOnHit = false;    

    Rigidbody _rb;
    float _dieAt;
    ProjectileShooter _owner;          
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        _dieAt = Time.time + lifeTime;
    }

    public void SetOwner(ProjectileShooter owner) => _owner = owner;

    void Update()
    {
        if (Time.time >= _dieAt)
            Recycle();
    }
    void FixedUpdate()
    {
        // 讓模型朝向飛行方向（避免看起來「垂直的線」）
        var v = _rb.linearVelocity;
        if (v.sqrMagnitude > 0.0001f)
            _rb.MoveRotation(Quaternion.LookRotation(v.normalized, Vector3.up));
    }
    void OnCollisionEnter(Collision col)
    {
        //var d = col.collider.GetComponent<Destructible>();
        //if (d != null)
        //    d.TakeDamage(damage, col.GetContact(0).point, _rb.linearVelocity);

        if (stickOnHit)
        {
            _rb.isKinematic = true;
            transform.SetParent(col.collider.transform, true);
            Invoke(nameof(Recycle), 1.5f);
        }
        else
        {
            Recycle(); 
        }
    }

    void Recycle()
    {
        _rb.isKinematic = false;
        transform.SetParent(null, true);
        if (!_owner)
            _owner = FindAnyObjectByType<ProjectileShooter>();
        if (_owner) _owner.Recycle(gameObject);
        else gameObject.SetActive(false);
    }
}
