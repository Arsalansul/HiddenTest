using System;
using UnityEngine;
using Views;

namespace Core
{
    public class WindowsController : MonoBehaviour
    {
        [SerializeField] private GameOverWindow gameOverWindow;
        [SerializeField] private WinWindow winWindow;

        public event Action OnRematch;
        public event Action OnNextLevel;

        private void Awake()
        {
            gameOverWindow.Hide();
            winWindow.Hide();
        }
        
        public void GameOver()
        {
            gameOverWindow.Show();
        }

        public void Win()
        {
            winWindow.Show();
        }
        
        private void OnEnable()
        {
            gameOverWindow.OnRematchButton += OnRematchButton;
            winWindow.OnNextLevelButton += OnNextLevelButton;
        }

        private void OnDisable()
        {
            gameOverWindow.OnRematchButton -= OnRematchButton;
            winWindow.OnNextLevelButton -= OnNextLevelButton;
        }

        private void OnNextLevelButton()
        {
            winWindow.Hide();
            OnNextLevel?.Invoke();
        }

        private void OnRematchButton()
        {
            gameOverWindow.Hide();
            OnRematch?.Invoke();
        }
    }
}