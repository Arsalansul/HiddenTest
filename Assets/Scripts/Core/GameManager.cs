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

        private void Start()
        {
            levelsController.SetLevel(0);
        }

        private void OnEnable()
        {
            inputSystemActions.UI.Cancel.performed += OnCancelPerformed;
            levelsController.OnGameOver += OnGameOver;
            levelsController.OnGameWin += OnGameWin;
        }

        private void OnDisable()
        {
            inputSystemActions.UI.Cancel.performed -= OnCancelPerformed;
            levelsController.OnGameOver -= OnGameOver;
            levelsController.OnGameWin -= OnGameWin;
        }

        private void OnCancelPerformed(InputAction.CallbackContext obj)
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
            return;
#endif
            Application.Quit();
        }

        private void OnGameOver()
        {
            Debug.Log("Game Over");
        }

        private void OnGameWin()
        {
            Debug.Log("Game Win");
            levelsController.NextLevel();
        }
    }
}