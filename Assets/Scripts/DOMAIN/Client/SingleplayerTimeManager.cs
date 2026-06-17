using Assets.Scripts.DOMAIN.Server.Interfaces;
using System;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.DOMAIN.Client
{
    class SingleplayerTimeManager : MonoBehaviour, IGameTimeManager
    {
        [SerializeField] private TMP_Text DateLabel;

        public int Day => currentDay;
        public int Month => currentMonth;
        public int Year => currentYear;

        public event Action OnDayChanged;
        public event Action OnMonthChanged;
        public event Action OnYearChanged;

        private int currentYear = 1;
        private int currentMonth = 1;
        private int currentDay = 1;
        private float timer = 0f;
        public bool isPaused = true;
        public int daysPerMonth = 30;
        public float secondsPerDay = 1f;

        public void StartTicks(float tickRate)
        {
            throw new NotImplementedException();
        }

        public void StopTicks()
        {
            throw new NotImplementedException();
        }

        private void Update()
        {
            if (isPaused) return;

            timer += UnityEngine.Time.deltaTime;

            if (timer >= secondsPerDay)
            {
                timer -= secondsPerDay;
                OnDayPassed();
            }
        }

        private void OnDayPassed()
        {
            DateLabel.text = $"Day {currentDay}. Month {currentMonth}. Year {currentYear}";

            OnDayChanged?.Invoke();

            if (currentDay >= daysPerMonth)
            {
                currentDay = 1;
                if (currentMonth >= 12)
                {
                    currentMonth = 1;
                    currentYear++;
                    OnYearChanged?.Invoke();
                }
                else
                {
                    currentMonth++;
                }
                OnMonthChanged?.Invoke();
            }
            else
            {
                currentDay++;
            }
        }

        public void ToogleGameTime()
        {
            if (isPaused) isPaused = false;
            else isPaused = true;
        }
    }
}
