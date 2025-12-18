using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            SetFontFamilyItems();
        }

        private void SetFontFamilyItems()
        {
            InstalledFontCollection installedFontCollection = new InstalledFontCollection();
            FontFamily[] fontFamilies = installedFontCollection.Families;
            foreach (FontFamily font in fontFamilies)
            {
                ListViewItem item = new ListViewItem();
                item.Text = font.Name;
                item.Font = new Font(font.Name, lvMain.Font.Size, item.Font.Style);

                lvMain.Items.Add(item);
            }
        }
    }
}
