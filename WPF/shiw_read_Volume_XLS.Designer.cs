namespace shiw_C3D.WPF
{
    partial class shiw_read_Volume_XLS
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
            this.label5 = new System.Windows.Forms.Label();
            this.txt_CPlan_path = new System.Windows.Forms.TextBox();
            this.btn_open_CPlan = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.rdo_vertical = new System.Windows.Forms.RadioButton();
            this.rdo_horizontal = new System.Windows.Forms.RadioButton();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(467, 149);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(145, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成EXCEL";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(333, 149);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(12, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(178, 24);
            this.label5.TabIndex = 16;
            this.label5.Text = "土方报告EXCEL:";
            // 
            // txt_CPlan_path
            // 
            this.txt_CPlan_path.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_CPlan_path.Location = new System.Drawing.Point(196, 18);
            this.txt_CPlan_path.Name = "txt_CPlan_path";
            this.txt_CPlan_path.Size = new System.Drawing.Size(374, 28);
            this.txt_CPlan_path.TabIndex = 17;
            this.txt_CPlan_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_open_CPlan
            // 
            this.btn_open_CPlan.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_CPlan.Location = new System.Drawing.Point(576, 18);
            this.btn_open_CPlan.Name = "btn_open_CPlan";
            this.btn_open_CPlan.Size = new System.Drawing.Size(36, 29);
            this.btn_open_CPlan.TabIndex = 18;
            this.btn_open_CPlan.Text = "...";
            this.btn_open_CPlan.UseVisualStyleBackColor = true;
            this.btn_open_CPlan.Click += new System.EventHandler(this.btn_open_CPlan_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(521, 18);
            this.label1.TabIndex = 19;
            this.label1.Text = "(1)分析→体积报告(Select Material.xsl)→保存为单个htm格式";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(314, 18);
            this.label2.TabIndex = 20;
            this.label2.Text = "(2)用EXCEL打开并另存为xlsx\\xls格式";
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.rdo_vertical);
            this.GroupBox1.Controls.Add(this.rdo_horizontal);
            this.GroupBox1.Location = new System.Drawing.Point(32, 141);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(228, 45);
            this.GroupBox1.TabIndex = 24;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "桩号输出模式";
            // 
            // rdo_vertical
            // 
            this.rdo_vertical.AutoSize = true;
            this.rdo_vertical.Location = new System.Drawing.Point(120, 18);
            this.rdo_vertical.Name = "rdo_vertical";
            this.rdo_vertical.Size = new System.Drawing.Size(69, 22);
            this.rdo_vertical.TabIndex = 1;
            this.rdo_vertical.Text = "纵向";
            this.rdo_vertical.UseVisualStyleBackColor = true;
            // 
            // rdo_horizontal
            // 
            this.rdo_horizontal.AutoSize = true;
            this.rdo_horizontal.Checked = true;
            this.rdo_horizontal.Location = new System.Drawing.Point(7, 19);
            this.rdo_horizontal.Name = "rdo_horizontal";
            this.rdo_horizontal.Size = new System.Drawing.Size(69, 22);
            this.rdo_horizontal.TabIndex = 0;
            this.rdo_horizontal.TabStop = true;
            this.rdo_horizontal.Text = "横向";
            this.rdo_horizontal.UseVisualStyleBackColor = true;
            // 
            // shiw_read_Volume_XLS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 207);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_open_CPlan);
            this.Controls.Add(this.txt_CPlan_path);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Name = "shiw_read_Volume_XLS";
            this.Text = "土方报告总表EXCEL";
            this.Load += new System.EventHandler(this.shiw_read_Volume_XLS_Load);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox txt_CPlan_path;
        internal System.Windows.Forms.Button btn_open_CPlan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.RadioButton rdo_vertical;
        internal System.Windows.Forms.RadioButton rdo_horizontal;
    }
}