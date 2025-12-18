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

namespace Bai8
{
    public partial class Form1 : Form
    {
        private int centerX, centerY;
        private int radius = 180;

        public Form1()
        {
            InitializeComponent();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            Invalidate();

            centerX = ClientSize.Width / 2;
            centerY = ClientSize.Height / 2;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Font numFont = new Font("Times New Roman", 14, FontStyle.Bold); 
            Brush whiteBrush = Brushes.White;

            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;     
            format.LineAlignment = StringAlignment.Center; 

            for (int i = 1; i <= 60; i++)
            {
                double angle = (i * 6 - 90) * (Math.PI / 180);

                float x = (float)(centerX + radius * Math.Cos(angle));
                float y = (float)(centerY + radius * Math.Sin(angle));

                if (i % 5 == 0)
                {
                    int hourNum = i / 5;

                    g.DrawString(hourNum.ToString(), numFont, whiteBrush, x, y, format);
                }
                else
                {
                    int dotSize = 4;
                    g.FillEllipse(whiteBrush, x - dotSize / 2, y - dotSize / 2, dotSize, dotSize);
                }
            }

            DateTime now = DateTime.Now;
            float secAngle = now.Second * 6;
            float minAngle = (now.Minute * 6) + (now.Second * 0.1f);
            float hourAngle = (now.Hour * 30) + (now.Minute * 0.5f);

            Pen thickPen = new Pen(Color.White, 2);
            Pen thinPen = new Pen(Color.White, 1);

            Point[] hourPoints = { new Point(0, -60), new Point(10, 0), new Point(0, 15), new Point(-10, 0) };
            Point[] minPoints = { new Point(0, -120), new Point(8, 0), new Point(0, 15), new Point(-8, 0) };
            Point[] secPoints = { new Point(0, -140), new Point(5, 0), new Point(0, 20), new Point(-5, 0) };

            DrawRotatedPolygon(g, thickPen, hourPoints, hourAngle);
            DrawRotatedPolygon(g, thickPen, minPoints, minAngle);
            DrawRotatedPolygon(g, thinPen, secPoints, secAngle);

            g.FillEllipse(whiteBrush, centerX - 5, centerY - 5, 10, 10);
        }

        private void DrawRotatedPolygon(Graphics g, Pen pen, Point[] points, float angle)
        {
            GraphicsState state = g.Save();

            g.TranslateTransform(centerX, centerY);
            g.RotateTransform(angle);
            g.DrawPolygon(pen, points);

            g.Restore(state);
        }
    }
}
