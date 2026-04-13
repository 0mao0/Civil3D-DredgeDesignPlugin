namespace shiw_C3D.WPF
{
    partial class shiw_gen_settlementSurface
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
            this.cmbox_alignment = new System.Windows.Forms.ComboBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.csv_path = new System.Windows.Forms.TextBox();
            this.btn_open_CPlan = new System.Windows.Forms.Button();
            this.transition_len = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_filesInfo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(328, 203);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(175, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成沉降线曲面";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(328, 238);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(173, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cmbox_alignment
            // 
            this.cmbox_alignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_alignment.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_alignment.FormattingEnabled = true;
            this.cmbox_alignment.Location = new System.Drawing.Point(164, 41);
            this.cmbox_alignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_alignment.Name = "cmbox_alignment";
            this.cmbox_alignment.Size = new System.Drawing.Size(344, 25);
            this.cmbox_alignment.TabIndex = 7;
            this.cmbox_alignment.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.Location = new System.Drawing.Point(57, 45);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(99, 20);
            this.Label2.TabIndex = 11;
            this.Label2.Text = "堤坝轴线:";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(164, 8);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(344, 25);
            this.cmbox_surface.TabIndex = 8;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(57, 8);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(99, 20);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "天然滩面:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(7, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "Qep-csv文件夹:";
            // 
            // csv_path
            // 
            this.csv_path.Enabled = false;
            this.csv_path.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.csv_path.Location = new System.Drawing.Point(164, 84);
            this.csv_path.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.csv_path.Name = "csv_path";
            this.csv_path.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.csv_path.Size = new System.Drawing.Size(307, 25);
            this.csv_path.TabIndex = 17;
            this.csv_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_open_CPlan
            // 
            this.btn_open_CPlan.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_CPlan.Location = new System.Drawing.Point(476, 83);
            this.btn_open_CPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_open_CPlan.Name = "btn_open_CPlan";
            this.btn_open_CPlan.Size = new System.Drawing.Size(32, 24);
            this.btn_open_CPlan.TabIndex = 18;
            this.btn_open_CPlan.Text = "...";
            this.btn_open_CPlan.UseVisualStyleBackColor = true;
            this.btn_open_CPlan.Click += new System.EventHandler(this.btn_open_CPlan_Click);
            // 
            // transition_len
            // 
            this.transition_len.Location = new System.Drawing.Point(416, 155);
            this.transition_len.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.transition_len.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.transition_len.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.transition_len.Name = "transition_len";
            this.transition_len.Size = new System.Drawing.Size(62, 25);
            this.transition_len.TabIndex = 20;
            this.transition_len.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10F);
            this.label3.Location = new System.Drawing.Point(325, 159);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 17);
            this.label3.TabIndex = 21;
            this.label3.Text = "过渡距离:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(484, 157);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "m";
            // 
            // lbl_filesInfo
            // 
            this.lbl_filesInfo.AutoSize = true;
            this.lbl_filesInfo.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_filesInfo.Location = new System.Drawing.Point(327, 126);
            this.lbl_filesInfo.Name = "lbl_filesInfo";
            this.lbl_filesInfo.Size = new System.Drawing.Size(0, 15);
            this.lbl_filesInfo.TabIndex = 23;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::shiw_C3D.Properties.Resources.QepFiles;
            this.pictureBox1.Location = new System.Drawing.Point(10, 119);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(301, 229);
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // shiw_settlement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 353);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbl_filesInfo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.transition_len);
            this.Controls.Add(this.btn_open_CPlan);
            this.Controls.Add(this.csv_path);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.cmbox_alignment);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.Label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(535, 400);
            this.MinimumSize = new System.Drawing.Size(535, 400);
            this.Name = "shiw_settlement";
            this.Text = "施工进度采样线";
            this.Load += new System.EventHandler(this.shiw_settlement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_alignment;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox csv_path;
        internal System.Windows.Forms.Button btn_open_CPlan;
        private System.Windows.Forms.NumericUpDown transition_len;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label lbl_filesInfo;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}