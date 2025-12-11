using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Views;
using Zenject;

namespace Core
{
    public class UiSearchObjectsController : MonoBehaviour
    {
        [Inject] private UiSearchObjectViewSettings uiSearchObjectViewSettings;
        [Inject] private List<HiddenObject> hiddenObjectsConfig;
        [Inject] private UiSearchObjectView.Factory viewFactory;

        public event Action<HiddenObjectType> onShow;
        
        private Dictionary<HiddenObjectType, UiSearchObjectView> uiSearchObjects = new();

        private int maxShowCount;
        
        public void InitSearchObjectsList(HiddenObjectsListType hiddenObjectsListType, List<HiddenObjectType> hiddenObjectList, int maxShowCount)
        {
            DespawnAll();
            this.maxShowCount = maxShowCount;
            
            for (int i = 0; i < hiddenObjectList.Count; i++)
            {
                var hiddeObjectConfig = hiddenObjectsConfig.FirstOrDefault(c => c.type == hiddenObjectList[i]);
                if (hiddeObjectConfig == null)
                {
                    Debug.LogError("Add HiddenObjectConfig");
                    continue;
                }

                var uiSearchObjectView = viewFactory.Spawn();
                uiSearchObjectView.SetImage(hiddeObjectConfig.uiSprite);
                uiSearchObjectView.SetText(hiddeObjectConfig.name);
                SwitchViewType(hiddenObjectsListType, uiSearchObjectView);
                
                uiSearchObjects.Add(hiddenObjectList[i], uiSearchObjectView);

                if (i < maxShowCount)
                {
                    Show(hiddenObjectList[i]);
                }
            }
        }

        public void RemoveSearchObject(HiddenObjectType hiddenObjectType)
        {
            var uiSearchObjectView = uiSearchObjects[hiddenObjectType];
            uiSearchObjects.Remove(hiddenObjectType);
            viewFactory.Despawn(uiSearchObjectView);

            if (uiSearchObjects.Count >= maxShowCount)
            {
                var uiSearchObject = uiSearchObjects.ElementAt(maxShowCount - 1);
                Show(uiSearchObject.Key);
            }
        }

        private void Show(HiddenObjectType hiddenObjectType)
        {
            uiSearchObjects[hiddenObjectType].Show();
            onShow?.Invoke(hiddenObjectType);
        }

        private void SwitchViewType(HiddenObjectsListType hiddenObjectsListType, UiSearchObjectView uiSearchObjectView)
        {
            switch (hiddenObjectsListType)
            {
                default:
                case HiddenObjectsListType.sprite:
                    uiSearchObjectView.EnableImage(true);
                    uiSearchObjectView.EnableText(false);
                    break;
                case HiddenObjectsListType.text:
                    uiSearchObjectView.EnableImage(false);
                    uiSearchObjectView.EnableText(true);
                    break;
            }
        }

        private void DespawnAll()
        {
            foreach (var uiSearchObject in uiSearchObjects)
            {
                viewFactory.Despawn(uiSearchObject.Value);
            }
            uiSearchObjects.Clear();
        }
    }
}