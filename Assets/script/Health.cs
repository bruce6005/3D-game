using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("HP")]
    public float maxHp = 10f;
    public float currentHp;

    [Header("Events")]
    public UnityEvent onDamaged;
    public UnityEvent onDie;

    bool _dead;

    void Awake() => currentHp = maxHp;

    public void TakeDamage(float dmg)
    {
        if (_dead) return;
        currentHp -= dmg;
        onDamaged?.Invoke();
        if (currentHp <= 0f)
        {
            _dead = true;
            onDie?.Invoke();
            Destroy(gameObject);                // 需要播放死亡動畫/特效就先不要 Destroy，改成延遲銷毀
        }
    }

    public bool IsDead => _dead;
}
