namespace shiw_C3D.WPF
{
    partial class shiw_export_CADelements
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


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_select = new System.Windows.Forms.Button();
            this.msg_line = new System.Windows.Forms.Label();
            this.msg_pline = new System.Windows.Forms.Label();
            this.msg_spline = new System.Windows.Forms.Label();
            this.msg_arc = new System.Windows.Forms.Label();
            this.msg_circle = new System.Windows.Forms.Label();
            this.msg_ellipse = new System.Windows.Forms.Label();
            this.msg_text = new System.Windows.Forms.Label();
            this.msg_total = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.msg_blockRefs = new System.Windows.Forms.Label();
            this.chk_blockRef = new System.Windows.Forms.CheckBox();
            this.num_Spline_precision = new System.Windows.Forms.NumericUpDown();
            this.chk_text = new System.Windows.Forms.CheckBox();
            this.chk_ellipse = new System.Windows.Forms.CheckBox();
            this.chk_circle = new System.Windows.Forms.CheckBox();
            this.chk_arc = new System.Windows.Forms.CheckBox();
            this.chk_spline = new System.Windows.Forms.CheckBox();
            this.chk_pline = new System.Windows.Forms.CheckBox();
            this.chk_line = new System.Windows.Forms.CheckBox();
            this.chk_text_match_ClosedRegion = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.num_Spline_precision)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.Coral;
            this.btn_ok.Location = new System.Drawing.Point(227, 342);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(66, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "导出";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(297, 342);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(51, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_select
            // 
            this.btn_select.BackColor = System.Drawing.Color.Cyan;
            this.btn_select.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_select.Location = new System.Drawing.Point(12, 5);
            this.btn_select.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_select.Name = "btn_select";
            this.btn_select.Size = new System.Drawing.Size(336, 67);
            this.btn_select.TabIndex = 17;
            this.btn_select.Text = "点我框选CAD内几何元素";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click);
            // 
            // msg_line
            // 
            this.msg_line.AutoSize = true;
            this.msg_line.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_line.ForeColor = System.Drawing.Color.Red;
            this.msg_line.Location = new System.Drawing.Point(111, 78);
            this.msg_line.Name = "msg_line";
            this.msg_line.Size = new System.Drawing.Size(45, 15);
            this.msg_line.TabIndex = 19;
            this.msg_line.Text = "结果1";
            // 
            // msg_pline
            // 
            this.msg_pline.AutoSize = true;
            this.msg_pline.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_pline.ForeColor = System.Drawing.Color.Red;
            this.msg_pline.Location = new System.Drawing.Point(111, 105);
            this.msg_pline.Name = "msg_pline";
            this.msg_pline.Size = new System.Drawing.Size(45, 15);
            this.msg_pline.TabIndex = 22;
            this.msg_pline.Text = "结果1";
            // 
            // msg_spline
            // 
            this.msg_spline.AutoSize = true;
            this.msg_spline.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_spline.ForeColor = System.Drawing.Color.Red;
            this.msg_spline.Location = new System.Drawing.Point(111, 134);
            this.msg_spline.Name = "msg_spline";
            this.msg_spline.Size = new System.Drawing.Size(45, 15);
            this.msg_spline.TabIndex = 24;
            this.msg_spline.Text = "结果1";
            // 
            // msg_arc
            // 
            this.msg_arc.AutoSize = true;
            this.msg_arc.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_arc.ForeColor = System.Drawing.Color.Red;
            this.msg_arc.Location = new System.Drawing.Point(111, 162);
            this.msg_arc.Name = "msg_arc";
            this.msg_arc.Size = new System.Drawing.Size(45, 15);
            this.msg_arc.TabIndex = 26;
            this.msg_arc.Text = "结果1";
            // 
            // msg_circle
            // 
            this.msg_circle.AutoSize = true;
            this.msg_circle.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_circle.ForeColor = System.Drawing.Color.Red;
            this.msg_circle.Location = new System.Drawing.Point(111, 189);
            this.msg_circle.Name = "msg_circle";
            this.msg_circle.Size = new System.Drawing.Size(45, 15);
            this.msg_circle.TabIndex = 28;
            this.msg_circle.Text = "结果1";
            // 
            // msg_ellipse
            // 
            this.msg_ellipse.AutoSize = true;
            this.msg_ellipse.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_ellipse.ForeColor = System.Drawing.Color.Red;
            this.msg_ellipse.Location = new System.Drawing.Point(111, 214);
            this.msg_ellipse.Name = "msg_ellipse";
            this.msg_ellipse.Size = new System.Drawing.Size(45, 15);
            this.msg_ellipse.TabIndex = 30;
            this.msg_ellipse.Text = "结果1";
            // 
            // msg_text
            // 
            this.msg_text.AutoSize = true;
            this.msg_text.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_text.ForeColor = System.Drawing.Color.Red;
            this.msg_text.Location = new System.Drawing.Point(111, 239);
            this.msg_text.Name = "msg_text";
            this.msg_text.Size = new System.Drawing.Size(45, 15);
            this.msg_text.TabIndex = 32;
            this.msg_text.Text = "结果1";
            // 
            // msg_total
            // 
            this.msg_total.AutoSize = true;
            this.msg_total.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_total.ForeColor = System.Drawing.Color.Red;
            this.msg_total.Location = new System.Drawing.Point(111, 293);
            this.msg_total.Name = "msg_total";
            this.msg_total.Size = new System.Drawing.Size(45, 15);
            this.msg_total.TabIndex = 34;
            this.msg_total.Text = "结果1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(226, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 36;
            this.label1.Text = "拟合精度";
            // 
            // msg_blockRefs
            // 
            this.msg_blockRefs.AutoSize = true;
            this.msg_blockRefs.Font = new System.Drawing.Font("宋体", 9F);
            this.msg_blockRefs.ForeColor = System.Drawing.Color.Red;
            this.msg_blockRefs.Location = new System.Drawing.Point(110, 264);
            this.msg_blockRefs.Name = "msg_blockRefs";
            this.msg_blockRefs.Size = new System.Drawing.Size(45, 15);
            this.msg_blockRefs.TabIndex = 37;
            this.msg_blockRefs.Text = "结果1";
            // 
            // chk_blockRef
            // 
            this.chk_blockRef.AutoSize = true;
            this.chk_blockRef.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_BlockRefs;
            this.chk_blockRef.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_blockRef.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_BlockRefs", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_blockRef.Location = new System.Drawing.Point(19, 263);
            this.chk_blockRef.Name = "chk_blockRef";
            this.chk_blockRef.Size = new System.Drawing.Size(44, 19);
            this.chk_blockRef.TabIndex = 38;
            this.chk_blockRef.Text = "块";
            this.chk_blockRef.UseVisualStyleBackColor = true;
            this.chk_blockRef.CheckedChanged += new System.EventHandler(this.chk_blockRef_CheckedChanged);
            // 
            // num_Spline_precision
            // 
            this.num_Spline_precision.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CAD_SplinePrecision", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_Spline_precision.Location = new System.Drawing.Point(297, 129);
            this.num_Spline_precision.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.num_Spline_precision.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.num_Spline_precision.Name = "num_Spline_precision";
            this.num_Spline_precision.Size = new System.Drawing.Size(47, 25);
            this.num_Spline_precision.TabIndex = 35;
            this.num_Spline_precision.Value = global::shiw_C3D.Properties.Settings.Default.shiw_export_CAD_SplinePrecision;
            // 
            // chk_text
            // 
            this.chk_text.AutoSize = true;
            this.chk_text.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Text;
            this.chk_text.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_text.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Text", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_text.Location = new System.Drawing.Point(20, 238);
            this.chk_text.Name = "chk_text";
            this.chk_text.Size = new System.Drawing.Size(59, 19);
            this.chk_text.TabIndex = 33;
            this.chk_text.Text = "文本";
            this.chk_text.UseVisualStyleBackColor = true;
            this.chk_text.CheckedChanged += new System.EventHandler(this.chk_text_CheckedChanged);
            // 
            // chk_ellipse
            // 
            this.chk_ellipse.AutoSize = true;
            this.chk_ellipse.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Ellipse;
            this.chk_ellipse.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_ellipse.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Ellipse", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_ellipse.Location = new System.Drawing.Point(20, 213);
            this.chk_ellipse.Name = "chk_ellipse";
            this.chk_ellipse.Size = new System.Drawing.Size(59, 19);
            this.chk_ellipse.TabIndex = 31;
            this.chk_ellipse.Text = "椭圆";
            this.chk_ellipse.UseVisualStyleBackColor = true;
            this.chk_ellipse.CheckedChanged += new System.EventHandler(this.chk_ellipse_CheckedChanged);
            // 
            // chk_circle
            // 
            this.chk_circle.AutoSize = true;
            this.chk_circle.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Circle;
            this.chk_circle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_circle.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Circle", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_circle.Location = new System.Drawing.Point(20, 188);
            this.chk_circle.Name = "chk_circle";
            this.chk_circle.Size = new System.Drawing.Size(44, 19);
            this.chk_circle.TabIndex = 29;
            this.chk_circle.Text = "圆";
            this.chk_circle.UseVisualStyleBackColor = true;
            this.chk_circle.CheckedChanged += new System.EventHandler(this.chk_circle_CheckedChanged);
            // 
            // chk_arc
            // 
            this.chk_arc.AutoSize = true;
            this.chk_arc.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Arc;
            this.chk_arc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_arc.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Arc", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_arc.Location = new System.Drawing.Point(20, 161);
            this.chk_arc.Name = "chk_arc";
            this.chk_arc.Size = new System.Drawing.Size(59, 19);
            this.chk_arc.TabIndex = 27;
            this.chk_arc.Text = "圆弧";
            this.chk_arc.UseVisualStyleBackColor = true;
            this.chk_arc.CheckedChanged += new System.EventHandler(this.chk_arc_CheckedChanged);
            // 
            // chk_spline
            // 
            this.chk_spline.AutoSize = true;
            this.chk_spline.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_spLine;
            this.chk_spline.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_spline.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_spLine", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_spline.Location = new System.Drawing.Point(20, 132);
            this.chk_spline.Name = "chk_spline";
            this.chk_spline.Size = new System.Drawing.Size(89, 19);
            this.chk_spline.TabIndex = 25;
            this.chk_spline.Text = "样条曲线";
            this.chk_spline.UseVisualStyleBackColor = true;
            this.chk_spline.CheckedChanged += new System.EventHandler(this.chk_spline_CheckedChanged);
            // 
            // chk_pline
            // 
            this.chk_pline.AutoSize = true;
            this.chk_pline.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Pline;
            this.chk_pline.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_pline.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Pline", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_pline.Location = new System.Drawing.Point(20, 104);
            this.chk_pline.Name = "chk_pline";
            this.chk_pline.Size = new System.Drawing.Size(74, 19);
            this.chk_pline.TabIndex = 23;
            this.chk_pline.Text = "多段线";
            this.chk_pline.UseVisualStyleBackColor = true;
            this.chk_pline.CheckedChanged += new System.EventHandler(this.chk_pline_CheckedChanged);
            // 
            // chk_line
            // 
            this.chk_line.AutoSize = true;
            this.chk_line.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_Type_Line;
            this.chk_line.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_line.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_Type_Line", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_line.Location = new System.Drawing.Point(20, 77);
            this.chk_line.Name = "chk_line";
            this.chk_line.Size = new System.Drawing.Size(59, 19);
            this.chk_line.TabIndex = 21;
            this.chk_line.Text = "直线";
            this.chk_line.UseVisualStyleBackColor = true;
            this.chk_line.CheckedChanged += new System.EventHandler(this.chk_line_CheckedChanged);
            // 
            // chk_text_match_ClosedRegion
            // 
            this.chk_text_match_ClosedRegion.AutoSize = true;
            this.chk_text_match_ClosedRegion.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_export_CADelement_matchTextInClosedRegion;
            this.chk_text_match_ClosedRegion.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_text_match_ClosedRegion.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_export_CADelement_matchTextInClosedRegion", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_text_match_ClosedRegion.Location = new System.Drawing.Point(19, 349);
            this.chk_text_match_ClosedRegion.Name = "chk_text_match_ClosedRegion";
            this.chk_text_match_ClosedRegion.Size = new System.Drawing.Size(164, 19);
            this.chk_text_match_ClosedRegion.TabIndex = 20;
            this.chk_text_match_ClosedRegion.Text = "闭合区域内文字匹配";
            this.chk_text_match_ClosedRegion.UseVisualStyleBackColor = true;
            // 
            // shiw_export_CADelements
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 387);
            this.Controls.Add(this.chk_blockRef);
            this.Controls.Add(this.msg_blockRefs);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.num_Spline_precision);
            this.Controls.Add(this.msg_total);
            this.Controls.Add(this.chk_text);
            this.Controls.Add(this.msg_text);
            this.Controls.Add(this.chk_ellipse);
            this.Controls.Add(this.msg_ellipse);
            this.Controls.Add(this.chk_circle);
            this.Controls.Add(this.msg_circle);
            this.Controls.Add(this.chk_arc);
            this.Controls.Add(this.msg_arc);
            this.Controls.Add(this.chk_spline);
            this.Controls.Add(this.msg_spline);
            this.Controls.Add(this.chk_pline);
            this.Controls.Add(this.msg_pline);
            this.Controls.Add(this.chk_line);
            this.Controls.Add(this.chk_text_match_ClosedRegion);
            this.Controls.Add(this.msg_line);
            this.Controls.Add(this.btn_select);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(500, 500);
            this.MinimumSize = new System.Drawing.Size(350, 200);
            this.Name = "shiw_export_CADelements";
            this.Text = "导出CAD元素到【全景平台】";
            this.Load += new System.EventHandler(this.shiw_export_CADelements_Load);
            ((System.ComponentModel.ISupportInitialize)(this.num_Spline_precision)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.CheckBox chk_text_match_ClosedRegion;
        internal System.Windows.Forms.Label msg_line;
        private System.Windows.Forms.CheckBox chk_line;
        private System.Windows.Forms.CheckBox chk_pline;
        internal System.Windows.Forms.Label msg_pline;
        private System.Windows.Forms.CheckBox chk_spline;
        internal System.Windows.Forms.Label msg_spline;
        private System.Windows.Forms.CheckBox chk_arc;
        internal System.Windows.Forms.Label msg_arc;
        private System.Windows.Forms.CheckBox chk_circle;
        internal System.Windows.Forms.Label msg_circle;
        private System.Windows.Forms.CheckBox chk_ellipse;
        internal System.Windows.Forms.Label msg_ellipse;
        private System.Windows.Forms.CheckBox chk_text;
        internal System.Windows.Forms.Label msg_text;
        internal System.Windows.Forms.Label msg_total;
        private System.Windows.Forms.NumericUpDown num_Spline_precision;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chk_blockRef;
        internal System.Windows.Forms.Label msg_blockRefs;
    }
}