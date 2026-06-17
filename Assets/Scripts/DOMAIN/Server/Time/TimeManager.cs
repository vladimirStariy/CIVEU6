using System;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private TMP_Text DateLabel;
    
    public static event Action OnDayTickEvent;
    public static event Action OnMonthTickEvent;
    public static event Action OnYearTickEvent;

    public int currentYear = 1;
    public int currentMonth = 1;
    public int currentDay = 1;
    public int daysPerMonth = 30;
    public float secondsPerDay = 1f;
    
    public static event Action<bool> OnPauseChanged;
    private float timer = 0f;
    public bool isPaused = true;

    private void Update()
    {
        if (isPaused) return;

        timer += Time.deltaTime;

        if (timer >= secondsPerDay)
        {
            timer -= secondsPerDay;
            OnDayPassed();
        }
    }

    private void OnDayPassed()
    {
        DateLabel.text = $"Day {currentDay}. Month {currentMonth}. Year {currentYear}";

        OnDayTickEvent?.Invoke();

        if (currentDay >= daysPerMonth)
        {
            currentDay = 1;
            if (currentMonth >= 12)
            {
                currentMonth = 1;
                currentYear++;
                OnYearTickEvent?.Invoke();
            }
            else
            {
                currentMonth++;
            }
            OnMonthTickEvent?.Invoke();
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