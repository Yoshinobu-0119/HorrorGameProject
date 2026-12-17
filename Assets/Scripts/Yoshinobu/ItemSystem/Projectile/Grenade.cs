using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour,IBullet
{
    [SerializeField] private float upwardBias = 0.25f;
    [SerializeField] private float lifeTime = 4f;

    [Header("爆発設定")]
    [SerializeField] private float explosionRadius = 5f; // 爆発の半径
    [SerializeField] private LayerMask targetLayers = ~0; // 検知対象レイヤー（デフォルトはすべて）
    [SerializeField] private GameObject explosionEffectPrefab; // あれば爆発エフェクト（空でもOK）

    [SerializeField] private float damage;


    private void Start()
    {
        Debug.Log($"[ArcBullet] 出現しました (位置: {transform.position})");
    }

    public void Launch(Vector3 direction, float speed, float damage)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 arcDir = (direction.normalized + Vector3.up * upwardBias).normalized;
        this.damage = damage;
        rb.AddForce(arcDir * speed, ForceMode.Impulse);
        Destroy(gameObject, lifeTime);
    }


    private void OnTriggerEnter(Collider other)
    {
        Explode();

    }

    private void Explode()
    {

        // 1. 爆発エフェクトの生成（設定されている場合のみ）
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // 2. 爆発範囲（球体）の中にあるColliderをすべて取得する
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius, targetLayers);

        Debug.Log($"[Grenade] 爆発！ 半径: {explosionRadius}m / 範囲内の数: {hitColliders.Length}");

        // 同じ敵に複数回ダメージが入るのを防ぐためのリスト（頭や手足など複数のColliderを持つ敵対策）
        HashSet<EnemyStats> damagedEnemies = new HashSet<EnemyStats>();

        foreach (Collider hit in hitColliders)
        {
            if (hit.gameObject == gameObject) continue;

            // 当たった場所、またはその親オブジェクトから Enemy スクリプトを探す
            EnemyStats enemy = hit.GetComponentInParent<EnemyStats>();


            //※今後ひるませる関数を入れるが一応ダメージを与える関数でテスト（変更予定）
            // 敵が見つかり、かつ今回の爆発でまだダメージを与えていない場合
            if (enemy != null && damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
                Debug.Log($"  └ {enemy.name} に {damage} ダメージ！");
            }


        }
        Destroy(gameObject);
    }


    // Sceneビュー上で爆発範囲を赤い球体で表示する（エディタ確認用）
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
