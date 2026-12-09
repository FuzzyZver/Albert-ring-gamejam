using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Leopotam.Ecs;
using UnityEngine.EventSystems;

/// <summary>Одна карточка кандидата в окне выбора. Ничего не решает, только показывает.
/// Если у тебя не TMP, а обычный Text — поменяй тип полей, остальное не изменится.</summary>
public class CandidateCardView : MonoBehaviour, IMetaText
{
    private EcsWorld _world;
    private MetaText _meta;

    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _traits;

    public Button Button => _button;

    public void Init(EcsWorld world) => _world = world;
    public MetaText Meta => _meta;

    public void Set(string fullName, string traits, string hints)
    {
        gameObject.SetActive(true);
        if (_name != null) _name.text = fullName;
        if (_traits != null) _traits.text = traits;

        _meta.Title = "Свойства персонажа";
        _meta.Body = hints;
    }

    public void Hide() => gameObject.SetActive(false);

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_world != null) _world.NewEntity().Get<MetaTextEnterEvent>().Source = this;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_world != null) _world.NewEntity().Get<MetaTextExitEvent>().Source = this;
    }
}