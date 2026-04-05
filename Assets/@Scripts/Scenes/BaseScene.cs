using UnityEngine;
using UnityEngine.EventSystems;
using static Define;

public abstract class BaseScene : MonoBehaviour
{
    public EScene SceneType { get; protected set; } = EScene.Unknown;

    private void Awake()
    {
        Init();
    }

    protected virtual void Init()
    {
        // Ensure EventSystem exists
        Object obj = FindAnyObjectByType<EventSystem>();
        if (obj == null)
        {
            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }
    }

    public abstract void Clear();
}
