using UnityEngine;

[System.Serializable]
public class IncreaseMaxStatusAction : IItemAction
{
    public string ActionName => "Å‘å‘‰Á";
    public float amountHP = 20f;
    public float amountStamina = 20f;

    public bool Execute(Player user, ItemInstance item)
    {
        user.AddMaxStatus(amountHP, amountStamina);
        return true;
    }
}