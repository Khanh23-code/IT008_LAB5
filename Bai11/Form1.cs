using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {
        Point startPoint;
        Point endPoint;

        bool isDrawing = false;
        Color color = Color.Black;

        Bitmap bitmapSource;

        public Form1()
        {
            InitializeComponent();

            bitmapSource = new Bitmap(picMain.Width, picMain.Height);

            using (Graphics g = Graphics.FromImage(bitmapSource))
            {
                g.Clear(Color.White);
            }
            picMain.Image = bitmapSource;
        }

        Pen GetPen()
        {
            float width = float.Parse(txtWidth.Text);
            return new Pen(color, width);
        }

        Brush GetBrush(Rectangle rec)
        {
            if (rdoBrushSolid.Checked)
            {
                return new SolidBrush(Color.Green);
            }
            
            if (rdoBrushHatch.Checked)
            {
                return new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green);
            }

            if (rdoBrushTexture.Checked)
            {
                //Image img = Image.FromFile("texture.png");
                Image img = Properties.Resources.texture;
                return new TextureBrush(img);
            }

            if (rdoBrushGradient.Checked)
            {
                try
                {
                    return new LinearGradientBrush(rec, Color.Red, Color.Green, LinearGradientMode.Vertical);
                }
                catch
                {
                    return new SolidBrush(Color.Green);
                }
            }

            return new SolidBrush(Color.Green);
        }

        void DrawShape(Graphics g)
        {
            Pen p = GetPen();

            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            int w = Math.Abs(startPoint.X - endPoint.X);
            int h = Math.Abs(startPoint.Y - endPoint.Y);
            Rectangle rect = new Rectangle(x, y, w, h);

            if (rdoLine.Checked)
            {
                g.DrawLine(p, startPoint, endPoint);
            }
            else if (rdoRec.Checked)
            {
                Brush b = GetBrush(rect);
                g.FillRectangle(b, rect);
            }
            else if (rdoEllipse.Checked)
            {
                Brush b = GetBrush(rect);
                g.FillEllipse(b, rect);
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            startPoint = e.Location;
            isDrawing = true;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                endPoint = e.Location;
                picMain.Invalidate();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            using (Graphics g = Graphics.FromImage(bitmapSource))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(g);
            }

            isDrawing = false;
            picMain.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing)
            {
                DrawShape(e.Graphics);
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog dialog = new ColorDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                color = dialog.Color;
                lblLineColor.BackColor = color;
            }
        }

        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
