namespace shiw_C3D.WPF
{
    partial class shiw_draw_hatch_CutArea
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
            this.btn_sample_select = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.lbl_rst = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_ok2 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_sample_select
            // 
            this.btn_sample_select.Location = new System.Drawing.Point(145, 97);
            this.btn_sample_select.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_sample_select.Name = "btn_sample_select";
            this.btn_sample_select.Size = new System.Drawing.Size(48, 31);
            this.btn_sample_select.TabIndex = 13;
            this.btn_sample_select.Text = "...";
            this.btn_sample_select.UseVisualStyleBackColor = true;
            this.btn_sample_select.Click += new System.EventHandler(this.sample_select_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(261, 202);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(92, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // lbl_rst
            // 
            this.lbl_rst.AutoSize = true;
            this.lbl_rst.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_rst.ForeColor = System.Drawing.Color.Gray;
            this.lbl_rst.Location = new System.Drawing.Point(204, 105);
            this.lbl_rst.Name = "lbl_rst";
            this.lbl_rst.Size = new System.Drawing.Size(232, 15);
            this.lbl_rst.TabIndex = 26;
            this.lbl_rst.Text = "仅支持“二维实体”（默认）样式";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10F);
            this.Label1.Location = new System.Drawing.Point(12, 103);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(127, 17);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "高程色块取样：";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(134, 170);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(354, 25);
            this.cmbox_surface.TabIndex = 32;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(43, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "体积曲面:";
            // 
            // btn_ok2
            // 
            this.btn_ok2.Location = new System.Drawing.Point(368, 199);
            this.btn_ok2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok2.Name = "btn_ok2";
            this.btn_ok2.Size = new System.Drawing.Size(120, 36);
            this.btn_ok2.TabIndex = 35;
            this.btn_ok2.Text = "生成";
            this.btn_ok2.UseVisualStyleBackColor = true;
            this.btn_ok2.Click += new System.EventHandler(this.btn_ok2_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10F);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(29, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(391, 51);
            this.label4.TabIndex = 33;
            this.label4.Text = "前置步骤：\r\n（1）体积曲面→曲面特性→高程分析→设置挖填\r\n（2）体积曲面→从曲面提取对象→只勾选“高程”";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(430, 133);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 36;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // shiw_draw_hatch_CutArea
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 244);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_ok2);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_rst);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.btn_sample_select);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(535, 291);
            this.MinimumSize = new System.Drawing.Size(535, 291);
            this.Name = "shiw_draw_hatch_CutArea";
            this.Text = "体积曲面指定区域打阴影";
            this.Load += new System.EventHandler(this.shiw_draw_hatch_CutArea_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_sample_select;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label lbl_rst;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Button btn_ok2;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
    }
}