using UnityEditor.Experimental.GraphView;
using UnityEngine;  //保留這個就好

public class AttackerSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject attackerPrefab;

    public Transform parentForSpawned;

    [Header("Spawn Settings")]
    public float spawnDistanceX = 30f;                 
    public Vector2 yRange = new Vector2(-10f, 10f);    // 相對玩家 Y
    public Vector2 zRange = new Vector2(-15f, 15f);    // 相對玩家 Z
    public bool spawnInPlayerLocalPlane = false;       // true: 用玩家局部座標 X 前方 + 隨機YZ

    [Header("Auto Spawn")]
    public bool autoSpawn = true;
    public float spawnInterval = 2.5f;

    [Header("Gizmo")]
    public Color gizmoColor = new Color(0f, 1f, 1f, 0.25f);

    float _t;

    void Update()
    {
        if (!autoSpawn || player == null || attackerPrefab == null) return;

        _t += Time.deltaTime;
        if (_t >= spawnInterval)
        {
            _t = 0f;
            SpawnOnce();
        }
    }

    [ContextMenu("Spawn Once")]
    public void SpawnOnce()
    {
        if (player == null || attackerPrefab == null) return;

        Vector3 spawnPos;
        if (spawnInPlayerLocalPlane)
        {
            Vector3 local = new Vector3(
                spawnDistanceX,
                Random.Range(yRange.x, yRange.y),
                Random.Range(zRange.x, zRange.y)
            );
            spawnPos = player.TransformPoint(local);
        }
        else
        {
            spawnPos = new Vector3(
                player.position.x + spawnDistanceX,
                player.position.y + Random.Range(yRange.x, yRange.y),
                player.position.z + Random.Range(zRange.x, zRange.y)
            );
        }

        // 如果你想歸檔到某個節點，就用這個多載；否則 parentForSpawned 為 null 會放在場景根
        var go = Instantiate(attackerPrefab, spawnPos, Quaternion.identity, parentForSpawned);

        var atk = go.GetComponent<attacker>();
        if (atk != null)
        {
            atk.player = player; // 讓敵人知道玩家位置
        }

        // 先讓模型面向玩家（真正移動方向在 Attacker 內處理）
        go.transform.LookAt(player.position, Vector3.up);
    }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;

        Gizmos.color = gizmoColor;

        Vector3 center;
        Vector3 size;

        if (spawnInPlayerLocalPlane)
        {
            Vector3 localCenter = new Vector3(
                spawnDistanceX,
                (yRange.x + yRange.y) * 0.5f,
                (zRange.x + zRange.y) * 0.5f
            );
            center = player.TransformPoint(localCenter);
            size = new Vector3(0.2f, Mathf.Abs(yRange.y - yRange.x), Mathf.Abs(zRange.y - zRange.x));
        }
        else
        {
            float x = player.position.x + spawnDistanceX;
            center = new Vector3(
                x,
                player.position.y + (yRange.x + yRange.y) * 0.5f,
                player.position.z + (zRange.x + zRange.y) * 0.5f
            );
            size = new Vector3(0.2f, Mathf.Abs(yRange.y - yRange.x), Mathf.Abs(zRange.y - zRange.x));
        }

        Gizmos.DrawCube(center, size);
    }
}
