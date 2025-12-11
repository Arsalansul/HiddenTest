using System;
using UnityEngine;
using Views;

namespace Core
{
    public class TimerController : MonoBehaviour
    {
        [SerializeField] private TimerView timerView;

        private float timer;
        private bool active;
        
        public event Action OnTimerEnd;

        public void InitTimer(float time)
        {
            SetTimer(time);
            active = true;
            timerView.gameObject.SetActive(true);
        }

        public void StopTimer()
        {
            active = false;
        }

        public void HideTimer()
        {
            timerView.gameObject.SetActive(false);
        }

        private void SetTimer(float time)
        {
            timer = time;
            timerView.SetTimerText(timer);
        }

        private void Update()
        {
            if (!active) return;
            if (timer <= 0)
            {
                active = false;
                OnTimerEnd?.Invoke();
                return;
            }
            SetTimer(timer - Time.deltaTime);
        }
    }
}