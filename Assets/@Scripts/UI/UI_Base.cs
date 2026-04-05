using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Define;

public class UI_Base : MonoBehaviour
{
    private Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();
    private bool _init = false;

    protected virtual bool Init()
    {
        if (_init)
            return false;

        _init = true;
        return true;
    }

    protected virtual void Awake()
    {
        Init();
    }

    #region Bind

    protected void BindObjects(Type type) { Bind<GameObject>(type); }
    protected void BindImages(Type type) { Bind<Image>(type); }
    protected void BindTexts(Type type) { Bind<TMP_Text>(type); }
    protected void BindButtons(Type type) { Bind<Button>(type); }
    protected void BindToggles(Type type) { Bind<Toggle>(type); }
    protected void BindSliders(Type type) { Bind<Slider>(type); }

    protected void Bind<T>(Type type) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(type);
        UnityEngine.Object[] objects = new UnityEngine.Object[names.Length];
        _objects[typeof(T)] = objects;

        for (int i = 0; i < names.Length; i++)
        {
            if (typeof(T) == typeof(GameObject))
                objects[i] = Utils.FindChild(gameObject, names[i], recursive: true);
            else
                objects[i] = Utils.FindChild<T>(gameObject, names[i], recursive: true);

            if (objects[i] == null)
                Debug.LogWarning($"[UI_Base] Bind failed: {names[i]}");
        }
    }

    protected T Get<T>(int idx) where T : UnityEngine.Object
    {
        if (_objects.TryGetValue(typeof(T), out UnityEngine.Object[] objects) == false)
            return null;

        if (idx < 0 || idx >= objects.Length)
            return null;

        return objects[idx] as T;
    }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx); }
    protected Image GetImage(int idx) { return Get<Image>(idx); }
    protected TMP_Text GetText(int idx) { return Get<TMP_Text>(idx); }
    protected Button GetButton(int idx) { return Get<Button>(idx); }
    protected Toggle GetToggle(int idx) { return Get<Toggle>(idx); }
    protected Slider GetSlider(int idx) { return Get<Slider>(idx); }

    #endregion

    #region Event

    public static void BindEvent(GameObject go, Action<PointerEventData> action, EUIEvent type = EUIEvent.Click)
    {
        UI_EventHandler handler = Utils.GetOrAddComponent<UI_EventHandler>(go);

        switch (type)
        {
            case EUIEvent.Click:
                handler.OnClickHandler -= action;
                handler.OnClickHandler += action;
                break;
            case EUIEvent.Pressed:
                handler.OnPressedHandler -= action;
                handler.OnPressedHandler += action;
                break;
            case EUIEvent.PointerDown:
                handler.OnPointerDownHandler -= action;
                handler.OnPointerDownHandler += action;
                break;
            case EUIEvent.PointerUp:
                handler.OnPointerUpHandler -= action;
                handler.OnPointerUpHandler += action;
                break;
            case EUIEvent.BeginDrag:
                handler.OnBeginDragHandler -= action;
                handler.OnBeginDragHandler += action;
                break;
            case EUIEvent.Drag:
                handler.OnDragHandler -= action;
                handler.OnDragHandler += action;
                break;
            case EUIEvent.EndDrag:
                handler.OnEndDragHandler -= action;
                handler.OnEndDragHandler += action;
                break;
        }
    }

    #endregion
}
