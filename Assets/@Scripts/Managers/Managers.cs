using System;
using UnityEngine;

public class Managers : MonoBehaviour
{
    private static Managers s_instance;
    private static bool s_initialized = false;

    public static Managers Instance
    {
        get
        {
            Init();
            return s_instance;
        }
    }

    #region Core Managers

    private static DataManager _data = new DataManager();
    private static PoolManager _pool = new PoolManager();
    private static ResourceManager _resource = new ResourceManager();
    private static SceneManagerEx _scene = new SceneManagerEx();
    private static SoundManager _sound = new SoundManager();
    private static UIManager _ui = new UIManager();

    public static DataManager Data => _data;
    public static PoolManager Pool => _pool;
    public static ResourceManager Resource => _resource;
    public static SceneManagerEx Scene => _scene;
    public static SoundManager Sound => _sound;
    public static UIManager UI => _ui;

    #endregion

    #region Content Managers

    private static EventManager _event = new EventManager();
    // Chapter 3+에서 추가될 매니저들
    // private static RunManager _run = new RunManager();
    // private static BattleManager _battle = new BattleManager();
    // private static BoardManager _board = new BoardManager();
    // private static RelicSystem _relic = new RelicSystem();
    // private static SkillSystem _skill = new SkillSystem();
    // private static MetaProgressionSystem _meta = new MetaProgressionSystem();
    // private static SaveSystem _save = new SaveSystem();

    public static EventManager Event => _event;
    // public static RunManager Run => _run;
    // public static BattleManager Battle => _battle;
    // public static BoardManager Board => _board;
    // public static RelicSystem Relic => _relic;
    // public static SkillSystem Skill => _skill;
    // public static MetaProgressionSystem Meta => _meta;
    // public static SaveSystem Save => _save;

    #endregion

    public static void Init()
    {
        if (s_initialized)
            return;

        s_initialized = true;

        GameObject go = GameObject.Find("@Managers");
        if (go == null)
        {
            go = new GameObject("@Managers");
            go.AddComponent<Managers>();
            DontDestroyOnLoad(go);
        }

        s_instance = go.GetComponent<Managers>();

        // Init managers that need initialization
        _sound.Init();
        _data.Init();
    }

    public static void InitAsync(Action onComplete = null)
    {
        Init();
        _data.InitAsync(onComplete);
    }

    public static void Clear()
    {
        _event.Clear();
        _sound.Clear();
        _pool.Clear();
        _ui.Clear();
        _scene.Clear();
        _resource.Clear();
        _data.Clear();
    }

    private void OnApplicationQuit()
    {
        Clear();
    }
}
