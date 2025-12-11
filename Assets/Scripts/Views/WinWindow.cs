using System;
using UnityEngine;
using UnityEngine.UI;

namespace Views
{
    public class WinWindow : MonoBehaviour
    {
        [SerializeField] private Button nextLevelButton;

        public event Action OnNextLevelButton;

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
            nextLevelButton.onClick.AddListener(() => OnNextLevelButton?.Invoke());
        }

        private void OnDisable()
        {
            nextLevelButton.onClick.RemoveAllListeners();
        }
    }
}