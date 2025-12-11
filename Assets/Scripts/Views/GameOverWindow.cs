using System;
using UnityEngine;
using UnityEngine.UI;

namespace Views
{
    public class GameOverWindow : MonoBehaviour
    {
        [SerializeField] private Button rematchButton;

        public event Action OnRematchButton;

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
        
        private void OnEnable()
        {
            rematchButton.onClick.AddListener(() => OnRematchButton?.Invoke());
        }

        private void OnDisable()
        {
            rematchButton.onClick.RemoveAllListeners();
        }
    }
}