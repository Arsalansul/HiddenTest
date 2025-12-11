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

        private Dictionary<HiddenObjectType, HiddenObjectView> hiddenObjectViews = new();

        public event Action<HiddenObjectType> OnFoundObject;
        public int HiddenObjectsCount => hiddenObjectViews.Count;

        public void InitHiddenObjects(List<HiddenObjectPosition> hiddenObjectsPositionsList)
        {
            DespawnAll();
            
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
                
                hiddenObjectViews.Add(hiddeObjectConfig.type, hiddenObject);
            }
        }

        public void RemoveFoundObject(HiddenObjectType hiddenObjectType)
        {
            var hiddenObjectView = hiddenObjectViews[hiddenObjectType];
            hiddenObjectView.OnClick -= OnHiddenObjectClick;
            hiddenObjectViews.Remove(hiddenObjectType);
            StartCoroutine(hiddenObjectView.FadeOut(1f, OnFadeFoundObjectView));
        }

        public void SetInteractable(HiddenObjectType hiddenObjectType, bool interactable)
        {
            var hiddenObjectView = hiddenObjectViews[hiddenObjectType];
            hiddenObjectView.SetInteractable(interactable);
        }

        private void OnFadeFoundObjectView(HiddenObjectView hiddenObjectView)
        {
            viewFactory.Despawn(hiddenObjectView);
        }

        private void OnHiddenObjectClick(HiddenObjectView hiddenObject)
        {
            var type = hiddenObjectViews.First(v => v.Value == hiddenObject).Key;
            OnFoundObject?.Invoke(type);
        }

        private void UnsubAll()
        {
            foreach (var hiddenObjectView in hiddenObjectViews)
            {
                hiddenObjectView.Value.OnClick -= OnHiddenObjectClick;
            }
        }

        private void DespawnAll()
        {
            UnsubAll();
            foreach (var hiddenObjectView in hiddenObjectViews)
            {
                viewFactory.Despawn(hiddenObjectView.Value);
            }
            hiddenObjectViews.Clear();
        }

        private void OnDestroy()
        {
            UnsubAll();
        }
    }
}