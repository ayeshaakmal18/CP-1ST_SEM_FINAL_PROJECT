using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace OrbitX
{
    // All file handling lives here
    public static class FileManager
    {
        static string folder = Path.Combine(Application.StartupPath, "Data");
        static string planetFile = Path.Combine(folder, "planets.txt");
        static string historyFile = Path.Combine(folder, "history.txt");

        public static List<Planet> LoadPlanets()
        {
            Directory.CreateDirectory(folder);
            if (!File.Exists(planetFile)) CreatePlanetFile();

            List<Planet> list = new List<Planet>();
            foreach (string line in File.ReadAllLines(planetFile))
            {
                string[] p = line.Split('|');
                if (p.Length != 6) continue;   // skip bad lines

                double size, dist, days;
                CultureInfo c = CultureInfo.InvariantCulture;
                if (!double.TryParse(p[1], NumberStyles.Any, c, out size)) continue;
                if (!double.TryParse(p[2], NumberStyles.Any, c, out dist)) continue;
                if (!double.TryParse(p[3], NumberStyles.Any, c, out days) || days <= 0) continue;

                list.Add(new Planet
                {
                    Name = p[0],
                    Diameter = size,
                    Distance = dist,
                    Period = days,
                    Color = p[4],
                    Fact = p[5],
                    Angle = list.Count * 47
                });
            }
            return list;
        }

        static void CreatePlanetFile()
        {
            string[] data =
            {
                "Mercury|4879|57.9|88|#A8A29E|The smallest planet. One year lasts only 88 days.",
                "Venus|12104|108.2|224.7|#E7B76A|The hottest planet, because thick clouds trap heat.",
                "Earth|12756|149.6|365.2|#3B82F6|The only planet known to support life.",
                "Mars|6792|228|687|#D9603B|The Red Planet. It has the giant volcano Olympus Mons.",
                "Jupiter|142984|778.5|4331|#C9A27E|The largest planet. Its Great Red Spot is a huge storm.",
                "Saturn|120536|1432|10747|#E3CF8F|Famous for rings made of ice and rock.",
                "Uranus|51118|2867|30589|#7DD3E0|It spins tipped over on its side.",
                "Neptune|49528|4515|59800|#4263D6|The farthest planet, with very strong winds."
            };
            File.WriteAllLines(planetFile, data);
        }

        public static void SaveHistory(string planet)
        {
            File.AppendAllText(historyFile,
                DateTime.Now.ToString("dd-MM-yyyy HH:mm") + "   " + planet + Environment.NewLine);
        }

        public static string ReadHistory()
        {
            if (!File.Exists(historyFile)) return "No planets explored yet. Click one to start.";
            string[] lines = File.ReadAllLines(historyFile);
            int start = Math.Max(0, lines.Length - 15);   // last 15 only
            return string.Join(Environment.NewLine, lines, start, lines.Length - start);
        }
    }
}