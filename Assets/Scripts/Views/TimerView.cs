using UnityEngine;
using UnityEngine.UI;

namespace Views
{
    public class TimerView : MonoBehaviour
    {
        [SerializeField] private Text timerText;

        public void SetTimerText(float time)
        {
            timerText.text = $"{time:00:00}";
        }
    }
}