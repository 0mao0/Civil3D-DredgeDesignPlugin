namespace shiw_C3D.WPF
{
    partial class shiw_gen_3Ddrege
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
            this.cmbox_terrainSurface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.cmbox_digSurface = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_hint1 = new System.Windows.Forms.Label();
            this.rstBox = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.grp_stations = new System.Windows.Forms.GroupBox();
            this.num_slope = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.num_ultraDepth = new System.Windows.Forms.NumericUpDown();
            this.num_ultraWidth = new System.Windows.Forms.NumericUpDown();
            this.l1 = new System.Windows.Forms.Label();
            this.l2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.grp_stations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_slope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_ultraDepth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_ultraWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbox_terrainSurface
            // 
            this.cmbox_terrainSurface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_terrainSurface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_terrainSurface.FormattingEnabled = true;
            this.cmbox_terrainSurface.Location = new System.Drawing.Point(97, 13);
            this.cmbox_terrainSurface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_terrainSurface.Name = "cmbox_terrainSurface";
            this.cmbox_terrainSurface.Size = new System.Drawing.Size(323, 25);
            this.cmbox_terrainSurface.TabIndex = 32;
            this.cmbox_terrainSurface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(12, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "地形曲面:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(335, 95);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 31);
            this.button1.TabIndex = 36;
            this.button1.Text = "计算";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(335, 131);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(85, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cmbox_digSurface
            // 
            this.cmbox_digSurface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_digSurface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_digSurface.FormattingEnabled = true;
            this.cmbox_digSurface.Location = new System.Drawing.Point(97, 49);
            this.cmbox_digSurface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_digSurface.Name = "cmbox_digSurface";
            this.cmbox_digSurface.Size = new System.Drawing.Size(323, 25);
            this.cmbox_digSurface.TabIndex = 37;
            this.cmbox_digSurface.SelectedIndexChanged += new System.EventHandler(this.cmbox_digSurface_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10F);
            this.label1.Location = new System.Drawing.Point(12, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 17);
            this.label1.TabIndex = 38;
            this.label1.Text = "开挖曲面:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10F);
            this.label3.Location = new System.Drawing.Point(12, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 17);
            this.label3.TabIndex = 39;
            this.label3.Text = "坡比:";
            // 
            // lbl_hint1
            // 
            this.lbl_hint1.AutoSize = true;
            this.lbl_hint1.ForeColor = System.Drawing.Color.Red;
            this.lbl_hint1.Location = new System.Drawing.Point(267, 199);
            this.lbl_hint1.Name = "lbl_hint1";
            this.lbl_hint1.Size = new System.Drawing.Size(19, 15);
            this.lbl_hint1.TabIndex = 51;
            this.lbl_hint1.Text = "👇";
            // 
            // rstBox
            // 
            this.rstBox.Location = new System.Drawing.Point(15, 220);
            this.rstBox.Name = "rstBox";
            this.rstBox.Size = new System.Drawing.Size(405, 177);
            this.rstBox.TabIndex = 52;
            this.rstBox.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("华文楷体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(164, 197);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 22);
            this.label4.TabIndex = 53;
            this.label4.Text = "计算结果";
            // 
            // grp_stations
            // 
            this.grp_stations.Controls.Add(this.num_slope);
            this.grp_stations.Controls.Add(this.label5);
            this.grp_stations.Controls.Add(this.label6);
            this.grp_stations.Controls.Add(this.label8);
            this.grp_stations.Controls.Add(this.num_ultraDepth);
            this.grp_stations.Controls.Add(this.num_ultraWidth);
            this.grp_stations.Controls.Add(this.label3);
            this.grp_stations.Controls.Add(this.l1);
            this.grp_stations.Controls.Add(this.l2);
            this.grp_stations.Location = new System.Drawing.Point(12, 72);
            this.grp_stations.Name = "grp_stations";
            this.grp_stations.Size = new System.Drawing.Size(225, 118);
            this.grp_stations.TabIndex = 54;
            this.grp_stations.TabStop = false;
            // 
            // num_slope
            // 
            this.num_slope.DecimalPlaces = 3;
            this.num_slope.Location = new System.Drawing.Point(64, 83);
            this.num_slope.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_slope.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_slope.Name = "num_slope";
            this.num_slope.Size = new System.Drawing.Size(79, 25);
            this.num_slope.TabIndex = 41;
            this.num_slope.ThousandsSeparator = true;
            this.num_slope.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 7F);
            this.label5.Location = new System.Drawing.Point(157, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 40;
            this.label5.Text = "(横/纵)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10F);
            this.label6.Location = new System.Drawing.Point(10, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "超深:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 10F);
            this.label8.Location = new System.Drawing.Point(10, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(51, 17);
            this.label8.TabIndex = 26;
            this.label8.Text = "超宽:";
            // 
            // num_ultraDepth
            // 
            this.num_ultraDepth.DecimalPlaces = 3;
            this.num_ultraDepth.Location = new System.Drawing.Point(63, 17);
            this.num_ultraDepth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_ultraDepth.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_ultraDepth.Name = "num_ultraDepth";
            this.num_ultraDepth.Size = new System.Drawing.Size(80, 25);
            this.num_ultraDepth.TabIndex = 27;
            this.num_ultraDepth.ThousandsSeparator = true;
            this.num_ultraDepth.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // num_ultraWidth
            // 
            this.num_ultraWidth.DecimalPlaces = 3;
            this.num_ultraWidth.Location = new System.Drawing.Point(64, 51);
            this.num_ultraWidth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_ultraWidth.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_ultraWidth.Name = "num_ultraWidth";
            this.num_ultraWidth.Size = new System.Drawing.Size(79, 25);
            this.num_ultraWidth.TabIndex = 28;
            this.num_ultraWidth.ThousandsSeparator = true;
            this.num_ultraWidth.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // l1
            // 
            this.l1.AutoSize = true;
            this.l1.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.l1.Location = new System.Drawing.Point(156, 23);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(55, 15);
            this.l1.TabIndex = 29;
            this.l1.Text = "Label4";
            // 
            // l2
            // 
            this.l2.AutoSize = true;
            this.l2.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.l2.Location = new System.Drawing.Point(156, 57);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(55, 15);
            this.l2.TabIndex = 30;
            this.l2.Text = "Label5";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(335, 167);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(85, 31);
            this.button2.TabIndex = 55;
            this.button2.Text = "合成曲面";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // shiw_gen_3Ddrege
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 403);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.rstBox);
            this.Controls.Add(this.lbl_hint1);
            this.Controls.Add(this.cmbox_digSurface);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmbox_terrainSurface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.grp_stations);
            this.Controls.Add(this.label4);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(450, 450);
            this.MinimumSize = new System.Drawing.Size(450, 420);
            this.Name = "shiw_gen_3Ddrege";
            this.Text = "三维超挖";
            this.Load += new System.EventHandler(this.shiw_gen_3Ddrege_Load);
            this.grp_stations.ResumeLayout(false);
            this.grp_stations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_slope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_ultraDepth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_ultraWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.ComboBox cmbox_terrainSurface;
        internal System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_digSurface;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label lbl_hint1;
        private System.Windows.Forms.RichTextBox rstBox;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox grp_stations;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.NumericUpDown num_ultraDepth;
        internal System.Windows.Forms.NumericUpDown num_ultraWidth;
        internal System.Windows.Forms.Label l1;
        internal System.Windows.Forms.Label l2;
        internal System.Windows.Forms.NumericUpDown num_slope;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button2;
    }
}