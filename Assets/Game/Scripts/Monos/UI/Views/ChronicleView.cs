using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Угол экрана: только последняя запись и кнопка «летопись».
/// Ничего не хранит — весь текст лежит в ChronicleAttribute на забеге,
/// иначе у одного списка оказалось бы два владельца: угол и окно.
/// </summary>
public class ChronicleView : MonoBehaviour
{
    [SerializeField] private TMP_Text _lastLine;
    [SerializeField] private Button _openButton;

    public Button OpenButton => _openButton;

    public void SetLast(string line)
    {
        if (_lastLine != null) _lastLine.text = line ?? string.Empty;
    }
}