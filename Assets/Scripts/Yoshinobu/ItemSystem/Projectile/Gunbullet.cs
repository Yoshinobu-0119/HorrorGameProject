using UnityEngine;

public class Gunbullet : MonoBehaviour,IBullet
{
    [SerializeField] private float lifeTime = 3f;
    private Vector3 direction;
    private float speed;

    private void Start()
    {
        Debug.Log($"[StraightBullet] 出現しました (位置: {transform.position})");
    }
    public void Launch(Vector3 direction, float speed)
    {
        Debug.Log($"[StraightBullet] Launch実行! 方向:{direction}, 速度:{speed}");
        this.direction = direction.normalized;
        this.speed = speed;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[StraightBullet] {other.name} に接触しました");
        Destroy(gameObject);
    }
}
