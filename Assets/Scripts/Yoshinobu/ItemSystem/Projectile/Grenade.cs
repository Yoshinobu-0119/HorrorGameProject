using UnityEngine;

public class Grenade : MonoBehaviour,IBullet
{
    [SerializeField] private float upwardBias = 0.25f;
    [SerializeField] private float lifeTime = 4f;

    // 出現した瞬間に呼ばれる
    private void Start()
    {
        Debug.Log($"[ArcBullet] 出現しました (位置: {transform.position})");
    }

    public void Launch(Vector3 direction, float speed)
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
        Debug.Log($"[ArcBullet] {other.gameObject.name} に衝突しました");
        Destroy(gameObject);
    }

    // 壊れた（削除された）瞬間に必ず呼ばれる
    private void OnDestroy()
    {
        Debug.Log($"[ArcBullet] 壊れました (最終位置: {transform.position})");
    }
}
