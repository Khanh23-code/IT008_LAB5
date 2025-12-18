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

namespace Bai9
{
    public partial class Form1 : Form
    {
        Random r = new Random();

        public Form1()
        {
            InitializeComponent();

            // Chọn mặc định giá trị đầu tiên để tránh lỗi null
            cbbShapes.SelectedIndex = 0;

            // Gán sự kiện (hoặc bạn có thể gán trong bảng Properties)
            cbbShapes.SelectedIndexChanged += CboShapes_SelectedIndexChanged;
            this.Paint += Form1_Paint;

            // Bật DoubleBuffered để vẽ không bị nháy hình
            this.DoubleBuffered = true;
        }

        // Sự kiện khi người dùng đổi lựa chọn trong ComboBox
        private void CboShapes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lệnh này cực kỳ quan trọng: Nó yêu cầu Form "vẽ lại" (kích hoạt sự kiện Paint)
            this.Invalidate();
        }

        // Sự kiện vẽ lên Form
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Pen pen = new Pen(Color.FromArgb(r.Next(0, 255), r.Next(0, 255), r.Next(0, 255)), 3); 
            Brush brush = new SolidBrush(Color.FromArgb(r.Next(0, 255), r.Next(0, 255), r.Next(0, 255)));

            int width = ClientSize.Width;
            int height = ClientSize.Height;
            int shapeWidth = 200;
            int shapeHeight = 150;

            // Định nghĩa tọa độ và kích thước khung hình chữ nhật để vẽ hình vào đó
            // Tọa độ (x=50, y=60), Rộng=200, Cao=150 (cho Ellipse/Pie)
            Rectangle rectEllipse = new Rectangle(r.Next(0, width - shapeWidth), r.Next(0, height - shapeHeight), shapeWidth, shapeHeight);

            // Với hình Vuông/Tròn thì chiều rộng và cao phải bằng nhau
            Rectangle rectSquare = new Rectangle(r.Next(0, width - shapeWidth), r.Next(0, height - shapeHeight), shapeWidth, shapeWidth);

            switch (cbbShapes.SelectedItem.ToString())
            {
                case "Circle":
                    g.DrawEllipse(pen, rectSquare);
                    break;

                case "Square": 
                    g.DrawRectangle(pen, rectSquare);
                    break;

                case "Ellipse": 
                    g.DrawEllipse(pen, rectEllipse);
                    break;

                case "Pie": 
                    g.DrawPie(pen, rectEllipse, -90, r.Next(30,360));
                    break;

                case "Filled Circle":
                    g.FillEllipse(brush, rectSquare);
                    break;

                case "Filled Square": 
                    g.FillRectangle(brush, rectSquare);
                    break;

                case "Filled Ellipse": 
                    g.FillEllipse(brush, rectEllipse);
                    break;

                case "Filled Pie": 
                    g.FillPie(brush, rectEllipse, -90, r.Next(30, 360));
                    break;
            }
        }
    }
}
