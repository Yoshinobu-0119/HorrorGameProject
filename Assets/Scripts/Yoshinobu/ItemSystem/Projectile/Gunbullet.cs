using UnityEngine;

public class Gunbullet : MonoBehaviour,IBullet
{
    [SerializeField] private float lifeTime = 3f;
    private Vector3 direction;
    private float speed;
    [SerializeField] private float damage;

    private void Start()
    {
        Debug.Log($"[StraightBullet] 出現しました (位置: {transform.position})");
    }
    public void Launch(Vector3 direction, float speed, float damage)
    {
        Debug.Log($"[StraightBullet] Launch実行! 方向:{direction}, 速度:{speed}");
        this.direction = direction.normalized;
        this.speed = speed;
        this.damage = damage; // アイテムから受け取った威力を保存
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        ApplyDamage(other.gameObject);
        Debug.Log($"[StraightBullet] {other.name} に接触しました");
        Destroy(gameObject);
    }

    // ダメージを与える共通処理
    private void ApplyDamage(GameObject hitObject)
    {
        // 当たったオブジェクト（またはその親）に Enemy スクリプトが付いているか確認
        if (hitObject.TryGetComponent<EnemyStats>(out var enemy))
        {
            enemy.TakeDamage(damage); // 敵の関数を呼び出す
            Debug.Log($"{hitObject.name} に {damage} のダメージ！");
        }
    }
}
