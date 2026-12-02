using UnityEngine;

[System.Serializable]
public class MeleeAttackAction : IItemAction
{
    public string ActionName => "近接攻撃";
    public int damage = 20;
    public float radius = 5f;
    public string animTrigger = "NoName";

    public bool Execute(Player user, ItemInstance item)
    {
        Debug.Log($"[ナイフ] 威力: {damage} / 範囲: {radius}");

        Transform origin = user.AttackOrigin;
        Collider[] hits = Physics.OverlapSphere(origin.position + origin.forward, radius);

        foreach (var hit in hits)
        {
            if (hit.gameObject != user.gameObject)
            {
                Debug.Log($"近接ヒット: {hit.name}");
            }
        }
        return true;
    }
}