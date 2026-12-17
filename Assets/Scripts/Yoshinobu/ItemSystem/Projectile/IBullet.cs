using UnityEngine;

public interface IBullet
{
    void Launch(Vector3 direction, float speed, float damage);
}
