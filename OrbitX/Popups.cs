using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OrbitX
{
    public class SmoothPanel : Panel   // no flicker
    {
        public SmoothPanel() { DoubleBuffered = true; }
    }

    public struct Question   // structure
    {
        public string Text;
        public string Answer;
        public List<string> Options;
    }

    // Themed window used by all popups
    public class Popup : Form
    {
        protected FlowLayoutPanel body = new FlowLayoutPanel();

        public Popup(string heading)
        {
            Text = heading;
            ClientSize = new Size(520, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Theme.Panel;
            body.Dock = DockStyle.Fill;
            body.FlowDirection = FlowDirection.TopDown;
            body.WrapContents = false;
            body.AutoScroll = true;
            body.Padding = new Padding(30, 20, 20, 20);
            Controls.Add(body);
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
        }

        protected Label Write(string text, float size, Color color)
        {
            Label l = Theme.Label(text, size, color);
            l.MaximumSize = new Size(body.ClientSize.Width - 60, 0);
            body.Controls.Add(l);
            return l;
        }

        protected Button AddButton(string text, Action click)
        {
            Button b = Theme.Button(text);
            b.Size = new Size(body.ClientSize.Width - 70, 44);
            b.Click += (s, e) => { Sound.Play("click"); click(); };
            body.Controls.Add(b);
            return b;
        }

        public static Popup History()
        {
            Popup p = new Popup("Exploration history");
            p.Write("Your space journey", 18, Theme.Cyan);
            p.Write(FileManager.ReadHistory(), 11, Theme.Text);
            return p;
        }
    }

    public class QuizForm : Popup
    {
        List<Planet> planets;
        Random random = new Random();
        Timer clock = new Timer { Interval = 1000 };
        Label timeLabel;
        int number, score, seconds;
        string player;
        string scoreFile = Path.Combine(Application.StartupPath, "Data", "scores.txt");

        public QuizForm(List<Planet> list) : base("Planet quiz")
        {
            planets = list;
            clock.Tick += (s, e) =>
            {
                seconds--;
                timeLabel.Text = "Time left: " + seconds + " s";
                if (seconds <= 0) { Sound.Play("bad"); Next(); }
            };
            FormClosed += (s, e) => clock.Stop();

            Write("Planet quiz challenge", 20, Theme.Cyan);
            Write("5 questions, 15 seconds each. Enter your name:", 11, Theme.Text);
            TextBox name = new TextBox { Width = 300, Font = new Font("Segoe UI", 13) };
            body.Controls.Add(name);
            Label error = Write("", 10, Color.Salmon);
            AddButton("Start", () =>
            {
                string n = name.Text.Trim();
                if (n.Length < 2 || n.Length > 20 || !n.All(c => char.IsLetter(c) || c == ' '))   // validation
                    error.Text = "Use 2 to 20 letters only.";
                else { player = n; Next(); }
            });
        }

        Question Make()
        {
            Planet right = planets[random.Next(planets.Count)];
            Question q = new Question { Text = right.Fact, Answer = right.Name };
            q.Options = planets.Where(p => p != right).OrderBy(p => random.Next()).Take(3).Select(p => p.Name).ToList();
            q.Options.Insert(random.Next(4), right.Name);
            return q;
        }

        // pointer: changes the original score variable
        static unsafe void AddPoints(int* total, int points) { *total += points; }

        void Next()
        {
            clock.Stop();
            body.Controls.Clear();
            if (number == 5) { Finish(); return; }
            number++;
            seconds = 15;
            Question q = Make();
            Write("Question " + number + " of 5     Score: " + score, 11, Color.LightSteelBlue);
            timeLabel = Write("Time left: 15 s", 11, Color.Gold);
            Write("Which planet is this?\n" + q.Text, 14, Theme.Text);
            bool answered = false;
            foreach (string option in q.Options)
            {
                Button b = null;
                b = AddButton(option, () =>
                {
                    if (answered) return;
                    answered = true;
                    clock.Stop();
                    bool correct = b.Text == q.Answer;
                    if (correct) unsafe { fixed (int* s = &score) AddPoints(s, 10); }
                    b.BackColor = b.FlatAppearance.MouseOverBackColor = correct ? Color.SeaGreen : Color.Firebrick;
                    Sound.Play(correct ? "good" : "bad");
                    Write(correct ? "Correct! +10" : "The answer is " + q.Answer, 12, Theme.Cyan);
                    AddButton("Next", Next);
                });
            }
            clock.Start();
        }

        void Finish()
        {
            string rank = score >= 40 ? "Space Commander" : score >= 20 ? "Explorer" : "Cadet";
            Write("Well done, " + player, 20, Theme.Cyan);
            Write("Score: " + score + " / 50\nRank: " + rank, 15, Theme.Text);
            try
            {
                File.AppendAllText(scoreFile, player + "|" + score + Environment.NewLine);
                string[] best = File.ReadAllLines(scoreFile).Select(l => l.Split('|'))
                    .Where(p => p.Length == 2 && int.TryParse(p[1], out _))
                    .OrderByDescending(p => int.Parse(p[1])).Take(5).Select(p => p[0] + "   " + p[1]).ToArray();
                Write("Top scores\n" + string.Join("\n", best), 12, Color.Gold);
            }
            catch (IOException ex) { Write("Score not saved: " + ex.Message, 10, Color.Salmon); }
            AddButton("Close", Close);
        }
    }
}
