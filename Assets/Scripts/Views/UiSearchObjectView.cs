using UnityEngine;
using UnityEngine.UI;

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
    }
}