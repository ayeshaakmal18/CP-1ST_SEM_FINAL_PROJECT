using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OrbitX
{
    public class SpaceView : Panel
    {
        public List<Planet> Planets = new List<Planet>();
        public Planet Selected;
        public float Zoom = 1f, PanX, PanY;
        public double DaysPerTick = 1;
        public int Direction = 1;                 // 1 forward, -1 reverse
        public bool Follow;
        public Action<string> Status = s => { };  // live narration
        public Action<Planet> PlanetClicked = p => { };

        float spin;
        Point last, down;

        public SpaceView()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            ResizeRedraw = true;
            BackColor = Theme.Space;
        }

        public void Pan(float dx, float dy)
        {
            Follow = false;
            PanX += dx;
            PanY += dy;
            Invalidate();
        }

        public void ChangeZoom(float amount)
        {
            Zoom = Math.Max(0.5f, Math.Min(2.5f, Zoom + amount));
            Invalidate();
        }

        public void Step()
        {
            foreach (Planet p in Planets)
                p.Angle = (p.Angle + 360.0 / p.Period * DaysPerTick * Direction) % 360;
            spin += 0.012f;

            Invalidate();
        }

        float Orbit(int i)
        {
            float room = Math.Max(200, Math.Min(Width / 2f, Height / 1.3f) - 30);
            return (i + 1.5f) * room / 9.5f * Zoom;
        }

        PointF Offset(int i)
        {
            double a = Planets[i].Angle * Math.PI / 180;
            return new PointF(Orbit(i) * (float)Math.Cos(a), Orbit(i) * 0.65f * (float)Math.Sin(a));
        }

        PointF Sun()
        {
            if (Follow && Selected != null)
            {
                PointF o = Offset(Planets.IndexOf(Selected));
                return new PointF(Width / 2f - o.X, Height / 2f - o.Y);
            }
            return new PointF(Width / 2f + PanX, Height / 2f + PanY);
        }

        PointF Position(int i)
        {
            PointF s = Sun(), o = Offset(i);
            return new PointF(s.X + o.X, s.Y + o.Y);
        }

        float Radius(Planet p)
        {
            return (5 + (float)Math.Sqrt(p.Diameter) / 22) * Zoom;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Random rnd = new Random(7);
            for (int i = 0; i < 300; i++)
            {
                int size = rnd.Next(1, 4);
                using (Brush star = new SolidBrush(Color.FromArgb(rnd.Next(60, 220), 200, 220, 255)))
                    g.FillEllipse(star, rnd.Next(Math.Max(1, Width)), rnd.Next(Math.Max(1, Height)), size, size);
            }

            PointF sun = Sun();
            for (int k = 4; k >= 1; k--)           // sun glow
                using (Brush glow = new SolidBrush(Color.FromArgb(28, 255, 170, 40)))
                {
                    float r = (20 + k * 9) * Zoom;
                    g.FillEllipse(glow, sun.X - r, sun.Y - r, r * 2, r * 2);
                }
            Theme.DrawSphere(g, Color.Orange, sun.X, sun.Y, 24 * Zoom);

            for (int i = 0; i < Planets.Count; i++)
            {
                Planet p = Planets[i];
                float r = Orbit(i), size = Radius(p);
                using (Pen ring = new Pen(Color.FromArgb(p == Selected ? 210 : 50, Theme.Cyan)))
                    g.DrawEllipse(ring, sun.X - r, sun.Y - r * 0.65f, r * 2, r * 1.3f);

                PointF at = Position(i);
                float angle = (float)(Math.Atan2(at.Y - sun.Y, at.X - sun.X) * 180 / Math.PI);
                PlanetArt.Draw(g, p, at.X, at.Y, size, angle, spin);
                g.DrawString(p.Name, Font, p == Selected ? Brushes.Cyan : Brushes.Gainsboro, at.X - 22, at.Y + size + 3);
            }

        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            down = last = e.Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Pan(e.X - last.X, e.Y - last.Y);
            last = e.Location;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Math.Abs(e.X - down.X) + Math.Abs(e.Y - down.Y) > 6) return;  // it was a drag
            for (int i = 0; i < Planets.Count; i++)
            {
                PointF at = Position(i);
                double dx = e.X - at.X, dy = e.Y - at.Y;
                if (Math.Sqrt(dx * dx + dy * dy) <= Radius(Planets[i]) + 8) { PlanetClicked(Planets[i]); return; }
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            ChangeZoom(e.Delta > 0 ? 0.1f : -0.1f);
        }
    }
}
