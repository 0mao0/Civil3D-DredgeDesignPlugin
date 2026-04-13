namespace shiw_C3D.WPF
{
    partial class shiw_goto_DregeAssembly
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
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbox_assemblyType = new System.Windows.Forms.ComboBox();
            this.cbx_codeStyle = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(353, 111);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(101, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "摆放装配";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(266, 111);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(70, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(45, 30);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(59, 20);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "类型:";
            // 
            // cmbox_assemblyType
            // 
            this.cmbox_assemblyType.DataBindings.Add(new System.Windows.Forms.Binding("TabIndex", global::shiw_C3D.Properties.Settings.Default, "installFrames_index", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.cmbox_assemblyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_assemblyType.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_assemblyType.FormattingEnabled = true;
            this.cmbox_assemblyType.Location = new System.Drawing.Point(127, 25);
            this.cmbox_assemblyType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_assemblyType.Name = "cmbox_assemblyType";
            this.cmbox_assemblyType.Size = new System.Drawing.Size(327, 25);
            this.cmbox_assemblyType.TabIndex = global::shiw_C3D.Properties.Settings.Default.installFrames_index;
            this.cmbox_assemblyType.SelectedIndexChanged += new System.EventHandler(this.cmbox_assemblyType_SelectedIndexChanged);
            // 
            // cbx_codeStyle
            // 
            this.cbx_codeStyle.DataBindings.Add(new System.Windows.Forms.Binding("TabIndex", global::shiw_C3D.Properties.Settings.Default, "installFrames_index", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.cbx_codeStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_codeStyle.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_codeStyle.FormattingEnabled = true;
            this.cbx_codeStyle.Location = new System.Drawing.Point(127, 65);
            this.cbx_codeStyle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_codeStyle.Name = "cbx_codeStyle";
            this.cbx_codeStyle.Size = new System.Drawing.Size(327, 25);
            this.cbx_codeStyle.TabIndex = global::shiw_C3D.Properties.Settings.Default.installFrames_index;
            this.cbx_codeStyle.SelectedIndexChanged += new System.EventHandler(this.cbx_codeStyle_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(11, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "代码样式集：";
            // 
            // shiw_goto_DregeAssembly
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 153);
            this.Controls.Add(this.cbx_codeStyle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.cmbox_assemblyType);
            this.Controls.Add(this.Label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(500, 200);
            this.MinimumSize = new System.Drawing.Size(500, 200);
            this.Name = "shiw_goto_DregeAssembly";
            this.Text = "疏浚BIM设计";
            this.Load += new System.EventHandler(this.shiw_goto_DregeAssembly_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_assemblyType;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cbx_codeStyle;
        internal System.Windows.Forms.Label label2;
    }
}