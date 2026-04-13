namespace shiw_C3D.WPF
{
    partial class shiw_export_Alignment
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radio_points = new System.Windows.Forms.RadioButton();
            this.radio_type_points = new System.Windows.Forms.RadioButton();
            this.label_endStation = new System.Windows.Forms.Label();
            this.label_startStation = new System.Windows.Forms.Label();
            this.input_endStation = new System.Windows.Forms.NumericUpDown();
            this.input_startStation = new System.Windows.Forms.NumericUpDown();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.moveIncrements = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label_station_unit = new System.Windows.Forms.Label();
            this.chk_gaps_collecting = new System.Windows.Forms.CheckBox();
            this.input_gap = new System.Windows.Forms.NumericUpDown();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.input_endStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_startStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_gap)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(412, 252);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(92, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成列表";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(302, 252);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(92, 31);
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
            this.cmbox_alignment.Location = new System.Drawing.Point(110, 16);
            this.cmbox_alignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_alignment.Name = "cmbox_alignment";
            this.cmbox_alignment.Size = new System.Drawing.Size(318, 25);
            this.cmbox_alignment.TabIndex = 17;
            this.cmbox_alignment.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(12, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 20);
            this.label7.TabIndex = 22;
            this.label7.Text = "路   线:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton1);
            this.groupBox2.Controls.Add(this.radio_points);
            this.groupBox2.Controls.Add(this.radio_type_points);
            this.groupBox2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(15, 133);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(222, 106);
            this.groupBox2.TabIndex = 31;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "输出格式：";
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(17, 80);
            this.radioButton1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(83, 22);
            this.radioButton1.TabIndex = 23;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "按间隔";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radio_points
            // 
            this.radio_points.AutoSize = true;
            this.radio_points.Checked = true;
            this.radio_points.Location = new System.Drawing.Point(17, 27);
            this.radio_points.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radio_points.Name = "radio_points";
            this.radio_points.Size = new System.Drawing.Size(83, 22);
            this.radio_points.TabIndex = 21;
            this.radio_points.TabStop = true;
            this.radio_points.Text = "特征点";
            this.radio_points.UseVisualStyleBackColor = true;
            // 
            // radio_type_points
            // 
            this.radio_type_points.AutoSize = true;
            this.radio_type_points.Location = new System.Drawing.Point(17, 52);
            this.radio_type_points.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radio_type_points.Name = "radio_type_points";
            this.radio_type_points.Size = new System.Drawing.Size(146, 22);
            this.radio_type_points.TabIndex = 22;
            this.radio_type_points.TabStop = true;
            this.radio_type_points.Text = "按分类+特征点";
            this.radio_type_points.UseVisualStyleBackColor = true;
            // 
            // label_endStation
            // 
            this.label_endStation.AutoSize = true;
            this.label_endStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label_endStation.Location = new System.Drawing.Point(249, 88);
            this.label_endStation.Name = "label_endStation";
            this.label_endStation.Size = new System.Drawing.Size(55, 15);
            this.label_endStation.TabIndex = 30;
            this.label_endStation.Text = "Label5";
            // 
            // label_startStation
            // 
            this.label_startStation.AutoSize = true;
            this.label_startStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label_startStation.Location = new System.Drawing.Point(249, 57);
            this.label_startStation.Name = "label_startStation";
            this.label_startStation.Size = new System.Drawing.Size(55, 15);
            this.label_startStation.TabIndex = 29;
            this.label_startStation.Text = "Label4";
            // 
            // input_endStation
            // 
            this.input_endStation.DecimalPlaces = 3;
            this.input_endStation.Location = new System.Drawing.Point(110, 86);
            this.input_endStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.input_endStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.input_endStation.Name = "input_endStation";
            this.input_endStation.Size = new System.Drawing.Size(133, 25);
            this.input_endStation.TabIndex = 28;
            this.input_endStation.ThousandsSeparator = true;
            // 
            // input_startStation
            // 
            this.input_startStation.DecimalPlaces = 3;
            this.input_startStation.Location = new System.Drawing.Point(110, 52);
            this.input_startStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.input_startStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.input_startStation.Name = "input_startStation";
            this.input_startStation.Size = new System.Drawing.Size(133, 25);
            this.input_startStation.TabIndex = 27;
            this.input_startStation.ThousandsSeparator = true;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.Location = new System.Drawing.Point(12, 89);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(89, 18);
            this.Label3.TabIndex = 26;
            this.Label3.Text = "终点桩号:";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(12, 55);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(89, 18);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "起点桩号:";
            // 
            // moveIncrements
            // 
            this.moveIncrements.Location = new System.Drawing.Point(249, 157);
            this.moveIncrements.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.moveIncrements.Name = "moveIncrements";
            this.moveIncrements.Size = new System.Drawing.Size(256, 25);
            this.moveIncrements.TabIndex = 32;
            this.moveIncrements.Text = "0,0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(246, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "整体偏移量：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.label4.Location = new System.Drawing.Point(349, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 15);
            this.label4.TabIndex = 34;
            this.label4.Text = "格式：x,y,z，英文逗号";
            // 
            // label_station_unit
            // 
            this.label_station_unit.AutoSize = true;
            this.label_station_unit.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label_station_unit.Location = new System.Drawing.Point(434, 211);
            this.label_station_unit.Name = "label_station_unit";
            this.label_station_unit.Size = new System.Drawing.Size(55, 15);
            this.label_station_unit.TabIndex = 37;
            this.label_station_unit.Text = "Label5";
            // 
            // chk_gaps_collecting
            // 
            this.chk_gaps_collecting.AutoSize = true;
            this.chk_gaps_collecting.Checked = true;
            this.chk_gaps_collecting.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_gaps_collecting.Location = new System.Drawing.Point(252, 209);
            this.chk_gaps_collecting.Name = "chk_gaps_collecting";
            this.chk_gaps_collecting.Size = new System.Drawing.Size(104, 19);
            this.chk_gaps_collecting.TabIndex = 38;
            this.chk_gaps_collecting.Text = "桩号采集：";
            this.chk_gaps_collecting.UseVisualStyleBackColor = true;
            // 
            // input_gap
            // 
            this.input_gap.DecimalPlaces = 2;
            this.input_gap.Location = new System.Drawing.Point(352, 206);
            this.input_gap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.input_gap.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.input_gap.Name = "input_gap";
            this.input_gap.Size = new System.Drawing.Size(76, 25);
            this.input_gap.TabIndex = 39;
            this.input_gap.ThousandsSeparator = true;
            this.input_gap.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // shiw_export_Alignment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 294);
            this.Controls.Add(this.input_gap);
            this.Controls.Add(this.chk_gaps_collecting);
            this.Controls.Add(this.label_station_unit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.moveIncrements);
            this.Controls.Add(this.groupBox2);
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
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(535, 341);
            this.MinimumSize = new System.Drawing.Size(535, 341);
            this.Name = "shiw_export_Alignment";
            this.Text = "轴线信息导出";
            this.Load += new System.EventHandler(this.shiw_exportAlignment_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.input_endStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_startStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.input_gap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_alignment;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.RadioButton radio_points;
        internal System.Windows.Forms.RadioButton radio_type_points;
        internal System.Windows.Forms.Label label_endStation;
        internal System.Windows.Forms.Label label_startStation;
        internal System.Windows.Forms.NumericUpDown input_endStation;
        internal System.Windows.Forms.NumericUpDown input_startStation;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.TextBox moveIncrements;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label_station_unit;
        private System.Windows.Forms.CheckBox chk_gaps_collecting;
        internal System.Windows.Forms.NumericUpDown input_gap;
    }
}