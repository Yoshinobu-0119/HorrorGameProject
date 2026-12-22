using UnityEngine;

[System.Serializable]
public class HealAction : IItemAction
{
    public string ActionName => "‰ñ•œ";
    public float amountHP = 20f;
    public float amountStamina = 20f;

    public bool Execute(Player user, ItemInstance item)
    {
        user.Heal(amountHP,amountStamina);
        return true;
    }
}