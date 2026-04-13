namespace shiw_C3D.WPF
{
    partial class shiw_read_CPlan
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
            this.txt_alignment = new System.Windows.Forms.TextBox();
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.cmbox_baseline = new System.Windows.Forms.ComboBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.cmbox_corridor = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_CPlan_path = new System.Windows.Forms.TextBox();
            this.btn_open_CPlan = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_alignment
            // 
            this.txt_alignment.Enabled = false;
            this.txt_alignment.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_alignment.Location = new System.Drawing.Point(185, 90);
            this.txt_alignment.Name = "txt_alignment";
            this.txt_alignment.Size = new System.Drawing.Size(340, 28);
            this.txt_alignment.TabIndex = 15;
            this.txt_alignment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_alignment.TextChanged += new System.EventHandler(this.txt_alignment_TextChanged);
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(387, 220);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(145, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成采样线";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(277, 220);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cmbox_baseline
            // 
            this.cmbox_baseline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_baseline.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_baseline.FormattingEnabled = true;
            this.cmbox_baseline.Location = new System.Drawing.Point(185, 49);
            this.cmbox_baseline.Name = "cmbox_baseline";
            this.cmbox_baseline.Size = new System.Drawing.Size(340, 29);
            this.cmbox_baseline.TabIndex = 7;
            this.cmbox_baseline.SelectedIndexChanged += new System.EventHandler(this.cmbox_baseline_SelectedIndexChanged);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.Location = new System.Drawing.Point(76, 51);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(94, 24);
            this.Label4.TabIndex = 10;
            this.Label4.Text = "骨架线:";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.Location = new System.Drawing.Point(100, 90);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(70, 24);
            this.Label2.TabIndex = 11;
            this.Label2.Text = "路线:";
            // 
            // cmbox_corridor
            // 
            this.cmbox_corridor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_corridor.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_corridor.FormattingEnabled = true;
            this.cmbox_corridor.Location = new System.Drawing.Point(185, 10);
            this.cmbox_corridor.Name = "cmbox_corridor";
            this.cmbox_corridor.Size = new System.Drawing.Size(340, 29);
            this.cmbox_corridor.TabIndex = 8;
            this.cmbox_corridor.SelectedIndexChanged += new System.EventHandler(this.cmbox_corridor_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(52, 10);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(118, 24);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "道路模型:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(28, 132);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(142, 24);
            this.label5.TabIndex = 16;
            this.label5.Text = "施工进度表:";
            // 
            // txt_CPlan_path
            // 
            this.txt_CPlan_path.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_CPlan_path.Location = new System.Drawing.Point(185, 132);
            this.txt_CPlan_path.Name = "txt_CPlan_path";
            this.txt_CPlan_path.Size = new System.Drawing.Size(314, 28);
            this.txt_CPlan_path.TabIndex = 17;
            this.txt_CPlan_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_open_CPlan
            // 
            this.btn_open_CPlan.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_CPlan.Location = new System.Drawing.Point(505, 132);
            this.btn_open_CPlan.Name = "btn_open_CPlan";
            this.btn_open_CPlan.Size = new System.Drawing.Size(36, 29);
            this.btn_open_CPlan.TabIndex = 18;
            this.btn_open_CPlan.Text = "...";
            this.btn_open_CPlan.UseVisualStyleBackColor = true;
            this.btn_open_CPlan.Click += new System.EventHandler(this.btn_open_CPlan_Click);
            // 
            // shiw_read_CPlan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 269);
            this.Controls.Add(this.btn_open_CPlan);
            this.Controls.Add(this.txt_CPlan_path);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_alignment);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.cmbox_baseline);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.cmbox_corridor);
            this.Controls.Add(this.Label1);
            this.Name = "shiw_read_CPlan";
            this.Text = "施工进度采样线";
            this.Load += new System.EventHandler(this.shiw_read_CPlan_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.TextBox txt_alignment;
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_baseline;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.ComboBox cmbox_corridor;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox txt_CPlan_path;
        internal System.Windows.Forms.Button btn_open_CPlan;
    }
}