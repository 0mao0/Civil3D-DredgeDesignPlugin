namespace shiw_C3D.WPF
{
    partial class shiw_export_SectionView_JPG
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
            this.cmbox_matLists = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbox_saplineGroup = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.rdo_section = new System.Windows.Forms.RadioButton();
            this.rdo_structure = new System.Windows.Forms.RadioButton();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(321, 130);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(142, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成BIM断面图组";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(265, 130);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(51, 31);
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
            this.cmbox_alignment.Location = new System.Drawing.Point(146, 8);
            this.cmbox_alignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_alignment.Name = "cmbox_alignment";
            this.cmbox_alignment.Size = new System.Drawing.Size(318, 25);
            this.cmbox_alignment.TabIndex = 17;
            this.cmbox_alignment.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // cmbox_matLists
            // 
            this.cmbox_matLists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_matLists.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_matLists.FormattingEnabled = true;
            this.cmbox_matLists.Location = new System.Drawing.Point(146, 76);
            this.cmbox_matLists.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_matLists.Name = "cmbox_matLists";
            this.cmbox_matLists.Size = new System.Drawing.Size(318, 25);
            this.cmbox_matLists.TabIndex = 18;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(36, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 20);
            this.label5.TabIndex = 20;
            this.label5.Text = "材质编组:";
            // 
            // cmbox_saplineGroup
            // 
            this.cmbox_saplineGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_saplineGroup.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_saplineGroup.FormattingEnabled = true;
            this.cmbox_saplineGroup.Location = new System.Drawing.Point(146, 42);
            this.cmbox_saplineGroup.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_saplineGroup.Name = "cmbox_saplineGroup";
            this.cmbox_saplineGroup.Size = new System.Drawing.Size(318, 25);
            this.cmbox_saplineGroup.TabIndex = 19;
            this.cmbox_saplineGroup.SelectedIndexChanged += new System.EventHandler(this.cmbox_saplineGroup_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(14, 42);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 21;
            this.label6.Text = "采样线编组:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(78, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 20);
            this.label7.TabIndex = 22;
            this.label7.Text = "路线:";
            // 
            // rdo_section
            // 
            this.rdo_section.AutoSize = true;
            this.rdo_section.Checked = true;
            this.rdo_section.Location = new System.Drawing.Point(6, 16);
            this.rdo_section.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_section.Name = "rdo_section";
            this.rdo_section.Size = new System.Drawing.Size(73, 19);
            this.rdo_section.TabIndex = 0;
            this.rdo_section.TabStop = true;
            this.rdo_section.Text = "按断面";
            this.rdo_section.UseVisualStyleBackColor = true;
            // 
            // rdo_structure
            // 
            this.rdo_structure.AutoSize = true;
            this.rdo_structure.Location = new System.Drawing.Point(107, 15);
            this.rdo_structure.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_structure.Name = "rdo_structure";
            this.rdo_structure.Size = new System.Drawing.Size(73, 19);
            this.rdo_structure.TabIndex = 1;
            this.rdo_structure.Text = "按构件";
            this.rdo_structure.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.rdo_structure);
            this.GroupBox1.Controls.Add(this.rdo_section);
            this.GroupBox1.Location = new System.Drawing.Point(18, 123);
            this.GroupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GroupBox1.Size = new System.Drawing.Size(203, 37);
            this.GroupBox1.TabIndex = 23;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "输出模式";
            // 
            // shiw_export_SectionView_JPG
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 177);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.cmbox_alignment);
            this.Controls.Add(this.cmbox_matLists);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbox_saplineGroup);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(500, 224);
            this.MinimumSize = new System.Drawing.Size(500, 224);
            this.Name = "shiw_export_SectionView_JPG";
            this.Text = "横断面图截图JPG";
            this.Load += new System.EventHandler(this.shiw_export_SectionView_JPG_Load);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_alignment;
        internal System.Windows.Forms.ComboBox cmbox_matLists;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.ComboBox cmbox_saplineGroup;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.RadioButton rdo_section;
        internal System.Windows.Forms.RadioButton rdo_structure;
        internal System.Windows.Forms.GroupBox GroupBox1;
    }
}