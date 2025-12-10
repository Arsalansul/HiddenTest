using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Views;
using Zenject;

namespace Core
{
    public class HiddenObjectsController : MonoBehaviour
    {
        [Inject] private HiddenObjectViewSettings hiddenObjectViewSettings;
        [Inject] private List<HiddenObject> hiddenObjectsConfig;
        [Inject] private HiddenObjectView.Factory viewFactory;

        private Dictionary<HiddenObjectView, HiddenObjectType> hiddenObjectViews = new();

        public event Action<HiddenObjectType> OnFoundObject;
        public int HiddenObjectsCount => hiddenObjectViews.Count;

        public void InitHiddenObjects(List<HiddenObjectPosition> hiddenObjectsPositionsList)
        {
            UnsubAll();
            hiddenObjectViews.Clear();
            
            for (int i = 0; i < hiddenObjectsPositionsList.Count; i++)
            {
                var hiddeObjectConfig = hiddenObjectsConfig.FirstOrDefault(c => c.type == hiddenObjectsPositionsList[i].type);
                if (hiddeObjectConfig == null)
                {
                    Debug.LogError("Add HiddenObjectConfig");
                    continue;
                }

                var hiddenObject = viewFactory.Spawn();
                hiddenObject.SetImage(hiddeObjectConfig.sceneSprite);
                hiddenObject.SetLocalPosition(hiddenObjectsPositionsList[i].position);
                hiddenObject.OnClick += OnHiddenObjectClick;
                
                hiddenObjectViews.Add(hiddenObject, hiddenObjectsPositionsList[i].type);
            }
        }

        public void RemoveFoundObject(HiddenObjectType hiddenObjectType)
        {
            var hiddenObjectView = hiddenObjectViews.First(v => v.Value == hiddenObjectType).Key;
            hiddenObjectViews.Remove(hiddenObjectView);
            StartCoroutine(hiddenObjectView.FadeOut(1f, OnFadeFoundObjectView));
        }

        private void OnFadeFoundObjectView(HiddenObjectView hiddenObjectView)
        {
            viewFactory.Despawn(hiddenObjectView);
        }

        private void OnHiddenObjectClick(HiddenObjectView hiddenObject)
        {
            if (!hiddenObjectViews.ContainsKey(hiddenObject))
            {
                Debug.LogError("Object not found");
                return;
            }
            
            OnFoundObject?.Invoke(hiddenObjectViews[hiddenObject]);
        }

        private void UnsubAll()
        {
            foreach (var hiddenObjectView in hiddenObjectViews)
            {
                hiddenObjectView.Key.OnClick -= OnHiddenObjectClick;
            }
        }

        private void OnDestroy()
        {
            UnsubAll();
        }
    }
}