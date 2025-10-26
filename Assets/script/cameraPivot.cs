using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLookBox : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;               // 主相機
    public Transform playerRoot;     // player

    [Header("Box (螢幕中心附近的瞄準盒)")]
    public float boxHalfWidthPx = 200f;  // 盒子半寬（像素）
    public float boxHalfHeightPx = 120f;  // 盒子半高（像素）
    public bool drawGizmoBox = true;     // 只在 Scene View 用 Handles 畫框（遊戲時可做個UI十字線）

    [Header("旋轉限制 (CamPivot的本地旋轉)")]
    public float maxYawDeg = 25f;   // 左右最多偏多少度
    public float maxPitchDeg = 18f;   // 上下最多偏多少度（上正下負可在下面Clamp）
    public float smooth = 10f;        // 平滑係數（越大越快到位）
    public float deadZoneN = 0.08f;   // 死區（以 -1~1 的相對比例），避免抖動

    [Header("可選：把偏移緩慢回饋給玩家朝向")]
    public bool steerPlayerYaw = false;
    public float steerYawDegPerSec = 60f; // 每秒最多帶動玩家 yaw 的角度

    Vector2 _screenCenter;
    Vector2 _mousePos;
    float _curYaw;   // 當前本地 yaw（左右）
    float _curPitch; // 當前本地 pitch（上下）

    void Reset()
    {
        cam = Camera.main;
    }

    void Start()
    {
        if (!cam) cam = Camera.main;
        _screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
    }

    void LateUpdate()
    {
        if (!cam) return;

        // 1) 取得滑鼠座標
        _mousePos = Mouse.current != null ? Mouse.current.position.ReadValue()
                                          : (Vector2)Input.mousePosition;

        // 2) 計算相對中心的偏移，並在「盒子」內正規化到[-1,1]
        Vector2 delta = _mousePos - _screenCenter;

        // 裁切在盒子大小內（如果你要讓滑鼠真的被框住，可以搭配自製UI或重設mouse pos；這裡只做映射）
        float nx = Mathf.Clamp(delta.x / boxHalfWidthPx, -1f, 1f);
        float ny = Mathf.Clamp(delta.y / boxHalfHeightPx, -1f, 1f);

        // 死區
        if (Mathf.Abs(nx) < deadZoneN) nx = 0f;
        if (Mathf.Abs(ny) < deadZoneN) ny = 0f;

        // 3) 映射到目標旋轉角（注意：螢幕上往上=ny>0，通常我們希望 pitch 往上為負角，較直覺）
        float targetYaw = nx * maxYawDeg;        // 左(負)右(正) 依專案右手/左手座標可反轉
        float targetPitch = -ny * maxPitchDeg;     // 上(負)下(正)

        // 4) 平滑插值
        _curYaw = Mathf.Lerp(_curYaw, targetYaw, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        _curPitch = Mathf.Lerp(_curPitch, targetPitch, 1f - Mathf.Exp(-smooth * Time.deltaTime));

        // 5) 套用到 CamPivot 的本地旋轉（Z 固定 0）
        transform.localRotation = Quaternion.Euler(_curPitch, _curYaw, 0f);

        // 6)（可選）把過大的偏移緩慢帶回玩家本體的朝向，避免相機長期歪一邊
        if (steerPlayerYaw && playerRoot)
        {
            // 只有當Yaw偏離一定門檻才帶動玩家
            float steer = Mathf.Clamp(_curYaw, -steerYawDegPerSec * Time.deltaTime, steerYawDegPerSec * Time.deltaTime);
            // 這裡以世界Y當作玩家的航向軸
            playerRoot.rotation = Quaternion.Euler(0f, playerRoot.rotation.eulerAngles.y + steer, 0f);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!drawGizmoBox) return;
        // 只作參考：在Scene視窗畫個平面框感覺，實際UI可用Image在Canvas上畫
        UnityEditor.Handles.color = new Color(1, 1, 1, 0.3f);
        var c = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0);
        var s = new Vector3(boxHalfWidthPx * 2f, boxHalfHeightPx * 2f, 0);
        UnityEditor.Handles.DrawWireCube(c, s);
    }
#endif
}
