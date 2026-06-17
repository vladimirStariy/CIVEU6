using System;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IGameTimeManager
    {
        void StartTicks(float tickRate);
        void StopTicks();

        int Day { get; }
        int Month { get; }
        int Year { get; }

        event Action OnDayChanged; // Событие изменения дня
        event Action OnMonthChanged; // Событие изменения месяца
        event Action OnYearChanged; // Событие изменения года
    }
}
