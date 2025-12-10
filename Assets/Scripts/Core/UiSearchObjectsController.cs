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
        
        private Dictionary<HiddenObjectType, UiSearchObjectView> uiSearchObjects = new();

        public void InitSearchObjectsList(HiddenObjectsListType hiddenObjectsListType, List<HiddenObjectType> hiddenObjectList)
        {
            uiSearchObjects.Clear();
            
            for (int i = 0; i < hiddenObjectList.Count; i++)
            {
                var hiddeObjectConfig = hiddenObjectsConfig.FirstOrDefault(c => c.type == hiddenObjectList[i]);
                if (hiddeObjectConfig == null)
                {
                    Debug.LogError("Add HiddenObjectConfig");
                    continue;
                }
                var uiSearchObjectView = Instantiate(uiSearchObjectViewSettings.prefab, uiSearchObjectViewSettings.container);//TODO pool
                uiSearchObjectView.SetImage(hiddeObjectConfig.uiSprite);
                uiSearchObjectView.SetText(hiddeObjectConfig.name);
                SwitchViewType(hiddenObjectsListType, uiSearchObjectView);
                
                uiSearchObjects.Add(hiddenObjectList[i], uiSearchObjectView);
            }
        }

        public void RemoveSearchObject(HiddenObjectType hiddenObjectType)
        {
            var uiSearchObjectView = uiSearchObjects[hiddenObjectType];
            uiSearchObjects.Remove(hiddenObjectType);
            Destroy(uiSearchObjectView.gameObject);//TODO pool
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
    }
}