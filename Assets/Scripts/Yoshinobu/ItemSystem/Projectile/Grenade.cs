using UnityEngine;

public class Grenade : MonoBehaviour,IBullet
{
    [SerializeField] private float upwardBias = 0.25f;
    [SerializeField] private float lifeTime = 4f;

    [Header("爆発設定")]
    [SerializeField] private float explosionRadius = 5f; // 爆発の半径
    [SerializeField] private LayerMask targetLayers = ~0; // 検知対象レイヤー（デフォルトはすべて）
    [SerializeField] private GameObject explosionEffectPrefab; // あれば爆発エフェクト（空でもOK）


    // 出現した瞬間に呼ばれる
    private void Start()
    {
        Debug.Log($"[ArcBullet] 出現しました (位置: {transform.position})");
    }

    public void Launch(Vector3 direction, float speed, float damage)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 arcDir = (direction.normalized + Vector3.up * upwardBias).normalized;

        rb.AddForce(arcDir * speed, ForceMode.Impulse);
        Destroy(gameObject, lifeTime);
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log($"[ArcBullet] {collision.gameObject.name} に衝突しました");
    //    Destroy(gameObject);
    //}

    private void OnTriggerEnter(Collider other)
    {
        Explode();
        //Debug.Log($"[ArcBullet] {other.gameObject.name} に衝突しました");
        //Destroy(gameObject);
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

        foreach (Collider hit in hitColliders)
        {
            // 自分自身（弾）は除外する
            if (hit.gameObject == gameObject) continue;

            Debug.Log($"  └ 範囲内に検知: {hit.name}");
            // ※将来ダメージを入れるときはここに書く
        }

        // 3. 弾オブジェクト自身を削除する
        Destroy(gameObject);
    }

    //// 壊れた（削除された）瞬間に必ず呼ばれる
    //private void OnDestroy()
    //{
    //    Debug.Log($"[ArcBullet] 壊れました (最終位置: {transform.position})");
    //}

    // Sceneビュー上で爆発範囲を赤い球体で表示する（エディタ確認用）
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
