namespace shiw_C3D.WPF
{
    partial class shiw_export_envelopeSurfacePts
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
            System.Windows.Forms.ColumnHeader 采样线编组名称;
            System.Windows.Forms.ColumnHeader 序号;
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.listView_saplineGroups = new System.Windows.Forms.ListView();
            this.button1 = new System.Windows.Forms.Button();
            this.transition_len = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.frame_stats = new System.Windows.Forms.Label();
            this.rdo_high = new System.Windows.Forms.RadioButton();
            this.rdo_low = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.ckb_borders = new System.Windows.Forms.CheckBox();
            采样线编组名称 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            序号 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).BeginInit();
            this.SuspendLayout();
            // 
            // 采样线编组名称
            // 
            采样线编组名称.Text = "采样线编组名称";
            采样线编组名称.Width = 415;
            // 
            // 序号
            // 
            序号.Text = "序号";
            序号.Width = 80;
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(344, 388);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(129, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(246, 388);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(92, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 11F);
            this.Label3.Location = new System.Drawing.Point(116, 9);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(237, 19);
            this.Label3.TabIndex = 9;
            this.Label3.Text = "曲面列表（不含体积曲面）";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10F);
            this.Label1.Location = new System.Drawing.Point(29, 263);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(85, 17);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "矩形区域:";
            // 
            // listView_saplineGroups
            // 
            this.listView_saplineGroups.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.listView_saplineGroups.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            序号,
            采样线编组名称});
            this.listView_saplineGroups.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listView_saplineGroups.Location = new System.Drawing.Point(20, 34);
            this.listView_saplineGroups.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listView_saplineGroups.MultiSelect = false;
            this.listView_saplineGroups.Name = "listView_saplineGroups";
            this.listView_saplineGroups.Size = new System.Drawing.Size(445, 215);
            this.listView_saplineGroups.TabIndex = 16;
            this.listView_saplineGroups.UseCompatibleStateImageBehavior = false;
            this.listView_saplineGroups.View = System.Windows.Forms.View.Details;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(139, 256);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 31);
            this.button1.TabIndex = 18;
            this.button1.Text = "点我单选";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // transition_len
            // 
            this.transition_len.DecimalPlaces = 2;
            this.transition_len.Location = new System.Drawing.Point(142, 294);
            this.transition_len.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.transition_len.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.transition_len.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.transition_len.Name = "transition_len";
            this.transition_len.Size = new System.Drawing.Size(96, 25);
            this.transition_len.TabIndex = 29;
            this.transition_len.ThousandsSeparator = true;
            this.transition_len.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(29, 298);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 28;
            this.label2.Text = "插值间距:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(244, 297);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 18);
            this.label4.TabIndex = 30;
            this.label4.Text = "m";
            // 
            // frame_stats
            // 
            this.frame_stats.AutoSize = true;
            this.frame_stats.Font = new System.Drawing.Font("宋体", 9F);
            this.frame_stats.Location = new System.Drawing.Point(245, 265);
            this.frame_stats.Name = "frame_stats";
            this.frame_stats.Size = new System.Drawing.Size(37, 15);
            this.frame_stats.TabIndex = 31;
            this.frame_stats.Text = "统计";
            // 
            // rdo_high
            // 
            this.rdo_high.AutoSize = true;
            this.rdo_high.Location = new System.Drawing.Point(221, 331);
            this.rdo_high.Name = "rdo_high";
            this.rdo_high.Size = new System.Drawing.Size(73, 19);
            this.rdo_high.TabIndex = 32;
            this.rdo_high.Text = "最高值";
            this.rdo_high.UseVisualStyleBackColor = true;
            // 
            // rdo_low
            // 
            this.rdo_low.AutoSize = true;
            this.rdo_low.Checked = true;
            this.rdo_low.Location = new System.Drawing.Point(142, 331);
            this.rdo_low.Name = "rdo_low";
            this.rdo_low.Size = new System.Drawing.Size(73, 19);
            this.rdo_low.TabIndex = 33;
            this.rdo_low.TabStop = true;
            this.rdo_low.Text = "最低值";
            this.rdo_low.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 10F);
            this.label5.Location = new System.Drawing.Point(29, 331);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 17);
            this.label5.TabIndex = 34;
            this.label5.Text = "同一位置取:";
            // 
            // ckb_borders
            // 
            this.ckb_borders.AutoSize = true;
            this.ckb_borders.Checked = true;
            this.ckb_borders.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_borders.Location = new System.Drawing.Point(33, 365);
            this.ckb_borders.Name = "ckb_borders";
            this.ckb_borders.Size = new System.Drawing.Size(194, 19);
            this.ckb_borders.TabIndex = 35;
            this.ckb_borders.Text = "包含原有曲面边界【线】";
            this.ckb_borders.UseVisualStyleBackColor = true;
            // 
            // shiw_export_envelopeSurfacePts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 429);
            this.Controls.Add(this.ckb_borders);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.rdo_low);
            this.Controls.Add(this.rdo_high);
            this.Controls.Add(this.frame_stats);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.transition_len);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.listView_saplineGroups);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "shiw_export_envelopeSurfacePts";
            this.Text = "提取包络面高程点";
            this.Load += new System.EventHandler(this.shiw_add_matList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.ListView listView_saplineGroups;
        internal System.Windows.Forms.Button button1;
        internal System.Windows.Forms.NumericUpDown transition_len;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label frame_stats;
        private System.Windows.Forms.RadioButton rdo_high;
        private System.Windows.Forms.RadioButton rdo_low;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox ckb_borders;
    }
}