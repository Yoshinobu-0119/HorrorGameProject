using UnityEngine;

[System.Serializable]
public class RangedAttackAction : IItemAction
{
    public string ActionName => "ËŒ‚";
    public int damage = 20;
    public float range = 50f;
    public GameObject bulletPrefab;

    public bool Execute(Player user, ItemInstance item)
    {
        Debug.Log($"[e] ˆĞ—Í: {damage} / Ë’ö: {range}");

        // user ‚©‚ç AttackOrigin ‚ğØ‚è‚ÄAËŒ‚ˆ—‚Í‚±‚±‚ÅŠ®Œ‹‚³‚¹‚é
        Transform origin = user.AttackOrigin;
        Ray ray = new Ray(origin.position, origin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log($"’…’e: {hit.collider.name}");
            // ‚±‚±‚Éƒ_ƒ[ƒWˆ—‚â’e‚Ì¶¬ˆ—‚ğ’Ç‰Á‚µ‚Ä‚¢‚­
        }
        return true;
    }
}