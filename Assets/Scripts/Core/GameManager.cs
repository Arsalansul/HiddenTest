using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [Inject] private List<LevelSettings> levelSettingsList;
        [Inject] private HiddenObjectsController hiddenObjectsController;
        [Inject] private UiSearchObjectsController uiSearchObjectsController;

        private void Start()
        {
            hiddenObjectsController.InitHiddenObjects(levelSettingsList[0].hiddenObjectsPositionsList);
            uiSearchObjectsController.InitSearchObjectsList(levelSettingsList[0].hiddenObjectsListType,
                levelSettingsList[0].hiddenObjectsPositionsList.Select(h => h.type).ToList());
        }

        private void OnHiddenObjectClicked(HiddenObjectType hiddenObjectType)
        {
            uiSearchObjectsController.RemoveSearchObject(hiddenObjectType);
            hiddenObjectsController.RemoveFoundObject(hiddenObjectType);
        }

        private void OnEnable()
        {
            hiddenObjectsController.OnFoundObject += OnHiddenObjectClicked;
        }

        private void OnDisable()
        {
            hiddenObjectsController.OnFoundObject -= OnHiddenObjectClicked;
        }
    }
}