using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneLoadManager : ManagerBase<SceneLoadManager>
{
    #region Variables
    private static SceneType _currentSceneType;
    #endregion

    #region Unity Methods
    
    private void Start()
    {
        _currentSceneType = SceneType.None;
    }

    #endregion

    #region Custom Methods
    
    public void LoadScene(SceneType sceneType)
    {
        try
        {
            // 씬 중복 전환 방지
            if (_currentSceneType == sceneType)
            {
                Debug.Log($"Already in {sceneType} scene.");
                return;
            }

            // 씬 전환 처리
            _currentSceneType = sceneType;
            Addressables.LoadSceneAsync(_currentSceneType.ToString()).Completed += OnSceneLoaded;
            Debug.Log($"Loading {sceneType} scene...");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    // 씬이 게임 씬인지 확인하는 메서드
    public bool IsSceneGame()
    {
        return _currentSceneType == SceneType.Game;
    }
    
    public bool IsSceneTitle()
    {
        return _currentSceneType == SceneType.Title;
    }
    
    #endregion

    public static Task LoadSceneAdditive(SceneType sceneType)
    {
        try
        {
            Debug.Log($"Loading {sceneType.ToString()} scene...");
            _currentSceneType = sceneType;
            Addressables.LoadSceneAsync(sceneType.ToString(), LoadSceneMode.Additive).Completed += OnSceneLoaded;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        return Task.CompletedTask;
    }
    
    private static void OnSceneLoaded(AsyncOperationHandle<SceneInstance> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Addressable Scene Loaded Successfully");
        }
        else
        {
            Debug.LogError("Failed to load scene: " + handle.OperationException);
        }
    }
}
