namespace shiw_C3D.WPF
{
    partial class shiw_gen_thalweg1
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
            this.cbx_align = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.unit_swath = new System.Windows.Forms.Label();
            this.unit_gap = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chk_containKPt = new System.Windows.Forms.CheckBox();
            this.cbx_align_Lef = new System.Windows.Forms.ComboBox();
            this.cbx_align_Right = new System.Windows.Forms.ComboBox();
            this.grp_sidelines = new System.Windows.Forms.GroupBox();
            this.chk_rightAlign = new System.Windows.Forms.CheckBox();
            this.chk_leftAlign = new System.Windows.Forms.CheckBox();
            this.unit_extend = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.num_gap = new System.Windows.Forms.NumericUpDown();
            this.num_swath = new System.Windows.Forms.NumericUpDown();
            this.grp_stations = new System.Windows.Forms.GroupBox();
            this.rdo_perpend = new System.Windows.Forms.RadioButton();
            this.rdo_half = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.num_startStation = new System.Windows.Forms.NumericUpDown();
            this.num_endStation = new System.Windows.Forms.NumericUpDown();
            this.unit_startStation = new System.Windows.Forms.Label();
            this.unit_endStation = new System.Windows.Forms.Label();
            this.cmbox_surface = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rdi_elev = new System.Windows.Forms.RadioButton();
            this.lbl_hint1 = new System.Windows.Forms.Label();
            this.lbl_hint2 = new System.Windows.Forms.Label();
            this.num_extend = new System.Windows.Forms.NumericUpDown();
            this.rdi_depth = new System.Windows.Forms.RadioButton();
            this.chk_perpend2side = new System.Windows.Forms.CheckBox();
            this.grp_sidelines.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_gap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_swath)).BeginInit();
            this.grp_stations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_startStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_endStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_extend)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(249, 261);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(92, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(173, 260);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(60, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cbx_align
            // 
            this.cbx_align.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_align.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_align.FormattingEnabled = true;
            this.cbx_align.Location = new System.Drawing.Point(114, 90);
            this.cbx_align.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_align.Name = "cbx_align";
            this.cbx_align.Size = new System.Drawing.Size(227, 25);
            this.cbx_align.TabIndex = 17;
            this.cbx_align.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(21, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 20);
            this.label7.TabIndex = 22;
            this.label7.Text = "路   线:";
            // 
            // unit_swath
            // 
            this.unit_swath.AutoSize = true;
            this.unit_swath.Font = new System.Drawing.Font("宋体", 9F);
            this.unit_swath.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.unit_swath.Location = new System.Drawing.Point(244, 61);
            this.unit_swath.Name = "unit_swath";
            this.unit_swath.Size = new System.Drawing.Size(55, 15);
            this.unit_swath.TabIndex = 30;
            this.unit_swath.Text = "Label5";
            // 
            // unit_gap
            // 
            this.unit_gap.AutoSize = true;
            this.unit_gap.Font = new System.Drawing.Font("宋体", 9F);
            this.unit_gap.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.unit_gap.Location = new System.Drawing.Point(244, 31);
            this.unit_gap.Name = "unit_gap";
            this.unit_gap.Size = new System.Drawing.Size(55, 15);
            this.unit_gap.TabIndex = 29;
            this.unit_gap.Text = "Label4";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 10F);
            this.Label3.Location = new System.Drawing.Point(22, 60);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(85, 17);
            this.Label3.TabIndex = 26;
            this.Label3.Text = "左右范围:";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 10F);
            this.Label1.Location = new System.Drawing.Point(22, 30);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(78, 17);
            this.Label1.TabIndex = 25;
            this.Label1.Text = "间   距:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label4.Location = new System.Drawing.Point(114, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 15);
            this.label4.TabIndex = 36;
            this.label4.Text = "Label4";
            // 
            // chk_containKPt
            // 
            this.chk_containKPt.AutoSize = true;
            this.chk_containKPt.Font = new System.Drawing.Font("宋体", 10F);
            this.chk_containKPt.Location = new System.Drawing.Point(13, 87);
            this.chk_containKPt.Name = "chk_containKPt";
            this.chk_containKPt.Size = new System.Drawing.Size(98, 21);
            this.chk_containKPt.TabIndex = 37;
            this.chk_containKPt.Text = "包含折点";
            this.chk_containKPt.UseVisualStyleBackColor = true;
            this.chk_containKPt.CheckedChanged += new System.EventHandler(this.chk_containKPt_CheckedChanged);
            // 
            // cbx_align_Lef
            // 
            this.cbx_align_Lef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_align_Lef.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_align_Lef.FormattingEnabled = true;
            this.cbx_align_Lef.Location = new System.Drawing.Point(98, 19);
            this.cbx_align_Lef.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_align_Lef.Name = "cbx_align_Lef";
            this.cbx_align_Lef.Size = new System.Drawing.Size(231, 25);
            this.cbx_align_Lef.TabIndex = 38;
            this.cbx_align_Lef.SelectedIndexChanged += new System.EventHandler(this.cbx_align_Lef_SelectedIndexChanged);
            // 
            // cbx_align_Right
            // 
            this.cbx_align_Right.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_align_Right.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_align_Right.FormattingEnabled = true;
            this.cbx_align_Right.Location = new System.Drawing.Point(98, 49);
            this.cbx_align_Right.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_align_Right.Name = "cbx_align_Right";
            this.cbx_align_Right.Size = new System.Drawing.Size(231, 25);
            this.cbx_align_Right.TabIndex = 40;
            // 
            // grp_sidelines
            // 
            this.grp_sidelines.Controls.Add(this.cbx_align_Lef);
            this.grp_sidelines.Controls.Add(this.cbx_align_Right);
            this.grp_sidelines.Controls.Add(this.chk_rightAlign);
            this.grp_sidelines.Controls.Add(this.chk_leftAlign);
            this.grp_sidelines.Font = new System.Drawing.Font("宋体", 12F);
            this.grp_sidelines.Location = new System.Drawing.Point(365, 155);
            this.grp_sidelines.Name = "grp_sidelines";
            this.grp_sidelines.Size = new System.Drawing.Size(338, 87);
            this.grp_sidelines.TabIndex = 42;
            this.grp_sidelines.TabStop = false;
            // 
            // chk_rightAlign
            // 
            this.chk_rightAlign.AutoSize = true;
            this.chk_rightAlign.Checked = true;
            this.chk_rightAlign.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_rightAlign.Font = new System.Drawing.Font("宋体", 10F);
            this.chk_rightAlign.Location = new System.Drawing.Point(6, 51);
            this.chk_rightAlign.Name = "chk_rightAlign";
            this.chk_rightAlign.Size = new System.Drawing.Size(98, 21);
            this.chk_rightAlign.TabIndex = 47;
            this.chk_rightAlign.Text = "右边界：";
            this.chk_rightAlign.UseVisualStyleBackColor = true;
            this.chk_rightAlign.CheckedChanged += new System.EventHandler(this.chk_rightAlign_CheckedChanged);
            // 
            // chk_leftAlign
            // 
            this.chk_leftAlign.AutoSize = true;
            this.chk_leftAlign.Checked = true;
            this.chk_leftAlign.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_leftAlign.Font = new System.Drawing.Font("宋体", 10F);
            this.chk_leftAlign.Location = new System.Drawing.Point(6, 21);
            this.chk_leftAlign.Name = "chk_leftAlign";
            this.chk_leftAlign.Size = new System.Drawing.Size(98, 21);
            this.chk_leftAlign.TabIndex = 46;
            this.chk_leftAlign.Text = "左边界：";
            this.chk_leftAlign.UseVisualStyleBackColor = true;
            this.chk_leftAlign.CheckedChanged += new System.EventHandler(this.chk_leftAlign_CheckedChanged);
            // 
            // unit_extend
            // 
            this.unit_extend.AutoSize = true;
            this.unit_extend.Font = new System.Drawing.Font("宋体", 9F);
            this.unit_extend.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.unit_extend.Location = new System.Drawing.Point(639, 268);
            this.unit_extend.Name = "unit_extend";
            this.unit_extend.Size = new System.Drawing.Size(55, 15);
            this.unit_extend.TabIndex = 40;
            this.unit_extend.Text = "Label4";
            this.unit_extend.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 9F);
            this.label2.Location = new System.Drawing.Point(474, 266);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 15);
            this.label2.TabIndex = 31;
            this.label2.Text = "延长:";
            this.label2.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Label1);
            this.groupBox2.Controls.Add(this.Label3);
            this.groupBox2.Controls.Add(this.num_gap);
            this.groupBox2.Controls.Add(this.num_swath);
            this.groupBox2.Controls.Add(this.unit_gap);
            this.groupBox2.Controls.Add(this.unit_swath);
            this.groupBox2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(12, 154);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(329, 89);
            this.groupBox2.TabIndex = 44;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "断面间距";
            // 
            // num_gap
            // 
            this.num_gap.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiw_thalweg_gap", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_gap.DecimalPlaces = 3;
            this.num_gap.Font = new System.Drawing.Font("宋体", 9F);
            this.num_gap.Location = new System.Drawing.Point(120, 26);
            this.num_gap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_gap.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_gap.Name = "num_gap";
            this.num_gap.Size = new System.Drawing.Size(118, 25);
            this.num_gap.TabIndex = 27;
            this.num_gap.ThousandsSeparator = true;
            this.num_gap.Value = global::shiw_C3D.Properties.Settings.Default.shiw_thalweg_gap;
            // 
            // num_swath
            // 
            this.num_swath.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiw_thalweg_swarth", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_swath.DecimalPlaces = 3;
            this.num_swath.Font = new System.Drawing.Font("宋体", 9F);
            this.num_swath.Location = new System.Drawing.Point(120, 56);
            this.num_swath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_swath.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_swath.Name = "num_swath";
            this.num_swath.Size = new System.Drawing.Size(118, 25);
            this.num_swath.TabIndex = 28;
            this.num_swath.ThousandsSeparator = true;
            this.num_swath.Value = global::shiw_C3D.Properties.Settings.Default.shiw_thalweg_swarth;
            // 
            // grp_stations
            // 
            this.grp_stations.Controls.Add(this.rdo_perpend);
            this.grp_stations.Controls.Add(this.rdo_half);
            this.grp_stations.Controls.Add(this.label6);
            this.grp_stations.Controls.Add(this.label8);
            this.grp_stations.Controls.Add(this.num_startStation);
            this.grp_stations.Controls.Add(this.num_endStation);
            this.grp_stations.Controls.Add(this.chk_containKPt);
            this.grp_stations.Controls.Add(this.unit_startStation);
            this.grp_stations.Controls.Add(this.unit_endStation);
            this.grp_stations.Enabled = false;
            this.grp_stations.Location = new System.Drawing.Point(365, 35);
            this.grp_stations.Name = "grp_stations";
            this.grp_stations.Size = new System.Drawing.Size(338, 124);
            this.grp_stations.TabIndex = 45;
            this.grp_stations.TabStop = false;
            this.grp_stations.Visible = false;
            // 
            // rdo_perpend
            // 
            this.rdo_perpend.AutoSize = true;
            this.rdo_perpend.Location = new System.Drawing.Point(197, 87);
            this.rdo_perpend.Name = "rdo_perpend";
            this.rdo_perpend.Size = new System.Drawing.Size(58, 19);
            this.rdo_perpend.TabIndex = 39;
            this.rdo_perpend.Text = "垂直";
            this.rdo_perpend.UseVisualStyleBackColor = true;
            // 
            // rdo_half
            // 
            this.rdo_half.AutoSize = true;
            this.rdo_half.Checked = true;
            this.rdo_half.Location = new System.Drawing.Point(118, 87);
            this.rdo_half.Name = "rdo_half";
            this.rdo_half.Size = new System.Drawing.Size(73, 19);
            this.rdo_half.TabIndex = 38;
            this.rdo_half.TabStop = true;
            this.rdo_half.Text = "角平分";
            this.rdo_half.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10F);
            this.label6.Location = new System.Drawing.Point(10, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "路线起点:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 10F);
            this.label8.Location = new System.Drawing.Point(10, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 17);
            this.label8.TabIndex = 26;
            this.label8.Text = "路线终点:";
            // 
            // num_startStation
            // 
            this.num_startStation.DecimalPlaces = 3;
            this.num_startStation.Location = new System.Drawing.Point(107, 17);
            this.num_startStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_startStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_startStation.Name = "num_startStation";
            this.num_startStation.Size = new System.Drawing.Size(118, 25);
            this.num_startStation.TabIndex = 27;
            this.num_startStation.ThousandsSeparator = true;
            this.num_startStation.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // num_endStation
            // 
            this.num_endStation.DecimalPlaces = 3;
            this.num_endStation.Location = new System.Drawing.Point(107, 51);
            this.num_endStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_endStation.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_endStation.Name = "num_endStation";
            this.num_endStation.Size = new System.Drawing.Size(118, 25);
            this.num_endStation.TabIndex = 28;
            this.num_endStation.ThousandsSeparator = true;
            this.num_endStation.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // unit_startStation
            // 
            this.unit_startStation.AutoSize = true;
            this.unit_startStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.unit_startStation.Location = new System.Drawing.Point(231, 22);
            this.unit_startStation.Name = "unit_startStation";
            this.unit_startStation.Size = new System.Drawing.Size(55, 15);
            this.unit_startStation.TabIndex = 29;
            this.unit_startStation.Text = "Label4";
            // 
            // unit_endStation
            // 
            this.unit_endStation.AutoSize = true;
            this.unit_endStation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.unit_endStation.Location = new System.Drawing.Point(231, 56);
            this.unit_endStation.Name = "unit_endStation";
            this.unit_endStation.Size = new System.Drawing.Size(55, 15);
            this.unit_endStation.TabIndex = 30;
            this.unit_endStation.Text = "Label5";
            // 
            // cmbox_surface
            // 
            this.cmbox_surface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_surface.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_surface.FormattingEnabled = true;
            this.cmbox_surface.Location = new System.Drawing.Point(114, 20);
            this.cmbox_surface.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbox_surface.Name = "cmbox_surface";
            this.cmbox_surface.Size = new System.Drawing.Size(227, 25);
            this.cmbox_surface.TabIndex = 46;
            this.cmbox_surface.SelectedIndexChanged += new System.EventHandler(this.cmbox_surface_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(21, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 20);
            this.label5.TabIndex = 47;
            this.label5.Text = "地   形:";
            // 
            // rdi_elev
            // 
            this.rdi_elev.AutoSize = true;
            this.rdi_elev.Location = new System.Drawing.Point(211, 50);
            this.rdi_elev.Name = "rdi_elev";
            this.rdi_elev.Size = new System.Drawing.Size(88, 19);
            this.rdi_elev.TabIndex = 49;
            this.rdi_elev.Text = "高程曲面";
            this.rdi_elev.UseVisualStyleBackColor = true;
            // 
            // lbl_hint1
            // 
            this.lbl_hint1.AutoSize = true;
            this.lbl_hint1.Enabled = false;
            this.lbl_hint1.ForeColor = System.Drawing.Color.Red;
            this.lbl_hint1.Location = new System.Drawing.Point(344, 94);
            this.lbl_hint1.Name = "lbl_hint1";
            this.lbl_hint1.Size = new System.Drawing.Size(22, 15);
            this.lbl_hint1.TabIndex = 50;
            this.lbl_hint1.Text = "👉";
            this.lbl_hint1.Visible = false;
            // 
            // lbl_hint2
            // 
            this.lbl_hint2.AutoSize = true;
            this.lbl_hint2.ForeColor = System.Drawing.Color.Red;
            this.lbl_hint2.Location = new System.Drawing.Point(343, 190);
            this.lbl_hint2.Name = "lbl_hint2";
            this.lbl_hint2.Size = new System.Drawing.Size(22, 15);
            this.lbl_hint2.TabIndex = 51;
            this.lbl_hint2.Text = "👉";
            // 
            // num_extend
            // 
            this.num_extend.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::shiw_C3D.Properties.Settings.Default, "shiw_thalweg_border_extension", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.num_extend.DecimalPlaces = 3;
            this.num_extend.Font = new System.Drawing.Font("宋体", 9F);
            this.num_extend.Location = new System.Drawing.Point(535, 262);
            this.num_extend.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.num_extend.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.num_extend.Name = "num_extend";
            this.num_extend.Size = new System.Drawing.Size(100, 25);
            this.num_extend.TabIndex = 40;
            this.num_extend.ThousandsSeparator = true;
            this.num_extend.Value = global::shiw_C3D.Properties.Settings.Default.shiw_thalweg_border_extension;
            this.num_extend.Visible = false;
            // 
            // rdi_depth
            // 
            this.rdi_depth.AutoSize = true;
            this.rdi_depth.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_thalweg_surfaceType_checked;
            this.rdi_depth.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_thalweg_surfaceType_checked", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.rdi_depth.Location = new System.Drawing.Point(117, 50);
            this.rdi_depth.Name = "rdi_depth";
            this.rdi_depth.Size = new System.Drawing.Size(88, 19);
            this.rdi_depth.TabIndex = 48;
            this.rdi_depth.TabStop = true;
            this.rdi_depth.Text = "深度曲面";
            this.rdi_depth.UseVisualStyleBackColor = true;
            // 
            // chk_perpend2side
            // 
            this.chk_perpend2side.AutoSize = true;
            this.chk_perpend2side.Checked = global::shiw_C3D.Properties.Settings.Default.shiw_thalweg_boder_checked;
            this.chk_perpend2side.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::shiw_C3D.Properties.Settings.Default, "shiw_thalweg_boder_checked", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.chk_perpend2side.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold);
            this.chk_perpend2side.Location = new System.Drawing.Point(12, 260);
            this.chk_perpend2side.Name = "chk_perpend2side";
            this.chk_perpend2side.Size = new System.Drawing.Size(115, 24);
            this.chk_perpend2side.TabIndex = 43;
            this.chk_perpend2side.Text = "边界控制";
            this.chk_perpend2side.UseVisualStyleBackColor = true;
            this.chk_perpend2side.CheckedChanged += new System.EventHandler(this.chk_perpend2side_CheckedChanged);
            // 
            // shiw_gen_thalweg1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(712, 303);
            this.Controls.Add(this.lbl_hint2);
            this.Controls.Add(this.lbl_hint1);
            this.Controls.Add(this.rdi_elev);
            this.Controls.Add(this.unit_extend);
            this.Controls.Add(this.num_extend);
            this.Controls.Add(this.rdi_depth);
            this.Controls.Add(this.cmbox_surface);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chk_perpend2side);
            this.Controls.Add(this.grp_stations);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbx_align);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.grp_sidelines);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(2000, 1600);
            this.MinimumSize = new System.Drawing.Size(730, 350);
            this.Name = "shiw_gen_thalweg1";
            this.Text = "深泓线\\滩脊线";
            this.Load += new System.EventHandler(this.shiw_gen_spLines_Load);
            this.grp_sidelines.ResumeLayout(false);
            this.grp_sidelines.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_gap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_swath)).EndInit();
            this.grp_stations.ResumeLayout(false);
            this.grp_stations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_startStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_endStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_extend)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cbx_align;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label unit_swath;
        internal System.Windows.Forms.Label unit_gap;
        internal System.Windows.Forms.NumericUpDown num_swath;
        internal System.Windows.Forms.NumericUpDown num_gap;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chk_containKPt;
        internal System.Windows.Forms.ComboBox cbx_align_Lef;
        internal System.Windows.Forms.ComboBox cbx_align_Right;
        private System.Windows.Forms.GroupBox grp_sidelines;
        private System.Windows.Forms.CheckBox chk_perpend2side;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox grp_stations;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.NumericUpDown num_startStation;
        internal System.Windows.Forms.NumericUpDown num_endStation;
        internal System.Windows.Forms.Label unit_endStation;
        private System.Windows.Forms.RadioButton rdo_perpend;
        private System.Windows.Forms.RadioButton rdo_half;
        private System.Windows.Forms.CheckBox chk_rightAlign;
        private System.Windows.Forms.CheckBox chk_leftAlign;
        internal System.Windows.Forms.Label unit_startStation;
        internal System.Windows.Forms.NumericUpDown num_extend;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label unit_extend;
        internal System.Windows.Forms.ComboBox cmbox_surface;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rdi_elev;
        private System.Windows.Forms.RadioButton rdi_depth;
        internal System.Windows.Forms.Label lbl_hint1;
        internal System.Windows.Forms.Label lbl_hint2;
    }
}