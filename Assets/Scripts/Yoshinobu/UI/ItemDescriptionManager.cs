using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// ItemDescriptionManager
/// インベントリ開いた時のアイテム説明を
/// </summary>
public class ItemDescriptionManager : MonoBehaviour
{

    [Header("オブジェクト")]
    [SerializeField] GameObject descriptionPanel;
    [SerializeField] TextMeshProUGUI itemTitleObject;
    [SerializeField] TextMeshProUGUI itemDescriptionObject;
    [SerializeField] TextMeshProUGUI itemSellValueObject;

    [Space(10)]
    public bool isVisible = false;
    public ItemData itemData = null;



    public void UpdateDescriptionPanel()
    {
        if (itemData == null) { isVisible = false; return; }
        else
        {
            itemTitleObject.text = itemData.itemName;
            itemDescriptionObject.text = itemData.itemDescription;
            itemSellValueObject.text = itemData.baseSellValue.ToString();

            
        }

    }
}
