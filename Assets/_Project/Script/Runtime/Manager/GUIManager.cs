using UnityEngine;

namespace _Project.Script.Runtime.Manager
{
    public class GUIManager: ManagerBase<GUIManager>
    {
        public GameObject LoadingScreen { get; private set; }
        public GameObject TitleScreen { get; private set; }
        public GameObject GameScreen { get; private set; }

        public void InitializeGUI(GameObject loadingScreen, GameObject titleScreen, GameObject gameScreen)
        {
            LoadingScreen = loadingScreen;
            TitleScreen = titleScreen;
            GameScreen = gameScreen;

            FadeOutAndLoadScreen(0);
        }
        
        public bool FadeOutAndLoadScreen(int sceneIndex)
        {
            switch (sceneIndex)
            {
                case 0: // Loading Screen
                    LoadingScreen.SetActive(true);
                    TitleScreen.SetActive(false);
                    GameScreen.SetActive(false);
                    break;
                case 1: // Title Screen
                    LoadingScreen.SetActive(false);
                    TitleScreen.SetActive(true);
                    GameScreen.SetActive(false);
                    break;
                case 2: // Game Screen
                    LoadingScreen.SetActive(false);
                    TitleScreen.SetActive(false);
                    GameScreen.SetActive(true);
                    break;
                default:
                    Debug.LogError("Invalid scene index");
                    return false;
            }
            return true;
        }
    }
}