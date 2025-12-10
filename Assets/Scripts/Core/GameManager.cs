using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [Inject] private List<LevelSettings> levelSettingsList;
        [Inject] private HiddenObjectsController hiddenObjectsController;

        private void Start()
        {
            hiddenObjectsController.InitHiddenObjects(levelSettingsList[0].hiddenObjectsPositionsList);
        }

        private void OnHiddenObjectClicked(HiddenObjectType hiddenObjectType)
        {
            Debug.Log(hiddenObjectType);
        }

        private void OnEnable()
        {
            hiddenObjectsController.OnHiddenObjectClicked += OnHiddenObjectClicked;
        }

        private void OnDisable()
        {
            hiddenObjectsController.OnHiddenObjectClicked -= OnHiddenObjectClicked;
        }
    }
}