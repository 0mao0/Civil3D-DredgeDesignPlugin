using Autodesk.Windows;
using Autodesk.AutoCAD.Windows;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices.Styles;
using Autodesk.Civil.Settings;
using System.IO;
using System.Windows.Forms;
using System;
using System.Collections;
using shiw_C3D.Handler;
using System.Collections.Generic;
using System.Data;
using Shiw.Widget.ProgressBar;
using System.Diagnostics;

namespace shiw_C3D.WPF
{
    public partial class shiw_read_Volume_XLS : Form
    {
        List<Baseline> baselineList = new List<Baseline>();
        List<Corridor> corridorList = new List<Corridor>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_read_Volume_XLS()
        {
            InitializeComponent();
        }// shiw_read_CPlan()

        public shiw_read_Volume_XLS(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_read_Volume_XLS>", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
        }//shiw_read_Volume_XLS(Database db, CivilDocument civDoc)

        private void shiw_read_Volume_XLS_Load(object sender, EventArgs e)
        {}//shiw_read_Volume_XLS_Load

        private void txt_alignment_TextChanged(object sender, EventArgs e)
        {}//txt_alignment_TextChanged

        private void btn_open_CPlan_Click(object sender, EventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog()
            {
                Filter = "EXCEL文件|*.xls;*.xlsx"
            };
            var result = openFileDialog.ShowDialog();
            if (result == true)
            {
                txt_CPlan_path.Text = openFileDialog.FileName;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'土方报告EXCEL'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (txt_CPlan_path.Text != "")
            {
                //1-读
                DataSet volumeSet = IOHandler.NPOI_volume2Dataset(txt_CPlan_path.Text);

                //2-写
                if (volumeSet == null || volumeSet.Tables.Count ==0)
                {
                    DialogResult result = MessageBox.Show("土方报告为空 或 非土方报告模板\n无法继续，请核查!", "Warning",
                                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    m_ed.WriteMessage("退出'土方报告EXCEL'操作");
                    return;
                }
                else
                {
                    string textPath = Path.GetDirectoryName(txt_CPlan_path.Text) + "\\" + Path.GetFileNameWithoutExtension(txt_CPlan_path.Text);
                    if (rdo_horizontal.Checked == true)
                    {
                        string resultPath = textPath + "-横向综合视图.xlsx";
                        IOHandler.NPOI_export_DataSet2EXCEL_hori(volumeSet, resultPath);
                        DialogResult result = MessageBox.Show("完成!文件路径:\n"+ resultPath, "Information",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string resultPath = textPath + "-纵向综合视图.xlsx";
                        IOHandler.NPOI_export_DataSet2EXCEL_verti(volumeSet, resultPath);
                        DialogResult result = MessageBox.Show("完成!文件路径:\n" + resultPath, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少htm文件\n请重新选择!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();
            m_ed.WriteMessage("已完成'土方报告EXCEL'操作");
        }//btn_ok_Click

    }//class
}//namespace
