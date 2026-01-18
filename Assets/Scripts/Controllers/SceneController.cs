using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public static class SceneController
{
    private static string[] scenes = { "level_1", "level_2", "WinScreen", "DeathScreen"};
    private static int currentSceneIndex = 0;
    private static SceneDelayRunner delayRunner;
    private static Coroutine pendingSceneChange;

    private class SceneDelayRunner : MonoBehaviour { }

    private static SceneDelayRunner GetDelayRunner()
    {
        if (delayRunner != null) return delayRunner;

        var go = new GameObject("SceneDelayRunner");
        UnityEngine.Object.DontDestroyOnLoad(go);
        delayRunner = go.AddComponent<SceneDelayRunner>();
        return delayRunner;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SyncSceneIndex(SceneManager.GetActiveScene().name);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SyncSceneIndex(scene.name);
    }

    private static void SyncSceneIndex(string sceneName)
    {
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i] == sceneName)
            {
                currentSceneIndex = i;
                return;
            }
        }
    }


    public static bool nextScene()
    {
        bool successful;

        currentSceneIndex++;

        if(currentSceneIndex >= scenes.Length || currentSceneIndex < 0)
        {
            Debug.Log("Can't move to this scene, there is no screen.");
            successful = false;
            return successful;
        }
        Debug.Log("next scene");
        SceneManager.LoadScene(scenes[currentSceneIndex]);
        successful = true;
        
        return successful;
    }

    public static bool prevScene()
    {
        bool successful;

        currentSceneIndex++;

        if (currentSceneIndex >= scenes.Length || currentSceneIndex < 0)
        {
            Debug.Log("Can't move to this scene, there is no screen.");
            successful = false;
            return successful;
        }
        Debug.Log("previous scene");
        SceneManager.LoadScene(scenes[currentSceneIndex]);
        successful = true;

        return successful;
    }

    public static bool setScene(int sceneIndex)
    {
        bool successful;

        currentSceneIndex = sceneIndex;

        if (currentSceneIndex >= scenes.Length || currentSceneIndex < 0)
        {
            Debug.Log("Can't move to this scene, there is no screen.");
            successful = false;
            return successful;
        }
        Debug.Log($"set scene to {scenes[currentSceneIndex]}");
        SceneManager.LoadScene(scenes[currentSceneIndex]);
        successful = true;

        return successful;
    }

    public static async void SetSceneAfter(int sceneIndex, float secondsToWait)
    {
        var runner = GetDelayRunner();

        if (pendingSceneChange != null)
        {
            runner.StopCoroutine(pendingSceneChange);
        }

        pendingSceneChange = runner.StartCoroutine(SetSceneAfterCoroutine(sceneIndex, secondsToWait));
    }

    private static IEnumerator SetSceneAfterCoroutine(int sceneIndex, float secondsToWait)
    {
        Debug.Log($"setting scene to index: {sceneIndex} after {secondsToWait}");
        yield return new WaitForSecondsRealtime(secondsToWait);
        Debug.Log($"setting scene back to level {sceneIndex}");
        setScene(sceneIndex);
    }
}
