using UnityEngine;

[System.Serializable]
public class RangedAttackAction : IItemAction
{
    public string ActionName => "射撃";
    public int damage = 20;
    //public float range = 50f;
    public GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 20f; // 弾速をアイテム側で管理する場合

    public bool Execute(Player user, ItemInstance item)
    {
        //Debug.Log($"[銃] 威力: {damage} / 射程: {range}");

        //// user から AttackOrigin を借りて、射撃処理はここで完結させる
        //Transform origin = user.AttackOrigin;
        //Ray ray = new Ray(origin.position, origin.forward);

        //if (Physics.Raycast(ray, out RaycastHit hit, range))
        //{
        //    Debug.Log($"着弾: {hit.collider.name}");
        //    // ここにダメージ処理や弾の生成処理を追加していく
        //}
        //return true;
        if (bulletPrefab == null)
        {
            Debug.LogWarning("弾のプレハブが設定されていません");
            return false;
        }

        // 1. user から発射位置と向きを取得
        Transform origin = user.AttackOrigin;

        // 2. 弾を生成
        GameObject bulletObj = Object.Instantiate(bulletPrefab, origin.position, origin.rotation);

        // 3. 弾に「飛び方」の初期値を渡す（共通インターフェース経由）
        if (bulletObj.TryGetComponent<IBullet>(out var bullet))
        {
            bullet.Launch(origin.forward, bulletSpeed, damage);
        }

        return true;
    }
}