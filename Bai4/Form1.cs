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

namespace Bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            SetFontFamilyItems();
            SetFontSizeItems();
        }

        #region Font / FontSize
        private void cbbSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void SetFontFamilyItems()
        {
            int index = -1;

            InstalledFontCollection installedFontCollection = new InstalledFontCollection();
            FontFamily[] fontFamilies = installedFontCollection.Families;
            foreach (FontFamily font in fontFamilies)
            {
                cbbFont.Items.Add(font.Name);
                index++;
                if (font.Name == "Microsoft Sans Serif")
                {
                    cbbFont.SelectedIndex = index;
                }
            }
        }

        private void SetFontSizeItems()
        {
            for (int i = 8; i <= 11; i += 1)
            {
                cbbSize.Items.Add(i.ToString());
            }
            for (int i = 12; i <= 28; i += 2)
            {
                cbbSize.Items.Add(i.ToString());
            }
            cbbSize.Items.Add("36");
            cbbSize.Items.Add("48");
            cbbSize.Items.Add("72");

            cbbSize.SelectedIndex = 2;
        }

        private void cbbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtMain.Font != null)
                txtMain.Font = new Font(txtMain.Font.FontFamily, float.Parse(cbbSize.SelectedItem.ToString()), txtMain.Font.Style);
        }

        private void cbbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtMain.Font != null)
                txtMain.Font = new Font(cbbFont.SelectedItem.ToString(), txtMain.Font.Size, txtMain.Font.Style);
        }
        #endregion

        #region Button: Bold, Italic, Underline
        private void ckbBold_CheckedChanged(object sender, EventArgs e)
        {
            if (txtMain.Font != null)
                txtMain.Font = new Font(txtMain.Font, txtMain.Font.Style ^ FontStyle.Bold);
        }

        private void ckbItalic_CheckedChanged(object sender, EventArgs e)
        {
            if (txtMain.Font != null)
                txtMain.Font = new Font(txtMain.Font, txtMain.Font.Style ^ FontStyle.Italic);
        }

        private void ckbUnderline_CheckedChanged(object sender, EventArgs e)
        {
            if (txtMain.Font != null)
                txtMain.Font = new Font(txtMain.Font, txtMain.Font.Style ^ FontStyle.Underline);
        }
        #endregion

        #region Button: Color
        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = colorDialog.Color;
                txtMain.ForeColor = colorDialog.Color;
            }
        }
        #endregion

        #region GroupBox - RadioButton: Left, Center, Right
        private void rdoLeft_CheckedChanged(object sender, EventArgs e)
        {
            txtMain.TextAlign = HorizontalAlignment.Left;
        }

        private void rdoCenter_CheckedChanged(object sender, EventArgs e)
        {
            txtMain.TextAlign = HorizontalAlignment.Center;
        }

        private void rdoRight_CheckedChanged(object sender, EventArgs e)
        {
            txtMain.TextAlign = HorizontalAlignment.Right;
        }
        #endregion
    }
}
