using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ProjectileShooter : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;                    
    public Transform muzzle;              

    [Header("Projectile")]
    public GameObject projectilePrefab;   
    public float initialSpeed = 90f;
    public float fireCooldown = 0.1f;
    public int poolSize = 50;

    [Header("Spread & Aim")]
    public float spreadDeg = 0f;          
    public Transform aimForwardFrom;      

    float _nextFire;
    Queue<GameObject> _pool;

    void Awake()
    {
        if (!cam) cam = Camera.main;
        if (!aimForwardFrom) aimForwardFrom = cam ? cam.transform : transform;

        _pool = new Queue<GameObject>(poolSize);
        for (int i = 0; i < poolSize; i++)
        {
            var go = Instantiate(projectilePrefab);
            go.SetActive(false);
            _pool.Enqueue(go);
        }
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            TryFire();
    }

    void TryFire()
    {
        if (Time.time < _nextFire) return;
        _nextFire = Time.time + fireCooldown;

        Vector3 origin = muzzle ? muzzle.position
                                : aimForwardFrom.position + aimForwardFrom.forward * 0.25f;

        // 用相機或 CamPivot 的 forward，必要時加一點 spread
        Vector3 dir = aimForwardFrom.forward;
        if (spreadDeg > 0f)
            dir = Quaternion.Euler(Random.Range(-spreadDeg, spreadDeg),
                                   Random.Range(-spreadDeg, spreadDeg), 0f) * dir;

        var proj = Spawn();
        var cp = proj.GetComponent<CubeProjectile>();
        cp.SetOwner(this);

        // 先定位與朝向
        proj.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(dir, Vector3.up));
        proj.SetActive(true); // 啟用（此後 OnEnable 會跑）

        // 物理初始化
        var rb = proj.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false; // ← 要直線就關掉
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = dir * initialSpeed;

        // 出生就忽略與玩家自身碰撞（避免一出生就撞到）
        IgnoreShooterCollisions(proj);
    }

    // 忽略射手（相機/玩家）身上的所有 Collider
    void IgnoreShooterCollisions(GameObject proj)
    {
        var projCol = proj.GetComponent<Collider>();
        if (!projCol) return;

        var root = muzzle ? muzzle.root : transform.root;
        foreach (var col in root.GetComponentsInChildren<Collider>())
            if (col.enabled) Physics.IgnoreCollision(projCol, col, true);
    }


    GameObject Spawn()
    {
        if (_pool.Count > 0)
        {
            var go = _pool.Dequeue();
            // �^���ɷ|�ۤv��^ pool�]�� CubeProjectile�^
            return go;
        }
        // ���l�Χ��N��Ҥơ]�}�o����K�^
        return Instantiate(projectilePrefab);
    }

    public void Recycle(GameObject go)
    {
        go.SetActive(false);
        _pool.Enqueue(go);
    }
}
