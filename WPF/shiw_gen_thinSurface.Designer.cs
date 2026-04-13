namespace shiw_C3D.WPF
{
    partial class shiw_gen_thinSurface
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
            this.btn_bounds = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.unit_gapX = new System.Windows.Forms.Label();
            this.btn_test = new System.Windows.Forms.Button();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.unit_gapY = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.num_gapY = new System.Windows.Forms.NumericUpDown();
            this.num_gapX = new System.Windows.Forms.NumericUpDown();
            this.lbl_surfaceInfo = new System.Windows.Forms.Label();
            this.lbl_thiningInfo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_bounds = new System.Windows.Forms.Label();
            this.chk_localBounds = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.num_gapY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_gapX)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_bounds
            // 
            this.btn_bounds.Location = new System.Drawing.Point(148, 88);
            this.btn_bounds.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_bounds.Name = "btn_bounds";
            this.btn_bounds.Size = new System.Drawing.Size(84, 28);
            this.btn_bounds.TabIndex = 18;
            this.btn_bounds.Text = "点我选择";
            this.btn_bounds.UseVisualStyleBackColor = true;
            this.btn_bounds.Visible = false;
            this.btn_bounds.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(56, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 28;
            this.label2.Text = "横向间距:";
            // 
            // unit_gapX
            // 
            this.unit_gapX.AutoSize = true;
            this.unit_gapX.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.unit_gapX.Location = new System.Drawing.Point(247, 128);
            this.unit_gapX.Name = "unit_gapX";
            this.unit_gapX.Size = new System.Drawing.Size(17, 18);
            this.unit_gapX.TabIndex = 30;
            this.unit_gapX.Text = "m";
            // 
            // btn_test
            // 
            this.btn_test.BackColor = System.Drawing.Color.DarkSalmon;
            this.btn_test.Location = new System.Drawing.Point(338, 196);
            this.btn_test.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(85, 37);
            this.btn_test.TabIndex = 53;
            this.btn_test.Text = "疏化";
            this.btn_test.UseVisualStyleBackColor = false;
            this.btn_test.Click += new System.EventHandler(this.btn_test_Click);
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(148, 11);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(323, 25);
            this.cmbox_surface.TabIndex = 54;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(24, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 20);
            this.label5.TabIndex = 55;
            this.label5.Text = "待疏化曲面:";
            // 
            // unit_gapY
            // 
            this.unit_gapY.AutoSize = true;
            this.unit_gapY.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.unit_gapY.Location = new System.Drawing.Point(247, 161);
            this.unit_gapY.Name = "unit_gapY";
            this.unit_gapY.Size = new System.Drawing.Size(17, 18);
            this.unit_gapY.TabIndex = 58;
            this.unit_gapY.Text = "m";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10F);
            this.label6.Location = new System.Drawing.Point(56, 162);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 17);
            this.label6.TabIndex = 56;
            this.label6.Text = "纵向间距:";
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(429, 196);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(61, 37);
            this.btn_cancel.TabIndex = 59;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click_1);
            // 
            // num_gapY
            // 
            this.num_gapY.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwThinSurface_gapY", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_gapY.DecimalPlaces = 2;
            this.num_gapY.Location = new System.Drawing.Point(147, 158);
            this.num_gapY.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_gapY.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.num_gapY.Name = "num_gapY";
            this.num_gapY.Size = new System.Drawing.Size(95, 25);
            this.num_gapY.TabIndex = 61;
            this.num_gapY.Value = global::shiw_C3D.Properties.Settings.Default.shiwThinSurface_gapY;
            this.num_gapY.ValueChanged += new System.EventHandler(this.num_gapY_ValueChanged_1);
            // 
            // num_gapX
            // 
            this.num_gapX.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwThinSurface_gapX", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_gapX.DecimalPlaces = 2;
            this.num_gapX.Location = new System.Drawing.Point(147, 125);
            this.num_gapX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_gapX.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_gapX.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.num_gapX.Name = "num_gapX";
            this.num_gapX.Size = new System.Drawing.Size(96, 25);
            this.num_gapX.TabIndex = 29;
            this.num_gapX.ThousandsSeparator = true;
            this.num_gapX.Value = global::shiw_C3D.Properties.Settings.Default.shiwThinSurface_gapX;
            this.num_gapX.ValueChanged += new System.EventHandler(this.num_gapX_ValueChanged);
            // 
            // lbl_surfaceInfo
            // 
            this.lbl_surfaceInfo.AutoSize = true;
            this.lbl_surfaceInfo.ForeColor = System.Drawing.Color.Peru;
            this.lbl_surfaceInfo.Location = new System.Drawing.Point(145, 40);
            this.lbl_surfaceInfo.Name = "lbl_surfaceInfo";
            this.lbl_surfaceInfo.Size = new System.Drawing.Size(55, 15);
            this.lbl_surfaceInfo.TabIndex = 62;
            this.lbl_surfaceInfo.Text = "label3";
            // 
            // lbl_thiningInfo
            // 
            this.lbl_thiningInfo.AutoSize = true;
            this.lbl_thiningInfo.ForeColor = System.Drawing.Color.Peru;
            this.lbl_thiningInfo.Location = new System.Drawing.Point(280, 128);
            this.lbl_thiningInfo.Name = "lbl_thiningInfo";
            this.lbl_thiningInfo.Size = new System.Drawing.Size(55, 15);
            this.lbl_thiningInfo.TabIndex = 63;
            this.lbl_thiningInfo.Text = "label3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Enabled = false;
            this.label3.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(30, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 17);
            this.label3.TabIndex = 65;
            this.label3.Text = "疏化参数:";
            // 
            // lbl_bounds
            // 
            this.lbl_bounds.AutoSize = true;
            this.lbl_bounds.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lbl_bounds.Location = new System.Drawing.Point(247, 95);
            this.lbl_bounds.Name = "lbl_bounds";
            this.lbl_bounds.Size = new System.Drawing.Size(55, 15);
            this.lbl_bounds.TabIndex = 66;
            this.lbl_bounds.Text = "label3";
            this.lbl_bounds.Visible = false;
            // 
            // chk_localBounds
            // 
            this.chk_localBounds.AutoSize = true;
            this.chk_localBounds.Font = new System.Drawing.Font("宋体", 10F);
            this.chk_localBounds.Location = new System.Drawing.Point(37, 94);
            this.chk_localBounds.Name = "chk_localBounds";
            this.chk_localBounds.Size = new System.Drawing.Size(107, 21);
            this.chk_localBounds.TabIndex = 67;
            this.chk_localBounds.Text = "局部边界:";
            this.chk_localBounds.UseVisualStyleBackColor = true;
            this.chk_localBounds.CheckedChanged += new System.EventHandler(this.chk_localBounds_CheckedChanged);
            // 
            // shiw_gen_thinSurface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(502, 244);
            this.Controls.Add(this.chk_localBounds);
            this.Controls.Add(this.lbl_bounds);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl_thiningInfo);
            this.Controls.Add(this.lbl_surfaceInfo);
            this.Controls.Add(this.num_gapY);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.unit_gapY);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_test);
            this.Controls.Add(this.btn_bounds);
            this.Controls.Add(this.unit_gapX);
            this.Controls.Add(this.num_gapX);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(1200, 1000);
            this.MinimumSize = new System.Drawing.Size(520, 154);
            this.Name = "shiw_gen_thinSurface";
            this.Text = "疏化曲面";
            this.Load += new System.EventHandler(this.shiw_gen_thinSurface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.num_gapY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_gapX)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)

        {
            int WM_KEYDOWN = 256;
            int WM_SYSKEYDOWN = 260;
            if (msg.Msg == WM_KEYDOWN | msg.Msg == WM_SYSKEYDOWN)
            {
                switch (keyData)
                {
                    case System.Windows.Forms.Keys.Escape:
                        this.Close();//esc关闭窗体
                        break;
                }
            }
            return false;
        }


        #endregion
        internal System.Windows.Forms.Button btn_bounds;
        internal System.Windows.Forms.NumericUpDown num_gapX;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label unit_gapX;
        internal System.Windows.Forms.Button btn_test;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Label unit_gapY;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.NumericUpDown num_gapY;
        private System.Windows.Forms.Label lbl_surfaceInfo;
        private System.Windows.Forms.Label lbl_thiningInfo;
        internal System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_bounds;
        private System.Windows.Forms.CheckBox chk_localBounds;
    }
}