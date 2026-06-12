using System;
using System.Collections.Generic;

namespace GameEngine
{
    public class Zone
    {
        private DateTime lastShrink;
        public int IntervalSeconds { get; set; }
        public int CurrentSpikeLine { get; private set; }

        public Zone(int interval)
        {
            lastShrink = DateTime.Now;
            IntervalSeconds = interval;
            CurrentSpikeLine = 0;
        }

        public bool Update(Map map, List<Enemy> enemies)
        {
            if ((DateTime.Now - lastShrink).TotalSeconds >= IntervalSeconds)
            {
                CurrentSpikeLine++;
                lastShrink = DateTime.Now;

                if (CurrentSpikeLine < map.Height - 1)
                {
                    for (int x = 1; x < map.Width - 1; x++)
                    {
                        if (map[CurrentSpikeLine, x] == 'X' || map[CurrentSpikeLine, x] == 'Z') return true;
                        if (map[CurrentSpikeLine, x] != '#') map[CurrentSpikeLine, x] = '&';
                    }
                }
            }
            return false;
        }
    }
}