using Assets.Scripts.DOMAIN.Server.Interfaces;
using System;
using System.Threading;

namespace Assets.Scripts.DOMAIN.Server
{
    public class GameTimeManager : IGameTimeManager
    {
        private Timer tickTimer;

        public int Day { get; private set; }
        public int Month { get; private set; }
        public int Year { get; private set; }

        public event Action OnDayChanged;
        public event Action OnMonthChanged;
        public event Action OnYearChanged;

        public void StartTicks(float tickRate)
        {
            if (tickTimer != null) return;

            tickTimer = new Timer(TickCallback, null, TimeSpan.Zero, TimeSpan.FromSeconds(tickRate));
        }

        public void StopTicks()
        {
            throw new NotImplementedException();
        }

        private void TickCallback(object state)
        {
            Day++;

            if (Day > GetDaysInMonth(Month))
            {
                Day = 1;
                Month++;

                OnDayChanged?.Invoke();
                OnMonthChanged?.Invoke();

                if (Month > 12)
                {
                    Month = 1;
                    Year++;

                    OnYearChanged?.Invoke();
                }
            }
            else
            {
                OnDayChanged?.Invoke();
            }
        }

        private int GetDaysInMonth(int month)
        {
            return month switch
            {
                2 => 28,
                4 or 6 or 9 or 11 => 30,
                _ => 31
            };
        }
    }
}
