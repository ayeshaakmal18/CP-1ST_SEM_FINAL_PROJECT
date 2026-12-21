using System.Drawing;
using System.Drawing.Drawing2D;

namespace OrbitX
{
    // Draws each planet so it looks like the real one
    public static class PlanetArt
    {
        public static void Draw(Graphics g, Planet p, float x, float y, float r, float sunAngle, float spin)
        {
            bool saturn = p.Name == "Saturn";
            if (saturn) Rings(g, x, y, r, 180);          // ring behind
            Theme.DrawSphere(g, ColorTranslator.FromHtml(p.Color), x, y, r);

            GraphicsState state = g.Save();
            using (GraphicsPath circle = new GraphicsPath())
            {
                circle.AddEllipse(x - r, y - r, r * 2, r * 2);
                g.SetClip(circle, CombineMode.Intersect); // paint only inside planet

                if (p.Name == "Jupiter" || saturn || p.Name == "Venus")
                {
                    Color band = Color.FromArgb(saturn ? 80 : 120, 139, 90, 55);
                    using (Brush b = new SolidBrush(band))
                        for (float t = -0.75f; t < 0.8f; t += 0.38f)
                            g.FillEllipse(b, x - r * 1.2f, y + r * t, r * 2.4f, r * 0.17f);
                    if (p.Name == "Jupiter") Spot(g, Color.FromArgb(230, 185, 70, 45), x, y, r, spin, 0.3f, 0.4f, 0.3f);
                }
                else if (p.Name == "Earth")
                {
                    Color land = Color.FromArgb(230, 52, 160, 90);
                    Spot(g, land, x, y, r, spin, -0.3f, 0.6f, 0f);
                    Spot(g, land, x, y, r, spin, 0.25f, 0.35f, 0.7f);
                    Spot(g, land, x, y, r, spin, -0.05f, 0.45f, 1.5f);
                    Spot(g, Color.FromArgb(150, Color.White), x, y, r, spin, -0.5f, 0.8f, 1f);
                    Spot(g, Color.FromArgb(130, Color.White), x, y, r, spin, 0.55f, 0.7f, 2f);
                }
                else if (p.Name == "Mars" || p.Name == "Mercury")
                {
                    Color dark = Color.FromArgb(110, 70, 40, 30);
                    Spot(g, dark, x, y, r, spin, -0.2f, 0.35f, 0f);
                    Spot(g, dark, x, y, r, spin, 0.4f, 0.25f, 0.8f);
                    Spot(g, dark, x, y, r, spin, 0.05f, 0.18f, 1.6f);
                    if (p.Name == "Mars") g.FillEllipse(Brushes.WhiteSmoke, x - r * 0.35f, y - r * 1.05f, r * 0.7f, r * 0.3f);
                }
                else
                {
                    Spot(g, Color.FromArgb(110, Color.White), x, y, r, spin, -0.2f, 0.7f, 0.5f);
                }

                // night side faces away from the Sun
                RectangleF box = new RectangleF(x - r - 1, y - r - 1, r * 2 + 2, r * 2 + 2);
                using (LinearGradientBrush shade = new LinearGradientBrush(box, Color.Transparent, Color.FromArgb(200, 0, 0, 10), sunAngle))
                    g.FillEllipse(shade, box);
            }
            g.Restore(state);
            if (saturn) Rings(g, x, y, r, 0);            // ring in front
        }

        // A patch that slides across the planet, so it seems to rotate
        static void Spot(Graphics g, Color c, float x, float y, float r, float spin, float top, float size, float start)
        {
            float pos = (spin + start) % 2.8f - 1.4f;
            using (Brush b = new SolidBrush(c))
                g.FillEllipse(b, x + r * (pos - size / 2), y + r * (top - size / 4), r * size, r * size * 0.6f);
        }

        static void Rings(Graphics g, float x, float y, float r, int start)
        {
            using (Pen wide = new Pen(Color.FromArgb(180, 214, 196, 140), r * 0.3f))
            using (Pen thin = new Pen(Color.FromArgb(120, 240, 230, 200), r * 0.1f))
            {
                g.DrawArc(wide, x - r * 1.8f, y - r * 0.55f, r * 3.6f, r * 1.1f, start, 180);
                g.DrawArc(thin, x - r * 2.15f, y - r * 0.7f, r * 4.3f, r * 1.4f, start, 180);
            }
        }
    }
}
