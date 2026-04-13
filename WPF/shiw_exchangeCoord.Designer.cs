namespace shiw_C3D.WPF
{
    partial class shiw_exchangeCoord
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
            this.cbx_targetCoords = new System.Windows.Forms.ComboBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.cbx_originCoords = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.filepath = new System.Windows.Forms.TextBox();
            this.btn_open_CPlan = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.num_centerLat = new System.Windows.Forms.NumericUpDown();
            this.num_centerLon = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cbx_originProjection = new System.Windows.Forms.ComboBox();
            this.cbx_targetProjection = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbx_sourceType = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label16 = new System.Windows.Forms.Label();
            this.num_factor = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.num_northing = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.num_easting = new System.Windows.Forms.NumericUpDown();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_centerLat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_centerLon)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_factor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_northing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_easting)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.Coral;
            this.btn_ok.Location = new System.Drawing.Point(617, 481);
            this.btn_ok.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(84, 31);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "转换";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(707, 481);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(65, 31);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cbx_targetCoords
            // 
            this.cbx_targetCoords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_targetCoords.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_targetCoords.FormattingEnabled = true;
            this.cbx_targetCoords.Items.AddRange(new object[] {
            "wgs84-墨卡托"});
            this.cbx_targetCoords.Location = new System.Drawing.Point(95, 38);
            this.cbx_targetCoords.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_targetCoords.Name = "cbx_targetCoords";
            this.cbx_targetCoords.Size = new System.Drawing.Size(259, 25);
            this.cbx_targetCoords.TabIndex = 7;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.Location = new System.Drawing.Point(10, 40);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(79, 20);
            this.Label2.TabIndex = 11;
            this.Label2.Text = "坐标系:";
            // 
            // cbx_originCoords
            // 
            this.cbx_originCoords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_originCoords.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_originCoords.FormattingEnabled = true;
            this.cbx_originCoords.Location = new System.Drawing.Point(91, 36);
            this.cbx_originCoords.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_originCoords.Name = "cbx_originCoords";
            this.cbx_originCoords.Size = new System.Drawing.Size(273, 25);
            this.cbx_originCoords.TabIndex = 8;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(9, 38);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(79, 20);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "坐标系:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(32, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "源文件夹:";
            // 
            // filepath
            // 
            this.filepath.Enabled = false;
            this.filepath.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.filepath.Location = new System.Drawing.Point(137, 58);
            this.filepath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.filepath.Name = "filepath";
            this.filepath.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.filepath.Size = new System.Drawing.Size(580, 25);
            this.filepath.TabIndex = 17;
            this.filepath.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_open_CPlan
            // 
            this.btn_open_CPlan.Font = new System.Drawing.Font("宋体", 7F);
            this.btn_open_CPlan.Location = new System.Drawing.Point(723, 58);
            this.btn_open_CPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_open_CPlan.Name = "btn_open_CPlan";
            this.btn_open_CPlan.Size = new System.Drawing.Size(32, 24);
            this.btn_open_CPlan.TabIndex = 18;
            this.btn_open_CPlan.Text = "...";
            this.btn_open_CPlan.UseVisualStyleBackColor = true;
            this.btn_open_CPlan.Click += new System.EventHandler(this.btn_open_CPlan_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(373, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 15);
            this.label3.TabIndex = 19;
            this.label3.Text = "暂仅支持Lagrange-byPts文件";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10F);
            this.label4.ForeColor = System.Drawing.Color.DarkGray;
            this.label4.Location = new System.Drawing.Point(13, 250);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 17);
            this.label4.TabIndex = 22;
            this.label4.Text = "中心点纬度:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10F);
            this.label6.ForeColor = System.Drawing.Color.DarkGray;
            this.label6.Location = new System.Drawing.Point(13, 210);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 17);
            this.label6.TabIndex = 23;
            this.label6.Text = "中心点经度:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dateTimePicker1);
            this.panel2.Controls.Add(this.textBox3);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(25, 474);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(504, 38);
            this.panel2.TabIndex = 25;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(93, 6);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(214, 25);
            this.dateTimePicker1.TabIndex = 24;
            this.dateTimePicker1.Value = new System.DateTime(2020, 8, 26, 8, 13, 17, 0);
            // 
            // textBox3
            // 
            this.textBox3.Enabled = false;
            this.textBox3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox3.Location = new System.Drawing.Point(409, 6);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Name = "textBox3";
            this.textBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBox3.Size = new System.Drawing.Size(79, 25);
            this.textBox3.TabIndex = 20;
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 10F);
            this.label7.Location = new System.Drawing.Point(313, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 17);
            this.label7.TabIndex = 23;
            this.label7.Text = "时间间隔：";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 10F);
            this.label8.Location = new System.Drawing.Point(10, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 17);
            this.label8.TabIndex = 22;
            this.label8.Text = "起始时间：";
            // 
            // num_centerLat
            // 
            this.num_centerLat.Location = new System.Drawing.Point(121, 243);
            this.num_centerLat.Name = "num_centerLat";
            this.num_centerLat.Size = new System.Drawing.Size(64, 30);
            this.num_centerLat.TabIndex = 26;
            // 
            // num_centerLon
            // 
            this.num_centerLon.Location = new System.Drawing.Point(121, 203);
            this.num_centerLon.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.num_centerLon.Name = "num_centerLon";
            this.num_centerLon.Size = new System.Drawing.Size(64, 30);
            this.num_centerLon.TabIndex = 27;
            this.num_centerLon.Value = new decimal(new int[] {
            123,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(29, 73);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 20);
            this.label9.TabIndex = 28;
            this.label9.Text = "投影:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(30, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 20);
            this.label10.TabIndex = 29;
            this.label10.Text = "投影:";
            // 
            // cbx_originProjection
            // 
            this.cbx_originProjection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_originProjection.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_originProjection.FormattingEnabled = true;
            this.cbx_originProjection.Location = new System.Drawing.Point(91, 71);
            this.cbx_originProjection.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_originProjection.Name = "cbx_originProjection";
            this.cbx_originProjection.Size = new System.Drawing.Size(273, 25);
            this.cbx_originProjection.TabIndex = 30;
            // 
            // cbx_targetProjection
            // 
            this.cbx_targetProjection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_targetProjection.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_targetProjection.FormattingEnabled = true;
            this.cbx_targetProjection.Location = new System.Drawing.Point(95, 73);
            this.cbx_targetProjection.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_targetProjection.Name = "cbx_targetProjection";
            this.cbx_targetProjection.Size = new System.Drawing.Size(259, 25);
            this.cbx_targetProjection.TabIndex = 31;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(12, 30);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(119, 20);
            this.label11.TabIndex = 32;
            this.label11.Text = "源数据类型:";
            // 
            // cbx_sourceType
            // 
            this.cbx_sourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_sourceType.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_sourceType.FormattingEnabled = true;
            this.cbx_sourceType.Location = new System.Drawing.Point(137, 28);
            this.cbx_sourceType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_sourceType.Name = "cbx_sourceType";
            this.cbx_sourceType.Size = new System.Drawing.Size(230, 25);
            this.cbx_sourceType.TabIndex = 33;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.num_factor);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.num_northing);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.num_easting);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.cbx_originCoords);
            this.groupBox1.Controls.Add(this.Label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cbx_originProjection);
            this.groupBox1.Controls.Add(this.num_centerLat);
            this.groupBox1.Controls.Add(this.num_centerLon);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(381, 339);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "原始坐标";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("宋体", 10F);
            this.label16.ForeColor = System.Drawing.Color.DarkGray;
            this.label16.Location = new System.Drawing.Point(30, 296);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(85, 17);
            this.label16.TabIndex = 39;
            this.label16.Text = "比例系数:";
            // 
            // num_factor
            // 
            this.num_factor.DecimalPlaces = 2;
            this.num_factor.Location = new System.Drawing.Point(121, 292);
            this.num_factor.Name = "num_factor";
            this.num_factor.Size = new System.Drawing.Size(64, 30);
            this.num_factor.TabIndex = 40;
            this.num_factor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("宋体", 10F);
            this.label15.ForeColor = System.Drawing.Color.DarkGray;
            this.label15.Location = new System.Drawing.Point(217, 250);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 17);
            this.label15.TabIndex = 37;
            this.label15.Text = "北偏:";
            // 
            // num_northing
            // 
            this.num_northing.Location = new System.Drawing.Point(271, 243);
            this.num_northing.Name = "num_northing";
            this.num_northing.Size = new System.Drawing.Size(97, 30);
            this.num_northing.TabIndex = 38;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("宋体", 10F);
            this.label14.ForeColor = System.Drawing.Color.DarkGray;
            this.label14.Location = new System.Drawing.Point(217, 210);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(51, 17);
            this.label14.TabIndex = 35;
            this.label14.Text = "东偏:";
            // 
            // num_easting
            // 
            this.num_easting.Location = new System.Drawing.Point(271, 203);
            this.num_easting.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.num_easting.Name = "num_easting";
            this.num_easting.Size = new System.Drawing.Size(97, 30);
            this.num_easting.TabIndex = 36;
            this.num_easting.Value = new decimal(new int[] {
            500000,
            0,
            0,
            0});
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(79, 161);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(280, 30);
            this.textBox2.TabIndex = 34;
            this.textBox2.Text = "D_Beijing_1954";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 10F);
            this.label13.ForeColor = System.Drawing.Color.DarkGray;
            this.label13.Location = new System.Drawing.Point(10, 166);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(68, 17);
            this.label13.TabIndex = 33;
            this.label13.Text = "基准面:";
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(79, 125);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(280, 30);
            this.textBox1.TabIndex = 32;
            this.textBox1.Text = "Krasovsky_1940";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 10F);
            this.label12.ForeColor = System.Drawing.Color.DarkGray;
            this.label12.Location = new System.Drawing.Point(10, 130);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 17);
            this.label12.TabIndex = 31;
            this.label12.Text = "椭球体:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbx_sourceType);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.filepath);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.btn_open_CPlan);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(12, 357);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(760, 93);
            this.groupBox2.TabIndex = 36;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "数据源";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cbx_targetCoords);
            this.groupBox3.Controls.Add(this.Label2);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.cbx_targetProjection);
            this.groupBox3.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox3.ForeColor = System.Drawing.Color.Red;
            this.groupBox3.Location = new System.Drawing.Point(412, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(360, 339);
            this.groupBox3.TabIndex = 37;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "目标坐标";
            // 
            // shiw_exchangeCoord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(800, 600);
            this.MinimumSize = new System.Drawing.Size(800, 400);
            this.Name = "shiw_exchangeCoord";
            this.Text = "CFD结果的坐标转换";
            this.Load += new System.EventHandler(this.shiw_exchangeCoord_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_centerLat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_centerLon)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_factor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_northing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_easting)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cbx_targetCoords;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.ComboBox cbx_originCoords;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox filepath;
        internal System.Windows.Forms.Button btn_open_CPlan;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        internal System.Windows.Forms.TextBox textBox3;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.NumericUpDown num_centerLat;
        private System.Windows.Forms.NumericUpDown num_centerLon;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.ComboBox cbx_originProjection;
        internal System.Windows.Forms.ComboBox cbx_targetProjection;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.ComboBox cbx_sourceType;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox textBox2;
        internal System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBox1;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown num_factor;
        internal System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown num_northing;
        internal System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown num_easting;
    }
}