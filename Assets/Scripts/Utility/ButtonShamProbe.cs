using UnityEngine;
using UnityEngine.UI;

public class ButtonShamProbe : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button == null)
        {
            Debug.LogError("ButtonShamProbe: No Button component found on this GameObject.", this);
            return;
        }

        Debug.Log($"ButtonShamProbe: Subscribing to {_button.name}", this);
        _button.onClick.AddListener(OnClicked);
    }

    private void OnClicked()
    {
        Debug.Log($"ButtonShamProbe: {_button.name} CLICKED at {Time.time:F2}s", this);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnClicked);
    }
}
