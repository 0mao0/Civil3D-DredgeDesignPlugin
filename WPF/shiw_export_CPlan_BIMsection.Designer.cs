namespace shiw_C3D.WPF
{
    partial class shiw_export_CPlan_BIMsection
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
            System.Windows.Forms.ColumnHeader 采样线编组;
            System.Windows.Forms.ColumnHeader 序号;
            System.Windows.Forms.ColumnHeader 采样线数;
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.listView_saplineGroups = new System.Windows.Forms.ListView();
            this.材质表数 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmbox_alignment = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            采样线编组 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            序号 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            采样线数 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // 采样线编组
            // 
            采样线编组.Text = "采样线编组";
            采样线编组.Width = 425;
            // 
            // 序号
            // 
            序号.Text = "序号";
            序号.Width = 50;
            // 
            // 采样线数
            // 
            采样线数.Text = "线数";
            采样线数.Width = 50;
            // 
            // btn_ok
            // 
            this.btn_ok.Location = new System.Drawing.Point(410, 616);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(145, 37);
            this.btn_ok.TabIndex = 13;
            this.btn_ok.Text = "生成进度切片";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(285, 616);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(104, 37);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "取消";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // listView_saplineGroups
            // 
            this.listView_saplineGroups.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.listView_saplineGroups.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            序号,
            采样线编组,
            this.材质表数,
            采样线数});
            this.listView_saplineGroups.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView_saplineGroups.Location = new System.Drawing.Point(12, 68);
            this.listView_saplineGroups.MultiSelect = false;
            this.listView_saplineGroups.Name = "listView_saplineGroups";
            this.listView_saplineGroups.Size = new System.Drawing.Size(581, 527);
            this.listView_saplineGroups.TabIndex = 16;
            this.listView_saplineGroups.UseCompatibleStateImageBehavior = false;
            this.listView_saplineGroups.View = System.Windows.Forms.View.Details;
            // 
            // 材质表数
            // 
            this.材质表数.Text = "表数";
            this.材质表数.Width = 50;
            // 
            // cmbox_alignment
            // 
            this.cmbox_alignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbox_alignment.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbox_alignment.FormattingEnabled = true;
            this.cmbox_alignment.Location = new System.Drawing.Point(145, 17);
            this.cmbox_alignment.Name = "cmbox_alignment";
            this.cmbox_alignment.Size = new System.Drawing.Size(357, 29);
            this.cmbox_alignment.TabIndex = 17;
            this.cmbox_alignment.SelectedIndexChanged += new System.EventHandler(this.cmbox_alignment_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(51, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 24);
            this.label7.TabIndex = 22;
            this.label7.Text = "路线:";
            // 
            // shiw_CPlan_BIMsection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 665);
            this.Controls.Add(this.cmbox_alignment);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.listView_saplineGroups);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.btn_cancel);
            this.MaximumSize = new System.Drawing.Size(620, 720);
            this.MinimumSize = new System.Drawing.Size(620, 720);
            this.Name = "shiw_CPlan_BIMsection";
            this.Text = "施工进度BIM切片";
            this.Load += new System.EventHandler(this.shiw_CPlan_BIMsection_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btn_ok;
        internal System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.ListView listView_saplineGroups;
        internal System.Windows.Forms.ComboBox cmbox_alignment;
        internal System.Windows.Forms.Label label7;
        private System.Windows.Forms.ColumnHeader 材质表数;
    }
}