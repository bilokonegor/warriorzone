using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace Gui
{
    public class AudioManager
    {
        private Dictionary<string, WindowsMediaPlayer> players = new Dictionary<string, WindowsMediaPlayer>();
        private string soundsPath;

        public AudioManager()
        {
            soundsPath = Path.Combine(Application.StartupPath, "Sounds");
        }

        public void LoadSound(string name, string fileName, int volume, bool loop = false)
        {
            var player = new WindowsMediaPlayer();
            player.settings.autoStart = false;
            player.URL = Path.Combine(soundsPath, fileName);
            player.settings.volume = volume;
            if (loop) player.settings.setMode("loop", true);

            players[name] = player;
        }

        public void Play(string name)
        {
            if (players.ContainsKey(name))
            {
                players[name].controls.stop();
                players[name].controls.play();
            }
        }

        public void Stop(string name)
        {
            if (players.ContainsKey(name)) players[name].controls.stop();
        }

        public void StopAll()
        {
            foreach (var p in players.Values) p.controls.stop();
        }
    }
}