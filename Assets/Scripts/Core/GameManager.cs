using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [Inject] private LevelsController levelsController;
        [Inject] private InputSystem_Actions inputSystemActions;
        [Inject] private WindowsController windowsController;

        private void Start()
        {
            levelsController.SetLevel(0);
        }

        private void OnEnable()
        {
            inputSystemActions.UI.Cancel.performed += OnCancelPerformed;
            levelsController.OnGameOver += windowsController.GameOver;
            levelsController.OnGameWin += windowsController.Win;
            windowsController.OnRematch += levelsController.Rematch;
            windowsController.OnNextLevel += levelsController.NextLevel;
        }

        private void OnDisable()
        {
            inputSystemActions.UI.Cancel.performed -= OnCancelPerformed;
            levelsController.OnGameOver -= windowsController.GameOver;
            levelsController.OnGameWin -= windowsController.Win;
            windowsController.OnRematch -= levelsController.Rematch;
            windowsController.OnNextLevel -= levelsController.NextLevel;
        }

        private void OnCancelPerformed(InputAction.CallbackContext obj)
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
            return;
#endif
            Application.Quit();
        }
    }
}