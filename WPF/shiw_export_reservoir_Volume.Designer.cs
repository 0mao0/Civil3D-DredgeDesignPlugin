namespace shiw_C3D.WPF
{
    partial class shiw_export_reservoir_Volume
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
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_info = new System.Windows.Forms.Label();
            this.num_highest = new System.Windows.Forms.NumericUpDown();
            this.num_intvl = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.num_highest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_intvl)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(387, 202);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(118, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "计算";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(289, 202);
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
            this.Label3.Font = new System.Drawing.Font("宋体", 10F);
            this.Label3.Location = new System.Drawing.Point(52, 127);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(85, 17);
            this.Label3.TabIndex = 26;
            this.Label3.Text = "计算间距:";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10F);
            this.Label1.Location = new System.Drawing.Point(52, 87);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(93, 17);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "最高水位：";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(146, 15);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(318, 25);
            this.cmbox_surface.TabIndex = 32;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(51, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "曲   面:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(261, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 18);
            this.label4.TabIndex = 36;
            this.label4.Text = "m";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(261, 126);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(17, 18);
            this.label5.TabIndex = 38;
            this.label5.Text = "m";
            // 
            // lbl_info
            // 
            this.lbl_info.AutoSize = true;
            this.lbl_info.ForeColor = System.Drawing.Color.Red;
            this.lbl_info.Location = new System.Drawing.Point(52, 56);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(55, 15);
            this.lbl_info.TabIndex = 39;
            this.lbl_info.Text = "label6";
            // 
            // num_highest
            // 
            this.num_highest.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwReservoir_highestLevel", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_highest.DecimalPlaces = 3;
            this.num_highest.Location = new System.Drawing.Point(146, 83);
            this.num_highest.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_highest.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_highest.Minimum = new decimal(new int[] {
            1215752191,
            23,
            0,
            -2147483648});
            this.num_highest.Name = "num_highest";
            this.num_highest.Size = new System.Drawing.Size(105, 25);
            this.num_highest.TabIndex = 37;
            this.num_highest.ThousandsSeparator = true;
            this.num_highest.Value = global::shiw_C3D.Properties.Settings.Default.shiwReservoir_highestLevel;
            // 
            // num_intvl
            // 
            this.num_intvl.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwReservoir_intvl", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_intvl.DecimalPlaces = 3;
            this.num_intvl.Location = new System.Drawing.Point(147, 123);
            this.num_intvl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_intvl.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_intvl.Minimum = new decimal(new int[] {
            1410065407,
            2,
            0,
            -2147483648});
            this.num_intvl.Name = "num_intvl";
            this.num_intvl.Size = new System.Drawing.Size(104, 25);
            this.num_intvl.TabIndex = 28;
            this.num_intvl.ThousandsSeparator = true;
            this.num_intvl.Value = global::shiw_C3D.Properties.Settings.Default.shiwReservoir_intvl;
            // 
            // shiw_reservoir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 244);
            this.Controls.Add(this.lbl_info);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.num_highest);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.num_intvl);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(535, 291);
            this.MinimumSize = new System.Drawing.Size(535, 291);
            this.Name = "shiw_reservoir";
            this.Text = "库容计算";
            this.Load += new System.EventHandler(this.shiw_reservoir_Load);
            ((System.ComponentModel.ISupportInitialize)(this.num_highest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_intvl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.NumericUpDown num_intvl;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.NumericUpDown num_highest;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_info;
    }
}