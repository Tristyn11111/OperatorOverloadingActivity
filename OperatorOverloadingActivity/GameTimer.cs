using System;
namespace OperatorOverloadingActivity
{
    public class GameTimer
    {
        public int Minutes { get; set; }
        public int Seconds { get; set; }
        public GameTimer(int minutes, int seconds)
        {
            Minutes = minutes;
            Seconds = seconds;
        }
        // Overload ++ to add one second (handles roll-over to next minute)
        public static GameTimer operator ++(GameTimer timer)
        {
            int totalSeconds = timer.Minutes * 60 + timer.Seconds + 1;
            return new GameTimer(totalSeconds / 60, totalSeconds % 60);
        }
        // Overload -- to subtract one second (handles roll-over below zero)
        public static GameTimer operator --(GameTimer timer)
        {
            int totalSeconds = timer.Minutes * 60 + timer.Seconds - 1;
            if (totalSeconds < 0)
                totalSeconds = 0;
            return new GameTimer(totalSeconds / 60, totalSeconds % 60);
        }
        public override string ToString()
        {
            return $"{Minutes:D2}:{Seconds:D2}";
        }
    }
}