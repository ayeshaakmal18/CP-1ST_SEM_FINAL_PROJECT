using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrbitX
{
    public class MainForm : Form
    {
        SpaceView view = new SpaceView();
        Timer timer = new Timer();
        Timer preTimer = new Timer();
        Label title, facts, result, status;
        Panel preview = new SmoothPanel();
        TextBox age = new TextBox { Text = "18", Width = 120 };
        TextBox mass = new TextBox { Text = "50", Width = 120 };
        Label badge;
        System.Collections.Generic.List<string> visited = new System.Collections.Generic.List<string>();
        float previewSpin;

        public MainForm()
        {
            SuspendLayout();
            Text = "ORBIT X - Solar System Explorer";
            Size = new Size(1280, 760);
            WindowState = FormWindowState.Maximized;
            BackColor = Theme.Space;

            FlowLayoutPanel nav = Side(DockStyle.Left, 200);
            FlowLayoutPanel info = Side(DockStyle.Right, 280);
            FlowLayoutPanel bar = Side(DockStyle.Bottom, 68);
            bar.FlowDirection = FlowDirection.LeftToRight;
            status = new Label { Dock = DockStyle.Top, Height = 46, ForeColor = Theme.Cyan, BackColor = Theme.Card,
                Font = new Font("Segoe UI Semibold", 11), TextAlign = ContentAlignment.MiddleCenter,
                Text = "Welcome to ORBIT X. Click a planet, drag to move, scroll to zoom." };

            view.Dock = DockStyle.Fill;
            Controls.AddRange(new Control[] { view, status, bar, info, nav });

            try { view.Planets = FileManager.LoadPlanets(); }
            catch (Exception ex) { MessageBox.Show("Could not load planets: " + ex.Message); }
            view.Status = text => status.Text = text;
            view.PlanetClicked = Choose;

            nav.Controls.Add(Theme.Label("ORBIT X", 22, Theme.Cyan));
            foreach (Planet p in view.Planets)
            {
                Planet current = p;
                Add(nav, p.Name, 170, () => Choose(current));
            }
            Add(nav, "Play quiz", 170, () => { using (QuizForm q = new QuizForm(view.Planets)) q.ShowDialog(this); }).BackColor = Theme.Blue;
            Add(nav, "History", 170, () => { using (Popup h = Popup.History()) h.ShowDialog(this); });
            Add(nav, "Sound on / off", 170, Sound.Toggle);
            badge = Theme.Label("Explored 0 of 8\nRank: Cadet", 10, Color.Gold);
            nav.Controls.Add(badge);
            Sound.Start();

            title = Theme.Label("Select a planet", 18, Theme.Cyan);
            preview.Size = new Size(240, 170);
            preview.Paint += DrawPreview;
            facts = Theme.Label("", 10, Theme.Text);
            result = Theme.Label("", 10, Color.LightGreen);
            info.Controls.AddRange(new Control[] { title, preview, facts,
                Theme.Label("Your age (years)", 10, Theme.Text), age,
                Theme.Label("Your weight (kg)", 10, Theme.Text), mass, result, Pad() });
            age.TextChanged += (s, e) => Calculate();
            mass.TextChanged += (s, e) => Calculate();

            Button pause = null;
            pause = Add(bar, "Pause", 100, () =>
            {
                timer.Enabled = !timer.Enabled;
                pause.Text = timer.Enabled ? "Pause" : "Resume";
            });
            Add(bar, "Reverse", 100, () =>
            {
                view.Direction = -view.Direction;
                status.Text = view.Direction == 1 ? "Planets moving forward" : "Time reversed: planets moving backward";
            });
            Add(bar, "Zoom in", 100, () => view.ChangeZoom(0.15f));
            Add(bar, "Zoom out", 100, () => view.ChangeZoom(-0.15f));
            Add(bar, "Follow planet", 130, () =>
            {
                view.Follow = view.Selected != null && !view.Follow;
                status.Text = view.Follow ? "Camera is following " + view.Selected.Name : "Select a planet, then press Follow";
            });
            TrackBar speed = new TrackBar { Minimum = 1, Maximum = 20, Value = 1, Width = 180 };
            speed.ValueChanged += (s, e) =>
            {
                view.DaysPerTick = speed.Value;
                status.Text = "Speed: " + speed.Value + " Earth day(s) per frame";
            };
            bar.Controls.Add(Theme.Label("Speed", 10, Theme.Text));
            bar.Controls.Add(speed);

            timer.Interval = 30;
            timer.Tick += (s, e) => view.Step();
            timer.Start();
            preTimer.Interval = 60;
            preTimer.Tick += (s, e) => { previewSpin += 0.025f; preview.Invalidate(); };
            preTimer.Start();

            AutoScaleDimensions = new SizeF(96, 96);   // fits 150% screen scaling
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
        }

        FlowLayoutPanel Side(DockStyle dock, int size)
        {
            FlowLayoutPanel p = new FlowLayoutPanel { Dock = dock, AutoScroll = true,
                Padding = new Padding(12), BackColor = Theme.Panel };
            if (dock == DockStyle.Bottom) p.Height = size;
            else { p.Width = size; p.FlowDirection = FlowDirection.TopDown; p.WrapContents = false; }
            return p;
        }

        Button Add(Control parent, string text, int width, Action click)
        {
            Button b = Theme.Button(text);
            b.Size = new Size(width, 38);
            b.Click += (s, e) => { Sound.Play("click"); click(); };
            parent.Controls.Add(b);
            return b;
        }

        // Direction buttons
        Panel Pad()
        {
            Panel pad = new Panel { Size = new Size(240, 130) };
            Add(pad, "▲", 70, () => view.Pan(0, 40)).Location = new Point(80, 0);
            Add(pad, "◀", 70, () => view.Pan(40, 0)).Location = new Point(5, 44);
            Add(pad, "Reset", 70, Reset).Location = new Point(80, 44);
            Add(pad, "▶", 70, () => view.Pan(-40, 0)).Location = new Point(155, 44);
            Add(pad, "▼", 70, () => view.Pan(0, -40)).Location = new Point(80, 88);
            return pad;
        }

        void Reset()
        {
            view.Follow = false;
            view.PanX = view.PanY = 0;
            view.Zoom = 1;
            view.Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys key)
        {
            if (!(ActiveControl is TextBox))
            {
                if (key == Keys.Up) { view.Pan(0, 40); return true; }
                if (key == Keys.Down) { view.Pan(0, -40); return true; }
                if (key == Keys.Left) { view.Pan(40, 0); return true; }
                if (key == Keys.Right) { view.Pan(-40, 0); return true; }
            }
            return base.ProcessCmdKey(ref msg, key);
        }

        void Choose(Planet p)
        {
            view.Selected = p;
            title.Text = p.Name;
            facts.Text = "Diameter: " + p.Diameter.ToString("N0") + " km\nFrom Sun: " + p.Distance +
                         " million km\nOne year: " + p.Period + " days\n\n" + p.Fact;
            status.Text = "You are exploring " + p.Name;
            FileManager.SaveHistory(p.Name);
            if (!visited.Contains(p.Name)) visited.Add(p.Name);
            string rank = visited.Count == 8 ? "Space Commander" : visited.Count >= 4 ? "Explorer" : "Cadet";
            badge.Text = "Explored " + visited.Count + " of 8\nRank: " + rank;
            Calculate();
        }

        void Calculate()
        {
            if (view.Selected == null) return;
            // surface gravity compared with Earth, in planet order
            double[] gravity = { 0.38, 0.90, 1.00, 0.38, 2.53, 1.06, 0.89, 1.14 };
            int i = view.Planets.IndexOf(view.Selected);
            int years;
            double kg;
            if (!int.TryParse(age.Text, out years) || years < 1 || years > 100)
                ShowResult("Age must be a number from 1 to 100.", Color.Salmon);
            else if (!double.TryParse(mass.Text, out kg) || kg < 10 || kg > 200)
                ShowResult("Weight must be from 10 to 200 kg.", Color.Salmon);
            else
                ShowResult("Your age there: " + (years * 365.2 / view.Selected.Period).ToString("0.0") +
                     " years\nYour weight feels like: " + (kg * gravity[i]).ToString("0") + " kg", Color.LightGreen);
        }

        void ShowResult(string text, Color color)
        {
            result.Text = text;
            result.ForeColor = color;
        }

        void DrawPreview(object sender, PaintEventArgs e)
        {
            if (view.Selected == null) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float r = view.Selected.Name == "Saturn" ? 48 : 72;
            float scale = preview.Width / 240f;
            e.Graphics.ScaleTransform(scale, scale);
            PlanetArt.Draw(e.Graphics, view.Selected, 120, 85, r, 20, previewSpin);
        }
    }
}
