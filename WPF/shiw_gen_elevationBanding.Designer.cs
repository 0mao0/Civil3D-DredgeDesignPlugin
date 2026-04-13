namespace shiw_C3D.WPF
{
    partial class shiw_gen_elevationBanding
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
            this.lbl_min = new System.Windows.Forms.Label();
            this.lbl_max = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_info = new System.Windows.Forms.Label();
            this.num_invl = new System.Windows.Forms.NumericUpDown();
            this.cbx_changeScheme = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.flp_color = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grp_lvl = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lvl_path = new System.Windows.Forms.TextBox();
            this.btn_open_lvl = new System.Windows.Forms.Button();
            this.btn_reverse = new System.Windows.Forms.Button();
            this.cbx_rangeType = new System.Windows.Forms.ComboBox();
            this.num_steps = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_eleOn = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.num_invl)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.grp_lvl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_steps)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(338, 195);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(76, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "应用";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Visible = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(424, 195);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(110, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "退出";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // lbl_min
            // 
            this.lbl_min.AutoSize = true;
            this.lbl_min.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_min.Location = new System.Drawing.Point(6, 75);
            this.lbl_min.Name = "lbl_min";
            this.lbl_min.Size = new System.Drawing.Size(28, 14);
            this.lbl_min.TabIndex = 26;
            this.lbl_min.Text = "min";
            // 
            // lbl_max
            // 
            this.lbl_max.AutoSize = true;
            this.lbl_max.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_max.Location = new System.Drawing.Point(476, 75);
            this.lbl_max.Name = "lbl_max";
            this.lbl_max.Size = new System.Drawing.Size(28, 14);
            this.lbl_max.TabIndex = 25;
            this.lbl_max.Text = "max";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(96, 21);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(231, 25);
            this.cmbox_surface.TabIndex = 32;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(12, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "曲   面:";
            // 
            // lbl_info
            // 
            this.lbl_info.AutoSize = true;
            this.lbl_info.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_info.ForeColor = System.Drawing.Color.Red;
            this.lbl_info.Location = new System.Drawing.Point(23, 203);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(61, 15);
            this.lbl_info.TabIndex = 39;
            this.lbl_info.Text = "label6";
            // 
            // num_invl
            // 
            this.num_invl.DecimalPlaces = 2;
            this.num_invl.Font = new System.Drawing.Font("宋体", 8F);
            this.num_invl.Location = new System.Drawing.Point(275, 113);
            this.num_invl.Margin = new System.Windows.Forms.Padding(0);
            this.num_invl.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_invl.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.num_invl.Name = "num_invl";
            this.num_invl.Size = new System.Drawing.Size(70, 23);
            this.num_invl.TabIndex = 37;
            this.num_invl.ThousandsSeparator = true;
            this.num_invl.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.num_invl.ValueChanged += new System.EventHandler(this.num_invl_ValueChanged);
            // 
            // cbx_changeScheme
            // 
            this.cbx_changeScheme.FormattingEnabled = true;
            this.cbx_changeScheme.Items.AddRange(new object[] {
            "初始",
            "surfer",
            "红蓝渐变",
            "lvl文件"});
            this.cbx_changeScheme.Location = new System.Drawing.Point(109, 18);
            this.cbx_changeScheme.Margin = new System.Windows.Forms.Padding(0);
            this.cbx_changeScheme.Name = "cbx_changeScheme";
            this.cbx_changeScheme.Size = new System.Drawing.Size(126, 23);
            this.cbx_changeScheme.TabIndex = 40;
            this.cbx_changeScheme.SelectedIndexChanged += new System.EventHandler(this.cbx_changeScheme_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10F);
            this.label4.Location = new System.Drawing.Point(16, 21);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 17);
            this.label4.TabIndex = 41;
            this.label4.Text = "期望色带：";
            // 
            // flp_color
            // 
            this.flp_color.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flp_color.Location = new System.Drawing.Point(15, 46);
            this.flp_color.Margin = new System.Windows.Forms.Padding(0);
            this.flp_color.Name = "flp_color";
            this.flp_color.Size = new System.Drawing.Size(512, 29);
            this.flp_color.TabIndex = 42;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.grp_lvl);
            this.groupBox1.Controls.Add(this.btn_reverse);
            this.groupBox1.Controls.Add(this.cbx_rangeType);
            this.groupBox1.Controls.Add(this.cbx_changeScheme);
            this.groupBox1.Controls.Add(this.num_steps);
            this.groupBox1.Controls.Add(this.flp_color);
            this.groupBox1.Controls.Add(this.num_invl);
            this.groupBox1.Controls.Add(this.lbl_min);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lbl_max);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(7, 51);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(536, 149);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            // 
            // grp_lvl
            // 
            this.grp_lvl.Controls.Add(this.label6);
            this.grp_lvl.Controls.Add(this.lvl_path);
            this.grp_lvl.Controls.Add(this.btn_open_lvl);
            this.grp_lvl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grp_lvl.Location = new System.Drawing.Point(5, 92);
            this.grp_lvl.Name = "grp_lvl";
            this.grp_lvl.Size = new System.Drawing.Size(522, 47);
            this.grp_lvl.TabIndex = 48;
            this.grp_lvl.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 9F);
            this.label6.Location = new System.Drawing.Point(11, 19);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 15);
            this.label6.TabIndex = 49;
            this.label6.Text = "lvl文件：";
            // 
            // lvl_path
            // 
            this.lvl_path.Enabled = false;
            this.lvl_path.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lvl_path.Location = new System.Drawing.Point(89, 14);
            this.lvl_path.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lvl_path.Name = "lvl_path";
            this.lvl_path.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lvl_path.Size = new System.Drawing.Size(387, 25);
            this.lvl_path.TabIndex = 47;
            this.lvl_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_open_lvl
            // 
            this.btn_open_lvl.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_lvl.Location = new System.Drawing.Point(482, 15);
            this.btn_open_lvl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_open_lvl.Name = "btn_open_lvl";
            this.btn_open_lvl.Size = new System.Drawing.Size(32, 24);
            this.btn_open_lvl.TabIndex = 48;
            this.btn_open_lvl.Text = "...";
            this.btn_open_lvl.UseVisualStyleBackColor = true;
            this.btn_open_lvl.Click += new System.EventHandler(this.btn_open_lvl_Click);
            // 
            // btn_reverse
            // 
            this.btn_reverse.Location = new System.Drawing.Point(248, 16);
            this.btn_reverse.Margin = new System.Windows.Forms.Padding(0);
            this.btn_reverse.Name = "btn_reverse";
            this.btn_reverse.Size = new System.Drawing.Size(87, 25);
            this.btn_reverse.TabIndex = 44;
            this.btn_reverse.Text = "取反";
            this.btn_reverse.UseVisualStyleBackColor = true;
            this.btn_reverse.Click += new System.EventHandler(this.btn_reverse_Click);
            // 
            // cbx_rangeType
            // 
            this.cbx_rangeType.DisplayMember = "0";
            this.cbx_rangeType.FormattingEnabled = true;
            this.cbx_rangeType.Items.AddRange(new object[] {
            "初始分布",
            "按分段",
            "按高程"});
            this.cbx_rangeType.Location = new System.Drawing.Point(88, 113);
            this.cbx_rangeType.Margin = new System.Windows.Forms.Padding(0);
            this.cbx_rangeType.Name = "cbx_rangeType";
            this.cbx_rangeType.Size = new System.Drawing.Size(109, 23);
            this.cbx_rangeType.TabIndex = 44;
            this.cbx_rangeType.SelectedIndexChanged += new System.EventHandler(this.cbx_rangeType_SelectedIndexChanged);
            // 
            // num_steps
            // 
            this.num_steps.Font = new System.Drawing.Font("宋体", 8F);
            this.num_steps.Location = new System.Drawing.Point(203, 113);
            this.num_steps.Margin = new System.Windows.Forms.Padding(0);
            this.num_steps.Maximum = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.num_steps.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.num_steps.Name = "num_steps";
            this.num_steps.Size = new System.Drawing.Size(63, 23);
            this.num_steps.TabIndex = 44;
            this.num_steps.ThousandsSeparator = true;
            this.num_steps.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.num_steps.ValueChanged += new System.EventHandler(this.num_gaps_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 8F);
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(108, 96);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 14);
            this.label5.TabIndex = 46;
            this.label5.Text = "分布类型";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 8F);
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(275, 97);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 14);
            this.label1.TabIndex = 43;
            this.label1.Text = "按高差(m)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 8F);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(205, 97);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 14);
            this.label3.TabIndex = 45;
            this.label3.Text = "分段数";
            // 
            // lbl_eleOn
            // 
            this.lbl_eleOn.AutoSize = true;
            this.lbl_eleOn.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_eleOn.ForeColor = System.Drawing.Color.Red;
            this.lbl_eleOn.Location = new System.Drawing.Point(334, 28);
            this.lbl_eleOn.Name = "lbl_eleOn";
            this.lbl_eleOn.Size = new System.Drawing.Size(0, 14);
            this.lbl_eleOn.TabIndex = 48;
            // 
            // shiw_gen_elevationBanding
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(551, 237);
            this.Controls.Add(this.lbl_eleOn);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_info);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(1000, 500);
            this.MinimumSize = new System.Drawing.Size(569, 280);
            this.Name = "shiw_gen_elevationBanding";
            this.Text = "曲面高程颜色修改";
            this.Load += new System.EventHandler(this.shiw_elevation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.num_invl)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grp_lvl.ResumeLayout(false);
            this.grp_lvl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_steps)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label lbl_min;
        internal System.Windows.Forms.Label lbl_max;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.NumericUpDown num_invl;
        private System.Windows.Forms.Label lbl_info;
        private System.Windows.Forms.ComboBox cbx_changeScheme;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.FlowLayoutPanel flp_color;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.NumericUpDown num_steps;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbx_rangeType;
        internal System.Windows.Forms.Button btn_reverse;
        internal System.Windows.Forms.Button btn_open_lvl;
        internal System.Windows.Forms.TextBox lvl_path;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox grp_lvl;
        internal System.Windows.Forms.Label lbl_eleOn;
    }
}