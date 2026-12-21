using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OrbitX
{
    // Creates small .wav files and plays them
    public static class Sound
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        static extern int mciSendString(string command, System.Text.StringBuilder result, int length, IntPtr window);

        public static bool On = true;

        public static void Start()
        {
            Load("music", new double[] { 110, 165, 220 }, 8, 2500);
            Load("click", new double[] { 880 }, 0.08, 9000);
            Load("good", new double[] { 660, 990 }, 0.35, 8000);
            Load("bad", new double[] { 180 }, 0.35, 9000);
            Run("play music repeat");
        }

        static void Load(string name, double[] notes, double seconds, int volume)
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, name + ".wav");
            if (!File.Exists(file)) MakeWav(file, notes, seconds, volume);
            Run("open \"" + file + "\" type mpegvideo alias " + name);
        }

        static void MakeWav(string file, double[] notes, double seconds, int volume)
        {
            int rate = 22050, count = (int)(rate * seconds);
            using (BinaryWriter w = new BinaryWriter(File.Create(file)))
            {
                w.Write("RIFF".ToCharArray()); w.Write(36 + count * 2);
                w.Write("WAVEfmt ".ToCharArray()); w.Write(16);
                w.Write((short)1); w.Write((short)1);
                w.Write(rate); w.Write(rate * 2);
                w.Write((short)2); w.Write((short)16);
                w.Write("data".ToCharArray()); w.Write(count * 2);
                for (int i = 0; i < count; i++)
                {
                    double t = (double)i / rate, wave = 0;
                    foreach (double f in notes) wave += Math.Sin(2 * Math.PI * f * t);
                    double fade = Math.Min(1, Math.Min(t, seconds - t) * (seconds > 1 ? 1 : 60));
                    w.Write((short)(wave / notes.Length * fade * volume));
                }
            }
        }

        static void Run(string command) { mciSendString(command, null, 0, IntPtr.Zero); }

        public static void Play(string name)
        {
            if (On) Run("play " + name + " from 0");
        }

        public static void Toggle()
        {
            On = !On;
            Run(On ? "play music repeat" : "stop music");
        }
    }
}
