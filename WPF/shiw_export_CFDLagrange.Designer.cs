namespace shiw_C3D.WPF
{
    partial class shiw_export_CFDLagrange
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
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.frame_stats = new System.Windows.Forms.Label();
            this.btn_open_CPlan = new System.Windows.Forms.Button();
            this.csv_path = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_createSurface = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cbx_layer = new System.Windows.Forms.ComboBox();
            this.btn_lagPts = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.UIprecision = new System.Windows.Forms.NumericUpDown();
            this.UIfileGapTime = new System.Windows.Forms.NumericUpDown();
            this.UIexpt_time = new System.Windows.Forms.NumericUpDown();
            this.transition_len = new System.Windows.Forms.NumericUpDown();
            this.btn_test = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_tranCoords = new System.Windows.Forms.Button();
            this.btn_dratLags = new System.Windows.Forms.Button();
            this.chk_exprotTrails = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.UIprecision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UIfileGapTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UIexpt_time)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_ok.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ok.Location = new System.Drawing.Point(627, 235);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(150, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成Lagrange场";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(545, 235);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(62, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(6, 232);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(99, 20);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "矩形区域:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(116, 227);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 31);
            this.button1.TabIndex = 18;
            this.button1.Text = "点我单选";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(6, 285);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 20);
            this.label2.TabIndex = 28;
            this.label2.Text = "插值间距:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(231, 286);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 18);
            this.label4.TabIndex = 30;
            this.label4.Text = "m";
            // 
            // frame_stats
            // 
            this.frame_stats.AutoSize = true;
            this.frame_stats.Font = new System.Drawing.Font("宋体", 9F);
            this.frame_stats.Location = new System.Drawing.Point(234, 235);
            this.frame_stats.Name = "frame_stats";
            this.frame_stats.Size = new System.Drawing.Size(237, 15);
            this.frame_stats.TabIndex = 31;
            this.frame_stats.Text = "画个CAD矩形框，快捷命令-\"rect\"";
            // 
            // btn_open_CPlan
            // 
            this.btn_open_CPlan.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_CPlan.Location = new System.Drawing.Point(764, 29);
            this.btn_open_CPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_open_CPlan.Name = "btn_open_CPlan";
            this.btn_open_CPlan.Size = new System.Drawing.Size(32, 24);
            this.btn_open_CPlan.TabIndex = 34;
            this.btn_open_CPlan.Text = "...";
            this.btn_open_CPlan.UseVisualStyleBackColor = true;
            this.btn_open_CPlan.Click += new System.EventHandler(this.btn_open_CPlan_Click);
            // 
            // csv_path
            // 
            this.csv_path.Enabled = false;
            this.csv_path.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.csv_path.Location = new System.Drawing.Point(191, 28);
            this.csv_path.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.csv_path.Name = "csv_path";
            this.csv_path.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.csv_path.Size = new System.Drawing.Size(567, 25);
            this.csv_path.TabIndex = 33;
            this.csv_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.csv_path.TextChanged += new System.EventHandler(this.csv_path_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(16, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 20);
            this.label5.TabIndex = 32;
            this.label5.Text = "欧拉场txt文件夹:";
            // 
            // btn_createSurface
            // 
            this.btn_createSurface.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_createSurface.Location = new System.Drawing.Point(646, 68);
            this.btn_createSurface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_createSurface.Name = "btn_createSurface";
            this.btn_createSurface.Size = new System.Drawing.Size(150, 33);
            this.btn_createSurface.TabIndex = 35;
            this.btn_createSurface.Text = "生成工程区曲面";
            this.btn_createSurface.UseVisualStyleBackColor = true;
            this.btn_createSurface.Click += new System.EventHandler(this.btn_createSurface_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(6, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 36;
            this.label3.Text = "提取层数:";
            // 
            // cbx_layer
            // 
            this.cbx_layer.DisplayMember = "1";
            this.cbx_layer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_layer.FormattingEnabled = true;
            this.cbx_layer.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cbx_layer.Location = new System.Drawing.Point(119, 113);
            this.cbx_layer.Name = "cbx_layer";
            this.cbx_layer.Size = new System.Drawing.Size(69, 23);
            this.cbx_layer.TabIndex = 37;
            this.cbx_layer.ValueMember = "1";
            this.cbx_layer.SelectedIndexChanged += new System.EventHandler(this.cbx_layer_SelectedIndexChanged);
            // 
            // btn_lagPts
            // 
            this.btn_lagPts.Location = new System.Drawing.Point(517, 302);
            this.btn_lagPts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_lagPts.Name = "btn_lagPts";
            this.btn_lagPts.Size = new System.Drawing.Size(80, 34);
            this.btn_lagPts.TabIndex = 39;
            this.btn_lagPts.Text = "导底图";
            this.btn_lagPts.UseVisualStyleBackColor = true;
            this.btn_lagPts.Click += new System.EventHandler(this.btn_exportCADEarth_Map_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(194, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(17, 18);
            this.label6.TabIndex = 42;
            this.label6.Text = "s";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F);
            this.label7.Location = new System.Drawing.Point(6, 75);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 20);
            this.label7.TabIndex = 40;
            this.label7.Text = "导出时长:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 9F);
            this.label8.Location = new System.Drawing.Point(258, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(271, 15);
            this.label8.TabIndex = 43;
            this.label8.Text = "建议20s以内，后期可通过视频软件配速";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 12F);
            this.label9.Location = new System.Drawing.Point(6, 39);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(99, 20);
            this.label9.TabIndex = 44;
            this.label9.Text = "文件间隔:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(195, 40);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 18);
            this.label10.TabIndex = 46;
            this.label10.Text = "min";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 9F);
            this.label11.Location = new System.Drawing.Point(258, 42);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(247, 15);
            this.label11.TabIndex = 47;
            this.label11.Text = "原始文件的时间间隔，越小越越精确";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.Location = new System.Drawing.Point(6, 150);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 20);
            this.label12.TabIndex = 48;
            this.label12.Text = "插值精度:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 9F);
            this.label13.Location = new System.Drawing.Point(258, 153);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(271, 15);
            this.label13.TabIndex = 50;
            this.label13.Text = "建议2-4，越高轨迹越平滑，但导出越慢";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("宋体", 9F);
            this.label14.Location = new System.Drawing.Point(258, 117);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(127, 15);
            this.label14.TabIndex = 51;
            this.label14.Text = "每次只能提取一层";
            // 
            // UIprecision
            // 
            this.UIprecision.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwCFD_precision", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.UIprecision.Location = new System.Drawing.Point(119, 148);
            this.UIprecision.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UIprecision.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.UIprecision.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.UIprecision.Name = "UIprecision";
            this.UIprecision.Size = new System.Drawing.Size(69, 25);
            this.UIprecision.TabIndex = 52;
            this.UIprecision.ThousandsSeparator = true;
            this.UIprecision.Value = global::shiw_C3D.Properties.Settings.Default.shiwCFD_precision;
            this.UIprecision.ValueChanged += new System.EventHandler(this.UIprecision_ValueChanged);
            // 
            // UIfileGapTime
            // 
            this.UIfileGapTime.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwCFD_timeInterval", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.UIfileGapTime.Location = new System.Drawing.Point(119, 37);
            this.UIfileGapTime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UIfileGapTime.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.UIfileGapTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.UIfileGapTime.Name = "UIfileGapTime";
            this.UIfileGapTime.Size = new System.Drawing.Size(69, 25);
            this.UIfileGapTime.TabIndex = 45;
            this.UIfileGapTime.ThousandsSeparator = true;
            this.UIfileGapTime.Value = global::shiw_C3D.Properties.Settings.Default.shiwCFD_timeInterval;
            this.UIfileGapTime.ValueChanged += new System.EventHandler(this.UIfileGapTime_ValueChanged);
            // 
            // UIexpt_time
            // 
            this.UIexpt_time.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwCFD_timeLength", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.UIexpt_time.Location = new System.Drawing.Point(119, 73);
            this.UIexpt_time.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UIexpt_time.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.UIexpt_time.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.UIexpt_time.Name = "UIexpt_time";
            this.UIexpt_time.Size = new System.Drawing.Size(69, 25);
            this.UIexpt_time.TabIndex = 41;
            this.UIexpt_time.ThousandsSeparator = true;
            this.UIexpt_time.Value = global::shiw_C3D.Properties.Settings.Default.shiwCFD_timeLength;
            this.UIexpt_time.ValueChanged += new System.EventHandler(this.UIexpt_time_ValueChanged);
            // 
            // transition_len
            // 
            this.transition_len.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiwCFD_pointGap", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.transition_len.DecimalPlaces = 2;
            this.transition_len.Location = new System.Drawing.Point(116, 283);
            this.transition_len.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.transition_len.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.transition_len.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.transition_len.Name = "transition_len";
            this.transition_len.Size = new System.Drawing.Size(96, 25);
            this.transition_len.TabIndex = 29;
            this.transition_len.ThousandsSeparator = true;
            this.transition_len.Value = global::shiw_C3D.Properties.Settings.Default.shiwCFD_pointGap;
            // 
            // btn_test
            // 
            this.btn_test.Location = new System.Drawing.Point(261, 277);
            this.btn_test.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(85, 37);
            this.btn_test.TabIndex = 53;
            this.btn_test.Text = "打点测试";
            this.btn_test.UseVisualStyleBackColor = true;
            this.btn_test.Click += new System.EventHandler(this.btn_test_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_tranCoords);
            this.groupBox1.Controls.Add(this.btn_dratLags);
            this.groupBox1.Controls.Add(this.chk_exprotTrails);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.btn_test);
            this.groupBox1.Controls.Add(this.Label1);
            this.groupBox1.Controls.Add(this.UIprecision);
            this.groupBox1.Controls.Add(this.btn_cancel);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.btn_ok);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.transition_len);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.UIfileGapTime);
            this.groupBox1.Controls.Add(this.frame_stats);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cbx_layer);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.btn_lagPts);
            this.groupBox1.Controls.Add(this.UIexpt_time);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(12, 103);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(784, 352);
            this.groupBox1.TabIndex = 54;
            this.groupBox1.TabStop = false;
            // 
            // btn_tranCoords
            // 
            this.btn_tranCoords.Location = new System.Drawing.Point(689, 302);
            this.btn_tranCoords.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_tranCoords.Name = "btn_tranCoords";
            this.btn_tranCoords.Size = new System.Drawing.Size(80, 34);
            this.btn_tranCoords.TabIndex = 56;
            this.btn_tranCoords.Text = "转坐标";
            this.btn_tranCoords.UseVisualStyleBackColor = true;
            this.btn_tranCoords.Click += new System.EventHandler(this.btn_tranCoords_Click);
            // 
            // btn_dratLags
            // 
            this.btn_dratLags.Location = new System.Drawing.Point(603, 302);
            this.btn_dratLags.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_dratLags.Name = "btn_dratLags";
            this.btn_dratLags.Size = new System.Drawing.Size(80, 34);
            this.btn_dratLags.TabIndex = 55;
            this.btn_dratLags.Text = "画轨迹";
            this.btn_dratLags.UseVisualStyleBackColor = true;
            this.btn_dratLags.Click += new System.EventHandler(this.btn_dratLags_Click);
            // 
            // chk_exprotTrails
            // 
            this.chk_exprotTrails.AutoSize = true;
            this.chk_exprotTrails.Location = new System.Drawing.Point(6, 326);
            this.chk_exprotTrails.Name = "chk_exprotTrails";
            this.chk_exprotTrails.Size = new System.Drawing.Size(218, 19);
            this.chk_exprotTrails.TabIndex = 54;
            this.chk_exprotTrails.Text = "在CAD中显示轨迹（较耗时）";
            this.chk_exprotTrails.UseVisualStyleBackColor = true;
            // 
            // shiw_export_CFDLagrange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 467);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_createSurface);
            this.Controls.Add(this.btn_open_CPlan);
            this.Controls.Add(this.csv_path);
            this.Controls.Add(this.label5);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(826, 880);
            this.MinimumSize = new System.Drawing.Size(826, 154);
            this.Name = "shiw_export_CFDLagrange";
            this.Text = "欧拉场转换为拉格朗日粒子场";
            this.Load += new System.EventHandler(this.shiw_exportCFDLagrange_Load);
            ((System.ComponentModel.ISupportInitialize)(this.UIprecision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UIfileGapTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UIexpt_time)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.transition_len)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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


        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button button1;
        internal System.Windows.Forms.NumericUpDown transition_len;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label frame_stats;
        internal System.Windows.Forms.Button btn_open_CPlan;
        internal System.Windows.Forms.TextBox csv_path;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Button btn_createSurface;
        internal System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbx_layer;
        internal System.Windows.Forms.Button btn_lagPts;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.NumericUpDown UIexpt_time;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.NumericUpDown UIfileGapTime;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.Label label14;
        internal System.Windows.Forms.NumericUpDown UIprecision;
        internal System.Windows.Forms.Button btn_test;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chk_exprotTrails;
        internal System.Windows.Forms.Button btn_dratLags;
        internal System.Windows.Forms.Button btn_tranCoords;
    }
}