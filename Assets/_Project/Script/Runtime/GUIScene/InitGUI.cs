using _Project.Script.Runtime.Manager;
using UnityEngine;

namespace _Project.Script.Runtime.GUIScene
{
    public class InitGUI : MonoBehaviour
    {
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private GameObject titleScreen;
        [SerializeField] private GameObject gameScreen;
        
        private void Awake()
        {
            // if (!GUIManager.Instance.FadeOutAndLoadScreen(0))
            //     Debug.LogError($"{nameof(InitGUI)} init failed");
            GUIManager.Instance.InitializeGUI(loadingScreen, titleScreen,  gameScreen);
        }
    }
}