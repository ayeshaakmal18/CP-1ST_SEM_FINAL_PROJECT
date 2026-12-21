using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OrbitX
{
    public static class Theme
    {
        public static Color Space = Color.FromArgb(5, 9, 22);
        public static Color Panel = Color.FromArgb(11, 19, 43);
        public static Color Card = Color.FromArgb(20, 32, 66);
        public static Color Blue = Color.FromArgb(37, 99, 235);
        public static Color Cyan = Color.FromArgb(34, 211, 238);
        public static Color Text = Color.FromArgb(226, 232, 240);

        public static Button Button(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(170, 42);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Blue;
            b.BackColor = Card;
            b.ForeColor = Text;
            b.Font = new Font("Segoe UI Semibold", 10);
            b.Cursor = Cursors.Hand;
            b.Resize += (s, e) => Round(b);
            Round(b);
            return b;
        }

        static void Round(Control c)
        {
            int d = 18;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(0, 0, d, d, 180, 90);
            p.AddArc(c.Width - d, 0, d, d, 270, 90);
            p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            p.AddArc(0, c.Height - d, d, d, 90, 90);
            p.CloseFigure();
            c.Region = new Region(p);
        }

        public static Label Label(string text, float size, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.MaximumSize = new Size(240, 0);   // wrap long text
            l.ForeColor = color;
            l.Font = new Font("Segoe UI", size);
            l.Margin = new Padding(3, 4, 3, 8);
            return l;
        }

        // Draws a shaded ball so planets look 3D
        public static void DrawSphere(Graphics g, Color color, float x, float y, float r)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(x - r, y - r, r * 2, r * 2);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(x - r * 0.35f, y - r * 0.35f);
                    brush.CenterColor = ControlPaint.LightLight(color);
                    brush.SurroundColors = new Color[] { ControlPaint.Dark(color, 0.2f) };
                    g.FillPath(brush, path);
                }
            }
        }
    }
}