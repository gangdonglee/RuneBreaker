using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Define;

public class SceneManagerEx
{
    public EScene CurrentScene { get; private set; } = EScene.Unknown;

    public void LoadScene(EScene scene)
    {
        Managers.Clear();
        CurrentScene = scene;
        SceneManager.LoadScene(GetSceneName(scene));
    }

    public void LoadSceneAsync(EScene scene, Action onComplete = null)
    {
        Managers.Clear();
        CurrentScene = scene;

        AsyncOperation op = SceneManager.LoadSceneAsync(GetSceneName(scene));
        if (op != null && onComplete != null)
            op.completed += (asyncOp) => onComplete.Invoke();
    }

    private string GetSceneName(EScene scene)
    {
        return System.Enum.GetName(typeof(EScene), scene);
    }

    public void Clear()
    {
    }
}
