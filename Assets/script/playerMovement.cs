using UnityEngine;
using UnityEngine.InputSystem; // 新輸入系統

[RequireComponent(typeof(CharacterController))]
public class playerMovement : MonoBehaviour
{
    [Header("WASD 速度（Y/Z）")]
    public float moveSpeedYZ = 10f;   // A/D 控 Y、W/S 控 Z 的速度（單位/秒）

    [Header("X 軸速度模型（右鍵加速）")]
    public float maxSpeedX = 6f;    // X 最大速度
    public float accelX = 8f;    // 右鍵按住時的加速度（單位/秒²）
    public float brakeX = 10f;   // 反向輸入或主動減速（例如按住反向）的減速度
    public float frictionX = 4f;    // 沒有輸入時的自然滑行阻力（往 0 收斂）
    public bool invertRightHold = false; 

    [Header("滾輪微調")]
    public float wheelAccelPerNotch = 2f; 
    public bool invertScroll = false;

    [Header("限制區域（可選）")]
    public bool clampBounds = false;
    public Vector3 minBound = new Vector3(-50, -20, -50);
    public Vector3 maxBound = new Vector3(50, 20, 50);

    private CharacterController cc;
    private float xVel = 0f; //

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        float dt = Time.deltaTime;

        // ---- 讀取鍵盤（新輸入系統）----
        float yAxis = 0f; // A/D 控「Y 軸左右」
        float zAxis = 0f; // W/S 控「Z 軸上下」
        if (Keyboard.current != null)
        {
            yAxis = (Keyboard.current.wKey.isPressed ? 1f : 0f)
                  - (Keyboard.current.sKey.isPressed ? 1f : 0f);
            zAxis = (Keyboard.current.dKey.isPressed ? 1f : 0f)
                  - (Keyboard.current.aKey.isPressed ? 1f : 0f);
        }

        // ---- Y/Z 用速度移動 ----
        Vector3 yzVel = new Vector3(0f, yAxis * moveSpeedYZ, zAxis * moveSpeedYZ);

        // ---- X 速度更新（逐步增加 VELOCITY）----
        float inputDirX = 0f;

        // 右鍵按住：給定加速方向（+1 或 -1）
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            inputDirX = invertRightHold ? -1f : 1f;

        // 滾輪：把「每一格」視為一次加速度脈衝（很細膩的微調）
        if (Mouse.current != null)
        {
            float wheel = Mouse.current.scroll.ReadValue().y; // 一格約 ±120
            if (Mathf.Abs(wheel) > 0.01f)
            {
                if (invertScroll) wheel = -wheel;
                float sign = Mathf.Sign(wheel);
                // 轉成加速度脈衝：dt 內疊加到速度
                xVel += sign * wheelAccelPerNotch * dt;
            }
        }

        // 根據輸入更新速度 xVel
        if (Mathf.Abs(inputDirX) > 0.01f)
        {
            // 有輸入 → 往目標方向加速
            float a = accelX;
            // 若當前速度與輸入方向相反，使用較大的制動
            if (Mathf.Sign(xVel) != Mathf.Sign(inputDirX) && Mathf.Abs(xVel) > 0.01f)
                a = brakeX;

            xVel += inputDirX * a * dt;
        }
        else
        {
            // 無輸入 → 摩擦讓速度自然靠近 0
            xVel = Mathf.MoveTowards(xVel, 0f, frictionX * dt);
        }

        // 速度上限
        xVel = Mathf.Clamp(xVel, -maxSpeedX, maxSpeedX);

        // ---- 實際移動（速度 * dt）----
        Vector3 delta = new Vector3(xVel, 0f, 0f) * dt + yzVel * dt;
        cc.Move(delta);

        // ---- 可選：限制在範圍內 ----
        if (clampBounds)
        {
            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, minBound.x, maxBound.x);
            p.y = Mathf.Clamp(p.y, minBound.y, maxBound.y);
            p.z = Mathf.Clamp(p.z, minBound.z, maxBound.z);
            transform.position = p;
        }

        // ---- 鎖旋轉避免傾倒（可選）----
        var e = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(0f, e.y, 0f);
    }
}
