using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Views
{
    public class HiddenObjectView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image image;
        [SerializeField] private RectTransform rectTransform;
        
        public event Action<HiddenObjectView> OnClick; 

        public void OnPointerClick(PointerEventData eventData)
        {
            OnClick?.Invoke(this);
        }

        public void SetImage(Sprite sprite)
        {
            image.sprite = sprite;
            image.SetNativeSize();
        }

        public void SetLocalPosition(Vector2 position)
        {
            rectTransform.localPosition = position;
        }
        
        public IEnumerator FadeOut(float fadeTime, Action<HiddenObjectView> callback)
        {
            image.raycastTarget = false;
            var startColor = image.color;
            var endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

            float elapsedTime = 0f;
            while (elapsedTime < fadeTime)
            {
                elapsedTime += Time.deltaTime;
                image.color = Color.Lerp(startColor, endColor, elapsedTime / fadeTime);
                yield return null;
            }

            image.color = endColor;
            callback?.Invoke(this);
        }

        public void SetInteractable(bool interactable)
        {
            image.raycastTarget = interactable;
        }
        
        private void OnSpawn()
        {
            image.raycastTarget = true;
            var startColor = image.color;
            image.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
            SetInteractable(false);
        }

        public class Factory : MemoryPool<HiddenObjectView>
        {
            protected override void OnDespawned(HiddenObjectView view)
            {
                base.OnDespawned(view);
                view.gameObject.SetActive(false);
            }

            protected override void OnCreated(HiddenObjectView view)
            {
                base.OnCreated(view);
                view.gameObject.SetActive(false);
            }

            protected override void OnSpawned(HiddenObjectView view)
            {
                base.OnSpawned(view);
                view.OnSpawn();
                view.gameObject.SetActive(true);
            }
        }
    }
}