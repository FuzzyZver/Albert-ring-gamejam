using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Экран полной летописи. Видимостью правит ScreensView по ScreenId.Chronicle,
/// уйти отсюда можно тем же способом, что и с любого другого экрана.
/// </summary>
public class ChronicleWindowView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private ScrollRect _scroll;

    public void SetText(string text)
    {
        if (_text != null) _text.text = text ?? string.Empty;

        // Пока экран выключен, лейаут не считается и прокрутка не встанет —
        // дожмём её в OnEnable, когда ScreensView нас включит.
        if (isActiveAndEnabled) ScrollToEnd();
    }

    private void OnEnable() => ScrollToEnd();

    private void ScrollToEnd()
    {
        if (_scroll == null) return;

        // ContentSizeFitter пересчитает высоту только на следующем лейауте,
        // и без этой строки экран откроется на начале истории, а не на конце.
        Canvas.ForceUpdateCanvases();
        _scroll.verticalNormalizedPosition = 0f;
    }
}