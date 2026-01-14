using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Script.Runtime.Manager;
using UnityEngine;

public class InitSceneInit : MonoBehaviour
{
    #region Variables
    
    private InitSceneUI _initSceneUI;        // cache
    private bool _isInstance;
    
    #endregion
    
    #region Inspector Variables
    
    [Header("Managers")]
    [SerializeField] private GameObject[] managerPrefabContainer;
    // [SerializeField] private GameObject objInitSceneUI;
    
    #endregion


    #region Unity Methods
    
    private async void Start()
    {
        try
        {
            // GUI 씬 Addtive Load
            await SceneLoadManager.LoadSceneAdditive(SceneType.GUI);
            
            // 매니저 인스턴스화 코루틴 시작
            StartCoroutine(InstanceManager());
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    #endregion
    
    #region Custom Methods
    
    // 게임 진행에 필요한 매니저들을 인스턴스화 하는 코루틴
    private IEnumerator InstanceManager()
    {
        var initCount = 0;
        // 메니저 생성 대기
        yield return new WaitForSeconds(0.5f);
        
        var initSceneUI = GUIManager.Instance.LoadingScreen.GetComponent<InitSceneUI>();
        
        // 메니저 생성
        foreach (var manager in managerPrefabContainer)
        {
            initCount++;
            yield return new WaitForSeconds(0.5f);
            
            // 메니저 생성 스크립트 필요
            Instantiate(manager);
            
            initSceneUI.SetLoadingText($"Loading... {initCount}/{managerPrefabContainer.Length}");
            initSceneUI.SetLoadingSlider((float)initCount / managerPrefabContainer.Length);
        }
        yield return new WaitForSeconds(0.5f);
        // 생성 완료
        initSceneUI.SetLoadingText("Loading Complete");
        yield return new WaitForSeconds(0.5f);
        
        // 씬 전환
        // SceneLoadManager.Instance.LoadScene(SceneType.Title);
        GUIManager.Instance.FadeOutAndLoadScreen(1);
    }
    
    #endregion
}
