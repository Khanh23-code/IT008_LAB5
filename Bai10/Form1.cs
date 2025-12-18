using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1 : Form
    {
        Point startPoint, endPoint;
        List<Point> points = new List<Point>();

        bool isDrawing = false;
        Color defaultColor = Color.Red;

        Bitmap bitmapSource;

        public Form1()
        {
            InitializeComponent();
            SetDefaultPen();

            bitmapSource = new Bitmap(picMain.Width, picMain.Height);

            using (Graphics g = Graphics.FromImage(bitmapSource))
            {
                g.Clear(Color.White);
            }
            picMain.Image = bitmapSource;
        }

        void SetDefaultPen()
        {
            for (int i = 1; i <= 20; i++)
            {
                cboWidth.Items.Add(i.ToString());
            }

            cboDashStyle.SelectedIndex = 0;
            cboWidth.SelectedIndex = 0;
            cboLineJoin.SelectedIndex = 0;
            cboDashCap.SelectedIndex = 0;
            cboStartCap.SelectedIndex = 0;
            cboEndCap.SelectedIndex = 0;
        }

        void GetDashStyle(ref Pen pen)
        {
            //Solid
            //Dash
            //Dot
            //DashDot
            //DashDotDot
            //Custom

            switch (cboDashStyle.SelectedItem)
            {
                case "Solid": pen.DashStyle = DashStyle.Solid; break;
                case "Dash": pen.DashStyle = DashStyle.Dash; break;
                case "Dot": pen.DashStyle = DashStyle.Dot; break;
                case "DashDot": pen.DashStyle = DashStyle.DashDot; break;
                case "DashDotDot": pen.DashStyle = DashStyle.DashDotDot; break;
                case "Custom": pen.DashStyle = DashStyle.Custom; break;
            }
        }

        void GetWidth(ref Pen pen)
        {
            pen.Width = float.Parse(cboWidth.Text);
        }

        void GetLineJoin(ref Pen pen)
        {
            //Miter
            //Bevel
            //Round
            //MiterClipped

            switch (cboLineJoin.SelectedItem)
            {
                case "Miter": pen.LineJoin = LineJoin.Miter; break;
                case "Bevel": pen.LineJoin = LineJoin.Bevel; break;
                case "Round": pen.LineJoin = LineJoin.Round; break;
                case "MiterClipped": pen.LineJoin = LineJoin.MiterClipped; break;
            }
        }

        void GetDashCap(ref Pen pen)
        {
            //Flat
            //Round
            //Triangle

            switch (cboDashCap.SelectedItem)
            {
                case "Flat": pen.DashCap = DashCap.Flat; break;
                case "Round": pen.DashCap = DashCap.Round; break;
                case "Triangle": pen.DashCap = DashCap.Triangle; break;
            }
        }

        LineCap GetLineCap(ComboBox cbo)
        {
            //Flat
            //Square
            //Round
            //Triangle
            //NoAnchor
            //SquareAnchor
            //RoundAnchor
            //DiamondAnchor
            //ArrowAnchor
            //AnchorMask
            //Custom

            switch (cbo.SelectedItem)
            {
                case "Flat": return LineCap.Flat;
                case "Square": return LineCap.Square;
                case "Round": return LineCap.Round;
                case "Triangle": return LineCap.Triangle;
                case "NoAnchor": return LineCap.NoAnchor;
                case "SquareAnchor": return LineCap.SquareAnchor;
                case "RoundAnchor": return LineCap.RoundAnchor;
                case "DiamondAnchor": return LineCap.DiamondAnchor;
                case "ArrowAnchor": return LineCap.ArrowAnchor;
                case "AnchorMask": return LineCap.AnchorMask;
                case "Custom": return LineCap.Custom;
            }

            return LineCap.Flat;
        }

        void GetStartCap(ref Pen pen)
        {
            pen.StartCap = GetLineCap(cboStartCap);
        }

        void GetEndCap(ref Pen pen)
        {
            pen.EndCap = GetLineCap(cboEndCap);
        }

        Pen CreatePen()
        {
            Pen pen = new Pen(defaultColor);
            GetDashStyle(ref pen);
            GetWidth(ref pen);
            GetLineJoin(ref pen);
            GetDashCap(ref pen);
            GetStartCap(ref pen);
            GetEndCap(ref pen);

            return pen;
        }

        private void picMain_MouseDown(object sender, MouseEventArgs e)
        {
            if (chkMultiMode.Checked)
            {
                points.Add(e.Location);

                using (Graphics g = Graphics.FromImage(bitmapSource))
                {
                    DrawDot(g, e.Location);
                }
                picMain.Invalidate();

                return;
            }
            else
            {
                isDrawing = true;
                startPoint = e.Location;
            }
        }

        private void picMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                endPoint = e.Location;
                picMain.Invalidate();
            }
        }

        private void picMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                using (Graphics g = Graphics.FromImage(bitmapSource))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Draw(g);
                }

                isDrawing = false;
                picMain.Invalidate();
            }
        }

        private void picMain_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing)
            {
                Draw(e.Graphics);
                picMain.Invalidate();
            }
        }

        void Draw(Graphics g)
        {
            Pen pen = CreatePen();

            g.DrawLine(pen, startPoint, endPoint);
        }

        void DrawDot(Graphics g, Point point)
        {
            float r = float.Parse(cboWidth.Text);
            g.FillEllipse(new SolidBrush(Color.Red), point.X, point.Y, r, r);
        }

        private void chkMultiMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMultiMode.Checked) btnDraw.Enabled = true;
            else btnDraw.Enabled = false;

            btnClear_Click(sender, e);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(bitmapSource))
            {
                g.Clear(Color.White);
            }
            picMain.Invalidate();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (points.Count <= 0) return;

            Pen pen = CreatePen();

            using (Graphics g = Graphics.FromImage(bitmapSource))
            {
                g.DrawLines(pen, points.ToArray());
                points.Clear();

                picMain.Invalidate();
            }
        }
    }
}
