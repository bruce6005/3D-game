using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class attacker : MonoBehaviour
{
    [Header("Target")]
    public Transform player;                 // Spawner 指派
    public bool faceMoveDirection = true;

    [Header("Movement")]
    public float moveSpeed = 10f;
    public bool useRigidbody = false;
    public Rigidbody rb;

    [Header("Fire")]
    public GameObject projectilePrefab;      // CubeProjectile prefab
    public Transform muzzle;
    public float projectileSpeed = 40f;
    public float fireInterval = 0.6f;
    public float firstFireDelay = 0.1f;

    [Header("Lifetime")]
    public float autoDestroyAfter = 20f;

    Vector3 _moveDir;
    bool _started;

    void Start()
    {
        Vector3 targetPos = (player != null) ? player.position : (transform.position + transform.forward * 10f);
        _moveDir = (targetPos - transform.position).normalized;
        if (_moveDir.sqrMagnitude < 1e-6f) _moveDir = transform.forward;

        if (faceMoveDirection)
            transform.rotation = Quaternion.LookRotation(_moveDir, Vector3.up);

        if (projectilePrefab != null)
            StartCoroutine(FireLoop());

        if (autoDestroyAfter > 0f)
            Destroy(gameObject, autoDestroyAfter);

        _started = true;
    }

    void Update()
    {
        if (!_started) return;

        if (!useRigidbody)
            transform.position += _moveDir * moveSpeed * Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (!_started || !useRigidbody || rb == null) return;
        rb.linearVelocity = _moveDir * moveSpeed; // 用新版 linearVelocity
    }

    IEnumerator FireLoop()
    {
        if (firstFireDelay > 0f)
            yield return new WaitForSeconds(firstFireDelay);

        while (true)
        {
            FireOnce();
            yield return new WaitForSeconds(fireInterval);
        }
    }

    void FireOnce()
    {
        if (projectilePrefab == null) return;

        Transform spawnTf = muzzle != null ? muzzle : transform;

        GameObject go = Instantiate(projectilePrefab, spawnTf.position, spawnTf.rotation);

        // 設 owner 讓子彈能回收
        var cp = go.GetComponent<CubeProjectile>();
        if (cp != null)
            cp.SetOwner(null); // 沒有 pool 系統時可設 null

        var rb = go.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = spawnTf.forward * projectileSpeed; // linearVelocity 新 API
    }
}
