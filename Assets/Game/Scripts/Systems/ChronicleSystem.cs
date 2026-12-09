using System.Collections.Generic;
using Leopotam.Ecs;

/// <summary>
/// Летопись: копит строки на сущности забега, рисует последнюю в углу и всю
/// историю на экране. Экран берётся у ScreensView — единственного владельца
/// корней, — и дальше система про переключение не знает ничего.
/// </summary>
public class ChronicleSystem : Injects, IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
{
    private EcsFilter<ChronicleEvent> _lines;
    private EcsFilter<CourtReadyEvent> _newRuns;
    private EcsFilter<RunFlag, CalendarAttribute> _runs;

    private ChronicleWindowView _window;

    public void Init()
    {
        _window = UI.Screens.Get<ChronicleWindowView>(ScreenId.Chronicle);

        UI.Chronicle.OpenButton.onClick.AddListener(Open);

        UI.Chronicle.SetLast(string.Empty);
        _window.SetText(string.Empty);
    }

    public void Destroy()
    {
        UI.Chronicle.OpenButton.onClick.RemoveListener(Open);
    }

    public void Run()
    {
        foreach (var r in _runs)
        {
            var entity = _runs.GetEntity(r);

            ref var chronicle = ref entity.Get<ChronicleAttribute>();
            if (chronicle.Lines == null) chronicle.Lines = new List<string>();

            bool changed = false;

            foreach (var _ in _newRuns)
            {
                chronicle.Lines.Clear();
                chronicle.LastDay = 0;
                changed = true;
            }

            int day = _runs.Get2(r).Day;

            foreach (var i in _lines)
            {
                string line = _lines.Get1(i).Line;
                if (string.IsNullOrEmpty(line)) continue;

                if (day != chronicle.LastDay)
                {
                    chronicle.LastDay = day;
                    chronicle.Lines.Add(GameConfig.EventsConfig.ChronicleDayHeader(day));
                }

                chronicle.Lines.Add(line);
                changed = true;
            }

            if (!changed) continue;

            UI.Chronicle.SetLast(chronicle.Lines.Count > 0
                ? chronicle.Lines[chronicle.Lines.Count - 1]
                : string.Empty);

            // Полный текст пересобираем на новой строке, а не по видимости экрана:
            // строк за забег пара сотен, зато система не лезет в текущий ScreenId,
            // а экран включается уже готовым.
            _window.SetText(string.Join("\n", chronicle.Lines));
        }
    }

    private void Open() => EcsWorld.NewEntity().Get<ChangeScreenEvent>().Target = ScreenId.Chronicle;
}