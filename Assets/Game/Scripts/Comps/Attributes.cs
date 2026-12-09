using UnityEngine;
// ═══ ATTRIBUTE ═══ свойства сущности, живут весь забег

// ─────────── персонаж ───────────

/// <summary>Стабильный id, -1 у игрока. Именно его храним во всех долгих ссылках,
/// а не EcsEntity: обращение к мёртвой сущности падает, мёртвый id — просто не найдётся.</summary>
public struct LordIdAttribute
{
    public int Value;
}

public struct PersonAttribute
{
    public string Title;
    public string GivenName;
    public string Epithet;
    public Gender Gender;

    public string FullName => string.IsNullOrEmpty(Epithet)
        ? Title + " " + GivenName
        : Title + " " + GivenName + " " + Epithet;
}

public struct TraitsAttribute
{
    public TraitId A;
    public TraitId B;

    public bool Has(TraitId id) => A == id || B == id;
}

public struct OpinionAttribute { public int Value; }

public struct TroopsAttribute { public int Value; }

public struct AmbitionAttribute { public AmbitionId Id; }

public struct RivalAttribute { public int LordId; }

/// <summary>Одно применение глагола к лорду. Дата нужна и для «один раз за забег»,
/// и для кулдауна, и для того, чтобы лесть приедалась.</summary>
public struct VerbUse
{
    public VerbId Verb;
    public int Day;
}

/// <summary>Вся история разговоров с этим лордом.</summary>
public struct VerbHistoryAttribute { public System.Collections.Generic.List<VerbUse> Value; }

// ─────────── забег ───────────

public struct CalendarAttribute
{
    public int Day;
    public DayPhase Phase;
    public int ActionsLeft;
}

public struct TreasuryAttribute
{
    public int Gold;
    public int Food;
    public int Garrison;
}

public struct TaxAttribute
{
    public int Peasants;   // ползунок 0..3
    public int Lords;      // ползунок 0..3
}

public struct CommonsAttribute { public int Opinion; }

/// <summary>Крестьяне помнят. Каждая ночь повышенной подати добавляет злости,
/// спокойная — гасит. Злость вычитается из мнения СЛЕДУЮЩЕЙ ночью,
/// поэтому подымать налог на день выгодно, а на неделю — самоубийство.</summary>
public struct CommonsMemoryAttribute
{
    public int Grudge;
    public bool Warned;   // предупреждение об опасной зоне уже выдано
}

public struct RngAttribute
{
    public int Seed;
    public System.Random Value;
}

/// <summary>Сгенерированный забег целиком. Нужен, пока игрок не выбрал себя:
/// кандидаты должны где-то дожить до нажатия кнопки.</summary>
public struct CourtAttribute { public CourtData Value; }

/// <summary>На что игрок смотрит прямо сейчас. Отдельно от фазы:
/// фаза — состояние игры, экран — состояние взгляда.</summary>
public struct ScreenAttribute { public ScreenId Current; }

/// <summary>Кого игрок сейчас разглядывает. Живёт в компоненте, а не в поле системы:
/// на выделение смотрят и карточка, и панель глаголов, и сбрасываться оно должно
/// вместе с забегом — в RunSetupSystem это происходит само.</summary>
public struct SelectionAttribute
{
    public const int Nobody = int.MinValue;
    public const int Player = -1;

    public int LordId;

    public bool HasTarget => LordId != Nobody;
    public bool IsPlayer => LordId == Player;
}

/// <summary>Строки, посчитанные для выделенного лорда. Единственный источник правды
/// о том, что сейчас можно сделать: применение читает отсюда, а не пересчитывает.</summary>
public struct VerbOffersAttribute
{
    public System.Collections.Generic.List<VerbOutcome> Value;
}

/// <summary>Сколько ночей подряд амбары пусты. Голод убивает не сразу — успеваешь заметить.</summary>
public struct StarvingAttribute { public int Nights; }

/// <summary>Кто вызвал тебя на поединок. -1 — никто.</summary>
public struct DuelAttribute { public int LordId; public int Chance; }

/// <summary>Один проситель в утренней очереди. LordId — тот, кого подставят в {lord}.</summary>
public struct PetitionEntry
{
    public PetitionId Id;
    public int LordId;
}

/// <summary>Трое у трона. Index — кто стоит перед тобой сейчас, -1 значит «ещё не звал».
/// Пока очередь не кончилась, утро не отпускает: на забеге висит PhaseLockFlag.</summary>
public struct PetitionQueueAttribute
{
    public System.Collections.Generic.List<PetitionEntry> Value;
    public int Index;
    public bool Waiting;    // ждём выбора игрока
    public string Result;   // что вышло из прошлого выбора
}

/// <summary>Одно вечернее событие в очереди.</summary>
public struct EveningEntry
{
    public EveningKind Kind;
    public EveningEventId Id;
    public int LordId;
}

/// <summary>Вечер играется по очереди: пир, потом слух, потом поединок.
/// Другие системы могут докладывать сюда события в течение дня.</summary>
public struct EveningQueueAttribute
{
    public System.Collections.Generic.List<EveningEntry> Value;
    public int Index;
    public bool Started;
}

/// <summary>Что показывает вечерний экран прямо сейчас. Заполняют системы событий,
/// рисует EveningSystem. Waiting значит «ждём выбора игрока» — пока он стоит,
/// фаза не двигается.</summary>
public struct EveningAttribute
{
    public EveningKind Kind;
    public EveningEventId Id;
    public int LordId;
    public string Title;
    public string Body;
    public string Result;
    public bool Waiting;        // ждём выбора игрока
    public bool ShowingResult;  // выбор сделан, показываем итог — очередь стоит
}

/// <summary>Осада. Считается один раз на старте, дальше только тают силы.
/// Morale — суммарный модификатор от лордов, пищи, стен и крестьян: он двигает
/// и кубик, и размер отряда, и порог бегства.</summary>
public struct SiegeAttribute
{
    public bool Running;
    public int OurForce;
    public int EnemyForce;
    public int OurStart;
    public int EnemyStart;
    public int Morale;
    public int LordsPresent;
    public int OurRoutAt;
    public int EnemyRoutAt;
    public float NextSpawn;
    public string Summary;
}

/// <summary>Точка боя вокруг замка. Сущность заводит BattleActor и живёт она всю осаду;
/// стычка — это BattleAttribute, который на точке появляется и исчезает.</summary>
public struct BattlePointAttribute { public int Index; }

/// <summary>Стычка под стенами. Исход решается сразу, а полоска ползёт к нему
/// четыре секунды — иначе смотреть не на что.</summary>
public struct BattleAttribute
{
    public int OurSquad;
    public int EnemySquad;
    public int CommanderLordId;   // -1 игрок, int.MinValue никто
    public int OurRoll;
    public int EnemyRoll;
    public bool OurWin;
    public float StartedAt;
    public float EndsAt;

    public const int NoCommander = int.MinValue;
    public const int PlayerCommander = -1;
}

/// <summary>Чем всё кончилось. Заполняется один раз, читается эпилогом.</summary>
public struct RunEndAttribute
{
    public bool Victory;
    public DeathCause Cause;
    public int KillerLordId;
    public string Detail;
    public int Day;
    public int Defence;
    public int SiegeStrength;
    public EndingId Ending;
    public bool FirstTime;
}

/// <summary>Пир, назначенный на завтрашний вечер.</summary>
public struct PlanAttribute
{
    public bool HasPlan;
    public int PlannedOnDay;
}

/// <summary>Одна постройка. TargetLevel выше Level значит, что стройка идёт
/// и закончится на рассвете дня ReadyOnDay.</summary>
public struct BuildingAttribute
{
    public BuildingId Id;
    public int Level;
    public int TargetLevel;
    public int ReadyOnDay;

    public bool IsBuilding => TargetLevel > Level;
}

/// <summary>Одно проведённое действие в замке — для кулдаунов.</summary>
public struct CastleActionUse
{
    public CastleActionId Id;
    public int Day;
}

public struct CastleHistoryAttribute
{
    public System.Collections.Generic.List<CastleActionUse> Value;
}

/// <summary>Разовые прибавки к обороне: служба в храме, будущие ритуалы.
/// Стены считаются отдельно, прямо по уровню постройки.</summary>
public struct SiegeBonusAttribute { public int Value; }

/// <summary>Предварительный ночной счёт. Считается заново на каждое движение ползунка
/// и применяется только когда игрок ляжет спать — в этом весь смысл ночного окна.</summary>
public struct NightReportAttribute
{
    public int GoldIncome;
    public int GoldUpkeep;
    public int FoodIncome;
    public int FoodUpkeep;
    public int BuildingGold;      // сколько из дохода дали постройки
    public int BuildingFood;
    public int LordOpinionDelta;
    public int CommonsOpinionDelta;
    public int MemoryPenalty;      // сколько из CommonsOpinionDelta — это старые обиды
    public bool Starving;

    public int GoldNet => GoldIncome - GoldUpkeep;
    public int FoodNet => FoodIncome - FoodUpkeep;
}

/// <summary>
/// Атрибут для мета текста
/// </summary>
public struct MetaTextAttribute
{
    public IMetaText Source;
    public MonoBehaviour Behaviour;
    public bool Shown;
    public float HoverTime;
    public string ShownTitle;
    public string ShownBody;
}

/// <summary>Летопись забега. Не во вьюхе, потому что её читают два окна,
/// и не в поле системы, потому что это состояние забега.</summary>
public struct ChronicleAttribute
{
    public System.Collections.Generic.List<string> Lines;
    public int LastDay;
}