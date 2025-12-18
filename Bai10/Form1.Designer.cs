namespace Bai10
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
            this.lblDashStyle = new System.Windows.Forms.Label();
            this.cboDashStyle = new System.Windows.Forms.ComboBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.cboWidth = new System.Windows.Forms.ComboBox();
            this.lblLineJoin = new System.Windows.Forms.Label();
            this.cboLineJoin = new System.Windows.Forms.ComboBox();
            this.lblDashCap = new System.Windows.Forms.Label();
            this.cboDashCap = new System.Windows.Forms.ComboBox();
            this.lblStartCap = new System.Windows.Forms.Label();
            this.cboStartCap = new System.Windows.Forms.ComboBox();
            this.cboEndCap = new System.Windows.Forms.ComboBox();
            this.btnDraw = new System.Windows.Forms.Button();
            this.chkMultiMode = new System.Windows.Forms.CheckBox();
            this.lblEndCap = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            this.SuspendLayout();
            // 
            // picMain
            // 
            this.picMain.BackColor = System.Drawing.Color.White;
            this.picMain.Dock = System.Windows.Forms.DockStyle.Right;
            this.picMain.Location = new System.Drawing.Point(280, 0);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(361, 341);
            this.picMain.TabIndex = 0;
            this.picMain.TabStop = false;
            this.picMain.Paint += new System.Windows.Forms.PaintEventHandler(this.picMain_Paint);
            this.picMain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseDown);
            this.picMain.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseMove);
            this.picMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseUp);
            // 
            // lblDashStyle
            // 
            this.lblDashStyle.AutoSize = true;
            this.lblDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashStyle.Location = new System.Drawing.Point(12, 47);
            this.lblDashStyle.Name = "lblDashStyle";
            this.lblDashStyle.Size = new System.Drawing.Size(75, 16);
            this.lblDashStyle.TabIndex = 1;
            this.lblDashStyle.Text = "Dash Style:";
            // 
            // cboDashStyle
            // 
            this.cboDashStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDashStyle.FormattingEnabled = true;
            this.cboDashStyle.Items.AddRange(new object[] {
            "Solid",
            "Dash",
            "Dot",
            "DashDot",
            "DashDotDot",
            "Custom"});
            this.cboDashStyle.Location = new System.Drawing.Point(93, 46);
            this.cboDashStyle.Name = "cboDashStyle";
            this.cboDashStyle.Size = new System.Drawing.Size(121, 21);
            this.cboDashStyle.TabIndex = 2;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.Location = new System.Drawing.Point(12, 88);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(44, 16);
            this.lblWidth.TabIndex = 1;
            this.lblWidth.Text = "Width:";
            // 
            // cboWidth
            // 
            this.cboWidth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWidth.FormattingEnabled = true;
            this.cboWidth.Location = new System.Drawing.Point(93, 87);
            this.cboWidth.Name = "cboWidth";
            this.cboWidth.Size = new System.Drawing.Size(121, 21);
            this.cboWidth.TabIndex = 2;
            // 
            // lblLineJoin
            // 
            this.lblLineJoin.AutoSize = true;
            this.lblLineJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLineJoin.Location = new System.Drawing.Point(12, 129);
            this.lblLineJoin.Name = "lblLineJoin";
            this.lblLineJoin.Size = new System.Drawing.Size(63, 16);
            this.lblLineJoin.TabIndex = 1;
            this.lblLineJoin.Text = "Line Join:";
            // 
            // cboLineJoin
            // 
            this.cboLineJoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLineJoin.FormattingEnabled = true;
            this.cboLineJoin.Items.AddRange(new object[] {
            "Miter",
            "Bevel",
            "Round",
            "MiterClipped"});
            this.cboLineJoin.Location = new System.Drawing.Point(93, 128);
            this.cboLineJoin.Name = "cboLineJoin";
            this.cboLineJoin.Size = new System.Drawing.Size(121, 21);
            this.cboLineJoin.TabIndex = 2;
            // 
            // lblDashCap
            // 
            this.lblDashCap.AutoSize = true;
            this.lblDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashCap.Location = new System.Drawing.Point(12, 170);
            this.lblDashCap.Name = "lblDashCap";
            this.lblDashCap.Size = new System.Drawing.Size(70, 16);
            this.lblDashCap.TabIndex = 1;
            this.lblDashCap.Text = "Dash Cap:";
            // 
            // cboDashCap
            // 
            this.cboDashCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDashCap.FormattingEnabled = true;
            this.cboDashCap.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Triangle"});
            this.cboDashCap.Location = new System.Drawing.Point(93, 169);
            this.cboDashCap.Name = "cboDashCap";
            this.cboDashCap.Size = new System.Drawing.Size(121, 21);
            this.cboDashCap.TabIndex = 2;
            // 
            // lblStartCap
            // 
            this.lblStartCap.AutoSize = true;
            this.lblStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartCap.Location = new System.Drawing.Point(12, 211);
            this.lblStartCap.Name = "lblStartCap";
            this.lblStartCap.Size = new System.Drawing.Size(65, 16);
            this.lblStartCap.TabIndex = 1;
            this.lblStartCap.Text = "Start Cap:";
            // 
            // cboStartCap
            // 
            this.cboStartCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStartCap.FormattingEnabled = true;
            this.cboStartCap.Items.AddRange(new object[] {
            "Flat",
            "Square",
            "Round",
            "Triangle",
            "NoAnchor",
            "SquareAnchor",
            "RoundAnchor",
            "DiamondAnchor",
            "ArrowAnchor",
            "AnchorMask",
            "Custom"});
            this.cboStartCap.Location = new System.Drawing.Point(93, 210);
            this.cboStartCap.Name = "cboStartCap";
            this.cboStartCap.Size = new System.Drawing.Size(121, 21);
            this.cboStartCap.TabIndex = 2;
            // 
            // cboEndCap
            // 
            this.cboEndCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEndCap.FormattingEnabled = true;
            this.cboEndCap.Items.AddRange(new object[] {
            "Flat",
            "Square",
            "Round",
            "Triangle",
            "NoAnchor",
            "SquareAnchor",
            "RoundAnchor",
            "DiamondAnchor",
            "ArrowAnchor",
            "AnchorMask",
            "Custom"});
            this.cboEndCap.Location = new System.Drawing.Point(93, 251);
            this.cboEndCap.Name = "cboEndCap";
            this.cboEndCap.Size = new System.Drawing.Size(121, 21);
            this.cboEndCap.TabIndex = 2;
            // 
            // btnDraw
            // 
            this.btnDraw.Enabled = false;
            this.btnDraw.Location = new System.Drawing.Point(15, 306);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(75, 23);
            this.btnDraw.TabIndex = 3;
            this.btnDraw.Text = "Draw";
            this.btnDraw.UseVisualStyleBackColor = true;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            // 
            // chkMultiMode
            // 
            this.chkMultiMode.AutoSize = true;
            this.chkMultiMode.Location = new System.Drawing.Point(96, 310);
            this.chkMultiMode.Name = "chkMultiMode";
            this.chkMultiMode.Size = new System.Drawing.Size(106, 17);
            this.chkMultiMode.TabIndex = 4;
            this.chkMultiMode.Text = "Multi Lines Mode";
            this.chkMultiMode.UseVisualStyleBackColor = true;
            this.chkMultiMode.CheckedChanged += new System.EventHandler(this.chkMultiMode_CheckedChanged);
            // 
            // lblEndCap
            // 
            this.lblEndCap.AutoSize = true;
            this.lblEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndCap.Location = new System.Drawing.Point(12, 252);
            this.lblEndCap.Name = "lblEndCap";
            this.lblEndCap.Size = new System.Drawing.Size(62, 16);
            this.lblEndCap.TabIndex = 1;
            this.lblEndCap.Text = "End Cap:";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(566, 318);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 341);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.chkMultiMode);
            this.Controls.Add(this.btnDraw);
            this.Controls.Add(this.cboEndCap);
            this.Controls.Add(this.cboStartCap);
            this.Controls.Add(this.cboDashCap);
            this.Controls.Add(this.cboLineJoin);
            this.Controls.Add(this.lblEndCap);
            this.Controls.Add(this.lblStartCap);
            this.Controls.Add(this.cboWidth);
            this.Controls.Add(this.lblDashCap);
            this.Controls.Add(this.lblLineJoin);
            this.Controls.Add(this.cboDashStyle);
            this.Controls.Add(this.lblWidth);
            this.Controls.Add(this.lblDashStyle);
            this.Controls.Add(this.picMain);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picMain;
        private System.Windows.Forms.Label lblDashStyle;
        private System.Windows.Forms.ComboBox cboDashStyle;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.ComboBox cboWidth;
        private System.Windows.Forms.Label lblLineJoin;
        private System.Windows.Forms.ComboBox cboLineJoin;
        private System.Windows.Forms.Label lblDashCap;
        private System.Windows.Forms.ComboBox cboDashCap;
        private System.Windows.Forms.Label lblStartCap;
        private System.Windows.Forms.ComboBox cboStartCap;
        private System.Windows.Forms.ComboBox cboEndCap;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.CheckBox chkMultiMode;
        private System.Windows.Forms.Label lblEndCap;
        private System.Windows.Forms.Button btnClear;
    }
}

