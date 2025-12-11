using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Views
{
    public class UiSearchObjectView : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Text text;
        
        public void SetImage(Sprite sprite)
        {
            image.sprite = sprite;
            image.SetNativeSize();
        }

        public void SetText(string value)
        {
            text.text = value;
        }

        public void EnableImage(bool enable)
        {
            image.gameObject.SetActive(enable);
        }

        public void EnableText(bool enable)
        {
            text.gameObject.SetActive(enable);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public class Factory : MemoryPool<UiSearchObjectView>
        {
            protected override void OnDespawned(UiSearchObjectView view)
            {
                base.OnDespawned(view);
                view.gameObject.SetActive(false);
            }

            protected override void OnCreated(UiSearchObjectView view)
            {
                base.OnCreated(view);
                view.gameObject.SetActive(false);
            }

            protected override void OnSpawned(UiSearchObjectView view)
            {
                base.OnSpawned(view);
                view.gameObject.SetActive(false);
            }
        }
    }
}