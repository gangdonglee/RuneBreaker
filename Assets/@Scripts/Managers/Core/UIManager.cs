using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager
{
    private int _order = 10;
    private Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();

    public UI_Scene SceneUI { get; private set; }
    public GameObject Root
    {
        get
        {
            GameObject root = GameObject.Find("@UI_Root");
            if (root == null)
            {
                root = new GameObject("@UI_Root");
                UnityEngine.Object.DontDestroyOnLoad(root);
            }
            return root;
        }
    }

    public void SetCanvas(GameObject go, bool sort = true, int sortOrder = 0)
    {
        Canvas canvas = Utils.GetOrAddComponent<Canvas>(go);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;

        CanvasScaler scaler = Utils.GetOrAddComponent<CanvasScaler>(go);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        if (sort)
        {
            canvas.sortingOrder = _order;
            _order++;
        }
        else
        {
            canvas.sortingOrder = sortOrder;
        }
    }

    #region Show (Sync - 캐시된 에셋 사용)

    public T ShowSceneUI<T>(string key = null) where T : UI_Scene
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(key);
        if (go == null)
            return null;

        T sceneUI = Utils.GetOrAddComponent<T>(go);
        SceneUI = sceneUI;
        go.transform.SetParent(Root.transform);

        return sceneUI;
    }

    public T ShowPopupUI<T>(string key = null) where T : UI_Popup
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(key);
        if (go == null)
            return null;

        T popup = Utils.GetOrAddComponent<T>(go);
        _popupStack.Push(popup);
        go.transform.SetParent(Root.transform);

        return popup;
    }

    public T MakeSubItem<T>(Transform parent = null, string key = null) where T : UI_SubItem
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(key);
        if (go == null)
            return null;

        if (parent != null)
            go.transform.SetParent(parent);

        return Utils.GetOrAddComponent<T>(go);
    }

    #endregion

    #region Show (Async - Addressables)

    public void ShowSceneUIAsync<T>(string key = null, Action<T> callback = null) where T : UI_Scene
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        Managers.Resource.InstantiateAsync(key, Root.transform, (go) =>
        {
            if (go == null)
            {
                callback?.Invoke(null);
                return;
            }

            T sceneUI = Utils.GetOrAddComponent<T>(go);
            SceneUI = sceneUI;
            callback?.Invoke(sceneUI);
        });
    }

    public void ShowPopupUIAsync<T>(string key = null, Action<T> callback = null) where T : UI_Popup
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        Managers.Resource.InstantiateAsync(key, Root.transform, (go) =>
        {
            if (go == null)
            {
                callback?.Invoke(null);
                return;
            }

            T popup = Utils.GetOrAddComponent<T>(go);
            _popupStack.Push(popup);
            callback?.Invoke(popup);
        });
    }

    public void MakeSubItemAsync<T>(Transform parent = null, string key = null, Action<T> callback = null) where T : UI_SubItem
    {
        if (string.IsNullOrEmpty(key))
            key = typeof(T).Name;

        Managers.Resource.InstantiateAsync(key, parent, (go) =>
        {
            if (go == null)
            {
                callback?.Invoke(null);
                return;
            }

            callback?.Invoke(Utils.GetOrAddComponent<T>(go));
        });
    }

    #endregion

    #region Close

    public void ClosePopupUI(UI_Popup popup)
    {
        if (_popupStack.Count == 0)
            return;

        if (_popupStack.Peek() != popup)
        {
            Debug.LogWarning("[UIManager] Close popup failed: not on top of stack");
            return;
        }

        ClosePopupUI();
    }

    public void ClosePopupUI()
    {
        if (_popupStack.Count == 0)
            return;

        UI_Popup popup = _popupStack.Pop();
        Managers.Resource.Destroy(popup.gameObject);
        _order--;
    }

    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0)
            ClosePopupUI();
    }

    public int GetPopupCount()
    {
        return _popupStack.Count;
    }

    #endregion

    public void Clear()
    {
        CloseAllPopupUI();
        SceneUI = null;
    }
}
