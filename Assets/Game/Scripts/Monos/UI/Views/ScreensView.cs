using System;
using UnityEngine;

/// <summary>
/// Все крупные экраны в одном месте. Складывай корни в массив в инспекторе,
/// система дальше переключает их по ScreenId и не знает про иерархию сцены.
/// </summary>
public class ScreensView : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        public ScreenId Id;
        public GameObject Root;
    }

    [SerializeField] private Entry[] _screens;

    public void Show(ScreenId id)
    {
        if (_screens == null) return;

        for (int i = 0; i < _screens.Length; i++)
        {
            var entry = _screens[i];
            if (entry != null && entry.Root != null)
                entry.Root.SetActive(entry.Id == id);
        }
    }

    /// <summary>Вьюха экрана по его Id. Нужна, чтобы системе не приходилось
    /// держать вторую ссылку в UI на то, чем уже владеет этот массив.
    /// Берётся один раз на инициализации, выключенный корень не помеха.</summary>
    public T Get<T>(ScreenId id) where T : Component
    {
        if (_screens == null) return null;

        for (int i = 0; i < _screens.Length; i++)
        {
            var entry = _screens[i];
            if (entry == null || entry.Root == null || entry.Id != id) continue;

            return entry.Root.GetComponentInChildren<T>(true);
        }

        return null;
    }
}