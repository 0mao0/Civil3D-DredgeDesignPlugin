namespace shiw_C3D.WPF
{
    partial class shiw_export_AverageSurface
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
            this.label7 = new System.Windows.Forms.Label();
            this.label_endStation = new System.Windows.Forms.Label();
            this.label_startStation = new System.Windows.Forms.Label();
            this.input_endStation = new System.Windows.Forms.NumericUpDown();
            this.input_startStation = new System.Windows.Forms.NumericUpDown();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.input_endStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_startStation)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(454, 218);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(103, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(327, 218);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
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
            this.cmbox_alignment.Location = new System.Drawing.Point(168, 49);
            this.cmbox_alignment.Name = "cmbox_alignment";
            this.cmbox_alignment.Size = new System.Drawing.Size(357, 29);
            this.cmbox_alignment.TabIndex = 17;
            this.cmbox_alignment.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(57, 54);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 24);
            this.label7.TabIndex = 22;
            this.label7.Text = "路   线:";
            // 
            // label_endStation
            // 
            this.label_endStation.AutoSize = true;
            this.label_endStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label_endStation.Location = new System.Drawing.Point(324, 135);
            this.label_endStation.Name = "label_endStation";
            this.label_endStation.Size = new System.Drawing.Size(62, 18);
            this.label_endStation.TabIndex = 30;
            this.label_endStation.Text = "Label5";
            // 
            // label_startStation
            // 
            this.label_startStation.AutoSize = true;
            this.label_startStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label_startStation.Location = new System.Drawing.Point(324, 98);
            this.label_startStation.Name = "label_startStation";
            this.label_startStation.Size = new System.Drawing.Size(62, 18);
            this.label_startStation.TabIndex = 29;
            this.label_startStation.Text = "Label4";
            // 
            // input_endStation
            // 
            this.input_endStation.DecimalPlaces = 3;
            this.input_endStation.Location = new System.Drawing.Point(168, 133);
            this.input_endStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.input_endStation.Name = "input_endStation";
            this.input_endStation.Size = new System.Drawing.Size(150, 28);
            this.input_endStation.TabIndex = 28;
            this.input_endStation.ThousandsSeparator = true;
            // 
            // input_startStation
            // 
            this.input_startStation.DecimalPlaces = 3;
            this.input_startStation.Location = new System.Drawing.Point(168, 92);
            this.input_startStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.input_startStation.Name = "input_startStation";
            this.input_startStation.Size = new System.Drawing.Size(150, 28);
            this.input_startStation.TabIndex = 27;
            this.input_startStation.ThousandsSeparator = true;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.Location = new System.Drawing.Point(57, 136);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(105, 21);
            this.Label3.TabIndex = 26;
            this.Label3.Text = "终点桩号:";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(57, 95);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(105, 21);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "起点桩号:";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(168, 12);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(357, 29);
            this.cmbox_surface.TabIndex = 32;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(57, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 24);
            this.label2.TabIndex = 33;
            this.label2.Text = "曲   面:";
            // 
            // shiw_exportAverageSurface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(578, 285);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_endStation);
            this.Controls.Add(this.label_startStation);
            this.Controls.Add(this.input_endStation);
            this.Controls.Add(this.input_startStation);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.cmbox_alignment);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.MaximumSize = new System.Drawing.Size(600, 340);
            this.MinimumSize = new System.Drawing.Size(600, 340);
            this.Name = "shiw_exportAverageSurface";
            this.Text = "轴线信息导出";
            this.Load += new System.EventHandler(this.shiw_exportAverageSurface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.input_endStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_startStation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_alignment;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label_endStation;
        internal System.Windows.Forms.Label label_startStation;
        internal System.Windows.Forms.NumericUpDown input_endStation;
        internal System.Windows.Forms.NumericUpDown input_startStation;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label2;
    }
}