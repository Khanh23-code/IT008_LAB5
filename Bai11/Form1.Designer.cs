namespace Bai11
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.picMain = new System.Windows.Forms.PictureBox();
            this.grbEllipse = new System.Windows.Forms.GroupBox();
            this.lblLineColor = new System.Windows.Forms.Label();
            this.rdoEllipse = new System.Windows.Forms.RadioButton();
            this.rdoRec = new System.Windows.Forms.RadioButton();
            this.rdoLine = new System.Windows.Forms.RadioButton();
            this.grbPen = new System.Windows.Forms.GroupBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.grbBrushes = new System.Windows.Forms.GroupBox();
            this.rdoBrushGradient = new System.Windows.Forms.RadioButton();
            this.rdoBrushTexture = new System.Windows.Forms.RadioButton();
            this.rdoBrushHatch = new System.Windows.Forms.RadioButton();
            this.rdoBrushSolid = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            this.grbEllipse.SuspendLayout();
            this.grbPen.SuspendLayout();
            this.grbBrushes.SuspendLayout();
            this.SuspendLayout();
            // 
            // picMain
            // 
            this.picMain.BackColor = System.Drawing.Color.White;
            this.picMain.Dock = System.Windows.Forms.DockStyle.Right;
            this.picMain.Location = new System.Drawing.Point(227, 0);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(426, 422);
            this.picMain.TabIndex = 0;
            this.picMain.TabStop = false;
            this.picMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.picMain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.picMain.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.picMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // grbEllipse
            // 
            this.grbEllipse.Controls.Add(this.lblLineColor);
            this.grbEllipse.Controls.Add(this.rdoEllipse);
            this.grbEllipse.Controls.Add(this.rdoRec);
            this.grbEllipse.Controls.Add(this.rdoLine);
            this.grbEllipse.Location = new System.Drawing.Point(13, 13);
            this.grbEllipse.Name = "grbEllipse";
            this.grbEllipse.Size = new System.Drawing.Size(200, 101);
            this.grbEllipse.TabIndex = 1;
            this.grbEllipse.TabStop = false;
            this.grbEllipse.Text = "Shapes";
            // 
            // lblLineColor
            // 
            this.lblLineColor.BackColor = System.Drawing.Color.Black;
            this.lblLineColor.Location = new System.Drawing.Point(54, 23);
            this.lblLineColor.Name = "lblLineColor";
            this.lblLineColor.Size = new System.Drawing.Size(25, 13);
            this.lblLineColor.TabIndex = 1;
            // 
            // rdoEllipse
            // 
            this.rdoEllipse.AutoSize = true;
            this.rdoEllipse.Location = new System.Drawing.Point(6, 66);
            this.rdoEllipse.Name = "rdoEllipse";
            this.rdoEllipse.Size = new System.Drawing.Size(55, 17);
            this.rdoEllipse.TabIndex = 0;
            this.rdoEllipse.Text = "Ellipse";
            this.rdoEllipse.UseVisualStyleBackColor = true;
            // 
            // rdoRec
            // 
            this.rdoRec.AutoSize = true;
            this.rdoRec.Location = new System.Drawing.Point(6, 43);
            this.rdoRec.Name = "rdoRec";
            this.rdoRec.Size = new System.Drawing.Size(74, 17);
            this.rdoRec.TabIndex = 0;
            this.rdoRec.Text = "Rectangle";
            this.rdoRec.UseVisualStyleBackColor = true;
            // 
            // rdoLine
            // 
            this.rdoLine.AutoSize = true;
            this.rdoLine.Checked = true;
            this.rdoLine.Location = new System.Drawing.Point(7, 20);
            this.rdoLine.Name = "rdoLine";
            this.rdoLine.Size = new System.Drawing.Size(45, 17);
            this.rdoLine.TabIndex = 0;
            this.rdoLine.TabStop = true;
            this.rdoLine.Text = "Line";
            this.rdoLine.UseVisualStyleBackColor = true;
            // 
            // grbPen
            // 
            this.grbPen.Controls.Add(this.btnColor);
            this.grbPen.Controls.Add(this.lblWidth);
            this.grbPen.Controls.Add(this.txtWidth);
            this.grbPen.Location = new System.Drawing.Point(13, 136);
            this.grbPen.Name = "grbPen";
            this.grbPen.Size = new System.Drawing.Size(200, 80);
            this.grbPen.TabIndex = 2;
            this.grbPen.TabStop = false;
            this.grbPen.Text = "Pen";
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(63, 51);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(75, 23);
            this.btnColor.TabIndex = 2;
            this.btnColor.Text = "Color";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(6, 16);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(38, 13);
            this.lblWidth.TabIndex = 1;
            this.lblWidth.Text = "Width:";
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(50, 13);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(48, 20);
            this.txtWidth.TabIndex = 0;
            this.txtWidth.Text = "1";
            this.txtWidth.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWidth_KeyPress);
            // 
            // grbBrushes
            // 
            this.grbBrushes.Controls.Add(this.rdoBrushGradient);
            this.grbBrushes.Controls.Add(this.rdoBrushTexture);
            this.grbBrushes.Controls.Add(this.rdoBrushHatch);
            this.grbBrushes.Controls.Add(this.rdoBrushSolid);
            this.grbBrushes.Location = new System.Drawing.Point(13, 242);
            this.grbBrushes.Name = "grbBrushes";
            this.grbBrushes.Size = new System.Drawing.Size(200, 149);
            this.grbBrushes.TabIndex = 3;
            this.grbBrushes.TabStop = false;
            this.grbBrushes.Text = "Brushes";
            // 
            // rdoBrushGradient
            // 
            this.rdoBrushGradient.AutoSize = true;
            this.rdoBrushGradient.Location = new System.Drawing.Point(7, 88);
            this.rdoBrushGradient.Name = "rdoBrushGradient";
            this.rdoBrushGradient.Size = new System.Drawing.Size(127, 17);
            this.rdoBrushGradient.TabIndex = 0;
            this.rdoBrushGradient.Text = "Linear Gradient Brush";
            this.rdoBrushGradient.UseVisualStyleBackColor = true;
            // 
            // rdoBrushTexture
            // 
            this.rdoBrushTexture.AutoSize = true;
            this.rdoBrushTexture.Location = new System.Drawing.Point(7, 65);
            this.rdoBrushTexture.Name = "rdoBrushTexture";
            this.rdoBrushTexture.Size = new System.Drawing.Size(91, 17);
            this.rdoBrushTexture.TabIndex = 0;
            this.rdoBrushTexture.Text = "Texture Brush";
            this.rdoBrushTexture.UseVisualStyleBackColor = true;
            // 
            // rdoBrushHatch
            // 
            this.rdoBrushHatch.AutoSize = true;
            this.rdoBrushHatch.Location = new System.Drawing.Point(7, 42);
            this.rdoBrushHatch.Name = "rdoBrushHatch";
            this.rdoBrushHatch.Size = new System.Drawing.Size(84, 17);
            this.rdoBrushHatch.TabIndex = 0;
            this.rdoBrushHatch.Text = "Hatch Brush";
            this.rdoBrushHatch.UseVisualStyleBackColor = true;
            // 
            // rdoBrushSolid
            // 
            this.rdoBrushSolid.AutoSize = true;
            this.rdoBrushSolid.Checked = true;
            this.rdoBrushSolid.Location = new System.Drawing.Point(6, 19);
            this.rdoBrushSolid.Name = "rdoBrushSolid";
            this.rdoBrushSolid.Size = new System.Drawing.Size(78, 17);
            this.rdoBrushSolid.TabIndex = 0;
            this.rdoBrushSolid.TabStop = true;
            this.rdoBrushSolid.Text = "Solid Brush";
            this.rdoBrushSolid.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(653, 422);
            this.Controls.Add(this.grbBrushes);
            this.Controls.Add(this.grbPen);
            this.Controls.Add(this.grbEllipse);
            this.Controls.Add(this.picMain);
            this.Name = "Form1";
            this.Text = "Bai Thi";
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            this.grbEllipse.ResumeLayout(false);
            this.grbEllipse.PerformLayout();
            this.grbPen.ResumeLayout(false);
            this.grbPen.PerformLayout();
            this.grbBrushes.ResumeLayout(false);
            this.grbBrushes.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picMain;
        private System.Windows.Forms.GroupBox grbEllipse;
        private System.Windows.Forms.RadioButton rdoRec;
        private System.Windows.Forms.RadioButton rdoLine;
        private System.Windows.Forms.GroupBox grbPen;
        private System.Windows.Forms.GroupBox grbBrushes;
        private System.Windows.Forms.RadioButton rdoEllipse;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.RadioButton rdoBrushSolid;
        private System.Windows.Forms.RadioButton rdoBrushGradient;
        private System.Windows.Forms.RadioButton rdoBrushTexture;
        private System.Windows.Forms.RadioButton rdoBrushHatch;
        private System.Windows.Forms.Label lblLineColor;
    }
}

