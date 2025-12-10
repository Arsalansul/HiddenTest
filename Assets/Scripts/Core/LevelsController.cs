using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Core
{
    public class LevelsController : MonoBehaviour
    {
        [Inject] private List<LevelSettings> levelSettingsList;
        [Inject] private HiddenObjectsController hiddenObjectsController;
        [Inject] private UiSearchObjectsController uiSearchObjectsController;
        [Inject] private TimerController timerController;

        public event Action OnGameOver;
        public event Action OnGameWin;

        private int currentLevel;
        
        public void SetLevel(int level)
        {
            currentLevel = level;

            if (currentLevel >= levelSettingsList.Count)
            {
                Debug.Log("No more levels available");
                return;
            }
            SetLevel(levelSettingsList[currentLevel]);
        }

        public void NextLevel()
        {
            SetLevel(currentLevel + 1);
        }
        
        private void SetLevel(LevelSettings levelSettings)
        {
            hiddenObjectsController.InitHiddenObjects(levelSettings.hiddenObjectsPositionsList);
            uiSearchObjectsController.InitSearchObjectsList(levelSettings.hiddenObjectsListType, levelSettings.hiddenObjectsPositionsList.Select(h => h.type).ToList());
            timerController.InitTimer(levelSettings.timerSettings.timeInSeconds);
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

        private void OnEnable()
        {
            timerController.OnTimerEnd += OnTimerEnded;
            hiddenObjectsController.OnFoundObject += OnHiddenObjectClicked;
        }

        private void OnDisable()
        {
            timerController.OnTimerEnd -= OnTimerEnded;
            hiddenObjectsController.OnFoundObject -= OnHiddenObjectClicked;
        }
    }
}