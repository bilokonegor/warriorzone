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
                        GameObject tile = map.GetTile(x, CurrentSpikeLine);

                        if (tile is Enemy) return true;

                        if (!(tile is Wall))
                        {
                            map.SetTile(x, CurrentSpikeLine, new SpikeObj());
                        }
                    }
                }
            }
            return false;
        }
    }
}