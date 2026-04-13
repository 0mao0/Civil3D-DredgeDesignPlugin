namespace shiw_C3D.WPF
{
    partial class shiw_gen_shiwframe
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
            this.cmbox_shiwframe = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.frame_stats = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tu = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_date = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_stage = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_major = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_ratio = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_number = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_sectionview = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_project = new System.Windows.Forms.TextBox();
            this.tu.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(373, 484);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(145, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(242, 484);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // cmbox_shiwframe
            // 
            this.cmbox_shiwframe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_shiwframe.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_shiwframe.FormattingEnabled = true;
            this.cmbox_shiwframe.Items.AddRange(new object[] {
            "A0",
            "A1",
            "A2",
            "A3",
            "A4"});
            this.cmbox_shiwframe.Location = new System.Drawing.Point(147, 32);
            this.cmbox_shiwframe.Name = "cmbox_shiwframe";
            this.cmbox_shiwframe.Size = new System.Drawing.Size(340, 29);
            this.cmbox_shiwframe.TabIndex = 8;
            this.cmbox_shiwframe.SelectedIndexChanged += new System.EventHandler(this.cmbox_shiwframe_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(14, 32);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(70, 24);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "图框:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(14, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 24);
            this.label2.TabIndex = 15;
            this.label2.Text = "轮廓:";
            // 
            // frame_stats
            // 
            this.frame_stats.AutoSize = true;
            this.frame_stats.Font = new System.Drawing.Font("宋体", 9F);
            this.frame_stats.Location = new System.Drawing.Point(323, 92);
            this.frame_stats.Name = "frame_stats";
            this.frame_stats.Size = new System.Drawing.Size(44, 18);
            this.frame_stats.TabIndex = 16;
            this.frame_stats.Text = "统计";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(147, 82);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 37);
            this.button1.TabIndex = 17;
            this.button1.Text = "点我框选";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 9F);
            this.label4.Location = new System.Drawing.Point(346, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 18);
            this.label4.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(13, 47);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 24);
            this.label6.TabIndex = 23;
            this.label6.Text = "项目名称:";
            // 
            // tu
            // 
            this.tu.Controls.Add(this.label12);
            this.tu.Controls.Add(this.txt_date);
            this.tu.Controls.Add(this.label11);
            this.tu.Controls.Add(this.txt_stage);
            this.tu.Controls.Add(this.label10);
            this.tu.Controls.Add(this.txt_major);
            this.tu.Controls.Add(this.label9);
            this.tu.Controls.Add(this.txt_ratio);
            this.tu.Controls.Add(this.label8);
            this.tu.Controls.Add(this.txt_number);
            this.tu.Controls.Add(this.label7);
            this.tu.Controls.Add(this.txt_sectionview);
            this.tu.Controls.Add(this.label5);
            this.tu.Controls.Add(this.txt_project);
            this.tu.Controls.Add(this.label6);
            this.tu.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tu.Location = new System.Drawing.Point(12, 150);
            this.tu.Name = "tu";
            this.tu.Size = new System.Drawing.Size(514, 313);
            this.tu.TabIndex = 34;
            this.tu.TabStop = false;
            this.tu.Text = "命名体系";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 9F);
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label12.Location = new System.Drawing.Point(29, 281);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(404, 18);
            this.label12.TabIndex = 35;
            this.label12.Text = "变量表示方式：如(12/1565)，表示为（**/####）";
            // 
            // txt_date
            // 
            this.txt_date.Location = new System.Drawing.Point(340, 230);
            this.txt_date.Name = "txt_date";
            this.txt_date.Size = new System.Drawing.Size(147, 35);
            this.txt_date.TabIndex = 46;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(264, 235);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 24);
            this.label11.TabIndex = 45;
            this.label11.Text = "日期：";
            // 
            // txt_stage
            // 
            this.txt_stage.Location = new System.Drawing.Point(116, 180);
            this.txt_stage.Name = "txt_stage";
            this.txt_stage.Size = new System.Drawing.Size(126, 35);
            this.txt_stage.TabIndex = 44;
            this.txt_stage.Text = "初设";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(28, 185);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 24);
            this.label10.TabIndex = 43;
            this.label10.Text = "阶段：";
            // 
            // txt_major
            // 
            this.txt_major.Location = new System.Drawing.Point(116, 230);
            this.txt_major.Name = "txt_major";
            this.txt_major.Size = new System.Drawing.Size(126, 35);
            this.txt_major.TabIndex = 42;
            this.txt_major.Text = "水工";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(28, 235);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 24);
            this.label9.TabIndex = 41;
            this.label9.Text = "专业：";
            // 
            // txt_ratio
            // 
            this.txt_ratio.Location = new System.Drawing.Point(340, 180);
            this.txt_ratio.Name = "txt_ratio";
            this.txt_ratio.Size = new System.Drawing.Size(147, 35);
            this.txt_ratio.TabIndex = 40;
            this.txt_ratio.Text = "1:500";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(264, 185);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 24);
            this.label8.TabIndex = 39;
            this.label8.Text = "比例:";
            // 
            // txt_number
            // 
            this.txt_number.Location = new System.Drawing.Point(137, 126);
            this.txt_number.Name = "txt_number";
            this.txt_number.Size = new System.Drawing.Size(362, 35);
            this.txt_number.TabIndex = 38;
            this.txt_number.Text = "2018-249P-01S-**";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(13, 129);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 24);
            this.label7.TabIndex = 37;
            this.label7.Text = "图号规则:";
            // 
            // txt_sectionview
            // 
            this.txt_sectionview.Location = new System.Drawing.Point(137, 85);
            this.txt_sectionview.Name = "txt_sectionview";
            this.txt_sectionview.Size = new System.Drawing.Size(362, 35);
            this.txt_sectionview.TabIndex = 36;
            this.txt_sectionview.Text = "护滩堤套绘图（**/##）";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(13, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 24);
            this.label5.TabIndex = 35;
            this.label5.Text = "图纸名称:";
            // 
            // txt_project
            // 
            this.txt_project.Location = new System.Drawing.Point(137, 44);
            this.txt_project.Name = "txt_project";
            this.txt_project.Size = new System.Drawing.Size(362, 35);
            this.txt_project.TabIndex = 34;
            this.txt_project.Text = "某某项目";
            // 
            // shiw_put_shiwframe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 545);
            this.Controls.Add(this.tu);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.frame_stats);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.cmbox_shiwframe);
            this.Controls.Add(this.Label1);
            this.MaximumSize = new System.Drawing.Size(560, 600);
            this.MinimumSize = new System.Drawing.Size(560, 600);
            this.Name = "shiw_put_shiwframe";
            this.Text = "批装图框";
            this.Load += new System.EventHandler(this.shiw_put_shiwframe_Load);
            this.tu.ResumeLayout(false);
            this.tu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.ComboBox cmbox_shiwframe;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label frame_stats;
        internal System.Windows.Forms.Button button1;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox tu;
        private System.Windows.Forms.TextBox txt_date;
        internal System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt_stage;
        internal System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_major;
        internal System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_ratio;
        internal System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_number;
        internal System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_sectionview;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_project;
        internal System.Windows.Forms.Label label12;
    }
}