namespace shiw_C3D.WPF
{
    partial class shiw_export_TIN_Info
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
            this.z_amplify = new System.Windows.Forms.NumericUpDown();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.moveIncrements = new System.Windows.Forms.TextBox();
            this.btn_ok2 = new System.Windows.Forms.Button();
            this.btn_ok3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.z_amplify)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(211, 158);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(147, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成（仅坐标）";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(48, 172);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(92, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // z_amplify
            // 
            this.z_amplify.DecimalPlaces = 2;
            this.z_amplify.Location = new System.Drawing.Point(188, 102);
            this.z_amplify.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.z_amplify.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.z_amplify.Name = "z_amplify";
            this.z_amplify.Size = new System.Drawing.Size(181, 25);
            this.z_amplify.TabIndex = 28;
            this.z_amplify.ThousandsSeparator = true;
            this.z_amplify.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.Location = new System.Drawing.Point(52, 102);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(125, 18);
            this.Label3.TabIndex = 26;
            this.Label3.Text = "纵向放大系数:";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(52, 66);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(116, 18);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "整体偏移量：";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(149, 10);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(318, 25);
            this.cmbox_surface.TabIndex = 32;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(51, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 33;
            this.label2.Text = "曲   面:";
            // 
            // moveIncrements
            // 
            this.moveIncrements.Location = new System.Drawing.Point(166, 66);
            this.moveIncrements.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.moveIncrements.Name = "moveIncrements";
            this.moveIncrements.Size = new System.Drawing.Size(203, 25);
            this.moveIncrements.TabIndex = 34;
            this.moveIncrements.Text = "0,0";
            // 
            // btn_ok2
            // 
            this.btn_ok2.Location = new System.Drawing.Point(211, 193);
            this.btn_ok2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok2.Name = "btn_ok2";
            this.btn_ok2.Size = new System.Drawing.Size(147, 40);
            this.btn_ok2.TabIndex = 35;
            this.btn_ok2.Text = "生成（坐标+连线）";
            this.btn_ok2.UseVisualStyleBackColor = true;
            this.btn_ok2.Click += new System.EventHandler(this.btn_ok2_Click_1);
            // 
            // btn_ok3
            // 
            this.btn_ok3.Location = new System.Drawing.Point(380, 172);
            this.btn_ok3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok3.Name = "btn_ok3";
            this.btn_ok3.Size = new System.Drawing.Size(125, 31);
            this.btn_ok3.TabIndex = 36;
            this.btn_ok3.Text = "生成（三角网）";
            this.btn_ok3.UseVisualStyleBackColor = true;
            this.btn_ok3.Click += new System.EventHandler(this.btn_ok3_Click);
            // 
            // shiw_export_TIN_Info
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 244);
            this.Controls.Add(this.btn_ok3);
            this.Controls.Add(this.btn_ok2);
            this.Controls.Add(this.moveIncrements);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.z_amplify);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(535, 291);
            this.MinimumSize = new System.Drawing.Size(535, 291);
            this.Name = "shiw_export_TIN_Info";
            this.Text = "曲面三角网信息导出";
            this.Load += new System.EventHandler(this.shiw_exportTINsuface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.z_amplify)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.NumericUpDown z_amplify;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox moveIncrements;
        internal System.Windows.Forms.Button btn_ok2;
        internal System.Windows.Forms.Button btn_ok3;
    }
}