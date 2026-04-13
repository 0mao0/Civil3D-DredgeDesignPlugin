namespace shiw_C3D.WPF
{
    partial class shiw_gen_add_CPlan_matList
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
            System.Windows.Forms.ColumnHeader 采样线编组名称;
            System.Windows.Forms.ColumnHeader 序号;
            this.txt_alignment = new System.Windows.Forms.TextBox();
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.Label3 = new System.Windows.Forms.Label();
            this.cmbox_baseline = new System.Windows.Forms.ComboBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.cmbox_corridor = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.listView_saplineGroups = new System.Windows.Forms.ListView();
            采样线编组名称 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            序号 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // 采样线编组名称
            // 
            采样线编组名称.Text = "采样线编组名称";
            采样线编组名称.Width = 415;
            // 
            // 序号
            // 
            序号.Text = "序号";
            序号.Width = 80;
            // 
            // txt_alignment
            // 
            this.txt_alignment.Enabled = false;
            this.txt_alignment.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_alignment.Location = new System.Drawing.Point(185, 90);
            this.txt_alignment.Name = "txt_alignment";
            this.txt_alignment.Size = new System.Drawing.Size(340, 28);
            this.txt_alignment.TabIndex = 15;
            this.txt_alignment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_alignment.TextChanged += new System.EventHandler(this.txt_alignment_TextChanged);
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(380, 649);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(145, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成工程量列表";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(259, 649);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 11F);
            this.Label3.Location = new System.Drawing.Point(169, 148);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(219, 22);
            this.Label3.TabIndex = 9;
            this.Label3.Text = "施工进度-采样源列表";
            // 
            // cmbox_baseline
            // 
            this.cmbox_baseline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_baseline.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_baseline.FormattingEnabled = true;
            this.cmbox_baseline.Location = new System.Drawing.Point(185, 49);
            this.cmbox_baseline.Name = "cmbox_baseline";
            this.cmbox_baseline.Size = new System.Drawing.Size(340, 29);
            this.cmbox_baseline.TabIndex = 7;
            this.cmbox_baseline.SelectedIndexChanged += new System.EventHandler(this.cmbox_baseline_SelectedIndexChanged);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.Location = new System.Drawing.Point(76, 51);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(94, 24);
            this.Label4.TabIndex = 10;
            this.Label4.Text = "骨架线:";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.Location = new System.Drawing.Point(100, 90);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(70, 24);
            this.Label2.TabIndex = 11;
            this.Label2.Text = "路线:";
            // 
            // cmbox_corridor
            // 
            this.cmbox_corridor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_corridor.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_corridor.FormattingEnabled = true;
            this.cmbox_corridor.Location = new System.Drawing.Point(185, 10);
            this.cmbox_corridor.Name = "cmbox_corridor";
            this.cmbox_corridor.Size = new System.Drawing.Size(340, 29);
            this.cmbox_corridor.TabIndex = 8;
            this.cmbox_corridor.SelectedIndexChanged += new System.EventHandler(this.cmbox_corridor_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.Location = new System.Drawing.Point(52, 10);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(118, 24);
            this.Label1.TabIndex = 12;
            this.Label1.Text = "道路模型:";
            // 
            // listView_saplineGroups
            // 
            this.listView_saplineGroups.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.listView_saplineGroups.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            序号,
            采样线编组名称});
            this.listView_saplineGroups.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listView_saplineGroups.Location = new System.Drawing.Point(32, 173);
            this.listView_saplineGroups.MultiSelect = false;
            this.listView_saplineGroups.Name = "listView_saplineGroups";
            this.listView_saplineGroups.Size = new System.Drawing.Size(500, 460);
            this.listView_saplineGroups.TabIndex = 16;
            this.listView_saplineGroups.UseCompatibleStateImageBehavior = false;
            this.listView_saplineGroups.View = System.Windows.Forms.View.Details;
            // 
            // shiw_add_CPlan_matList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 698);
            this.Controls.Add(this.listView_saplineGroups);
            this.Controls.Add(this.txt_alignment);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.cmbox_baseline);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.cmbox_corridor);
            this.Controls.Add(this.Label1);
            this.Name = "shiw_add_CPlan_matList";
            this.Text = "施工进度工程量列表-批量生成";
            this.Load += new System.EventHandler(this.shiw_add_matList_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.TextBox txt_alignment;
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cmbox_baseline;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.ComboBox cmbox_corridor;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.ListView listView_saplineGroups;
    }
}