using UnityEngine;

/// <summary>
/// アイテムごとに処理を分離、拡張可能にするクラス群
/// </summary>
public interface IItemAction
{
    string ActionName { get; }
    bool Execute(Player user, ItemInstance item);
}