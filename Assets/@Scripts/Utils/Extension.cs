using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class Extension
{
    public static T GetOrAddComponent<T>(this GameObject go) where T : Component
    {
        return Utils.GetOrAddComponent<T>(go);
    }

    public static void BindEvent(this GameObject go, Action<PointerEventData> action = null, Define.EUIEvent type = Define.EUIEvent.Click)
    {
        UI_Base.BindEvent(go, action, type);
    }

    public static bool IsValid(this GameObject go)
    {
        return go != null && go.activeSelf;
    }

    public static void DestroyChildren(this GameObject go)
    {
        foreach (Transform child in go.transform)
            UnityEngine.Object.Destroy(child.gameObject);
    }

    public static void DestroyChildren(this Transform transform)
    {
        foreach (Transform child in transform)
            UnityEngine.Object.Destroy(child.gameObject);
    }

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }

    public static T GetRandom<T>(this IList<T> list)
    {
        if (list == null || list.Count == 0)
            return default;
        return list[UnityEngine.Random.Range(0, list.Count)];
    }
}
