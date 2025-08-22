using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemButtonBinder : MonoBehaviour
{
    public Button button;

   
    public Image rootButtonImage;

    

    public TMP_Text nameText;
    public TMP_Text rightText;

    public void SetVisuals(Sprite iconSprite, string nameStr, string rightStr)
    {
       
         if (rootButtonImage != null)
        {
            rootButtonImage.sprite = iconSprite;
            rootButtonImage.enabled = iconSprite != null;
        }

        if (nameText) nameText.text = nameStr ?? string.Empty;
        if (rightText) rightText.text = rightStr ?? string.Empty;
    }

    public void SetOnClick(System.Action onClick)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        if (onClick != null) button.onClick.AddListener(() => onClick());
    }
}
