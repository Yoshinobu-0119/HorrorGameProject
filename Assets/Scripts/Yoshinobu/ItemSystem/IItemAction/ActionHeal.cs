using UnityEngine;

[System.Serializable]
public class HealAction : IItemAction
{
    public string ActionName => "‰ñ•œ";
    public float amount = 20f;

    public bool Execute(Player user, ItemInstance item)
    {
        user.Heal(amount);
        return true;
    }
}