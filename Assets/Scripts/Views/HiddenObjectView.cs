using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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
        
        private void OnEnable()
        {
            image.SetNativeSize();
        }
    }
}