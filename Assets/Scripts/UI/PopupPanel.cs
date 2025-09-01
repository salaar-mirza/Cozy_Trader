// Scripts/UI/PopupPanel.cs
// Simple modal popup with a message and an OK button.
// Put one instance under your Canvas and assign to UIRootController.
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopupPanel : MonoBehaviour
{
    public GameObject root;     
    public TMP_Text message;
    public Button okButton;

    private void Awake()
    {
        if (okButton) okButton.onClick.AddListener(Hide);
        Hide();
    }

    public void Show(string msg)
    {
        if (message) message.text = msg ?? "";
        // Always use root if assigned, otherwise use gameObject
        if (root) root.SetActive(true);
        else gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (root) root.SetActive(false);
        else gameObject.SetActive(false);
    }
}
