using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Core
{
    public class LevelsController : MonoBehaviour
    {
        [Inject] private LevelsConfig levelsConfig;
        [Inject] private HiddenObjectsController hiddenObjectsController;
        [Inject] private UiSearchObjectsController uiSearchObjectsController;
        [Inject] private TimerController timerController;

        public event Action OnGameOver;
        public event Action OnGameWin;

        private int currentLevel;
        
        public void SetLevel(int level)
        {
            currentLevel = level;

            if (currentLevel >= levelsConfig.levelSettings.Count)
            {
                Debug.Log("No more levels available");
                return;
            }
            SetLevel(levelsConfig.levelSettings[currentLevel]);
        }

        public void NextLevel()
        {
            SetLevel(currentLevel + 1);
        }

        public void Rematch()
        {
            SetLevel(currentLevel);
        }
        
        private void SetLevel(LevelSettings levelSettings)
        {
            hiddenObjectsController.InitHiddenObjects(levelSettings.hiddenObjectsPositionsList);
            uiSearchObjectsController.InitSearchObjectsList(levelSettings.hiddenObjectsListType, levelSettings.hiddenObjectsPositionsList.Select(h => h.type).ToList(), levelsConfig.maxSearchObjects);

            if (levelSettings.timerSettings.enabled)
            {
                timerController.InitTimer(levelSettings.timerSettings.timeInSeconds);
            }
            else
            {
                timerController.HideTimer();
            }
        }

        private void OnHiddenObjectClicked(HiddenObjectType hiddenObjectType)
        {
            uiSearchObjectsController.RemoveSearchObject(hiddenObjectType);
            hiddenObjectsController.RemoveFoundObject(hiddenObjectType);

            if (hiddenObjectsController.HiddenObjectsCount == 0)
            {
                timerController.StopTimer();
                OnGameWin?.Invoke();
            }
        }

        private void OnTimerEnded()
        {
            OnGameOver?.Invoke();
        }

        private void OnUiSearchObjectShow(HiddenObjectType hiddenObjectType)
        {
            hiddenObjectsController.SetInteractable(hiddenObjectType, true);
        }

        private void OnEnable()
        {
            timerController.OnTimerEnd += OnTimerEnded;
            hiddenObjectsController.OnFoundObject += OnHiddenObjectClicked;
            uiSearchObjectsController.onShow += OnUiSearchObjectShow;
        }

        private void OnDisable()
        {
            timerController.OnTimerEnd -= OnTimerEnded;
            hiddenObjectsController.OnFoundObject -= OnHiddenObjectClicked;
            uiSearchObjectsController.onShow -= OnUiSearchObjectShow;
        }
    }
}