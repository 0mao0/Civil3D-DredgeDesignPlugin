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
using System.Linq;

namespace shiw_C3D.WPF
{
    public partial class shiw_draw_PolyLines : Form
    {
        List<Baseline> baselineList = new List<Baseline>();
        List<Corridor> corridorList = new List<Corridor>();
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_draw_PolyLines()
        {
            InitializeComponent();
        }// shiw_read_CPlan()

        public shiw_draw_PolyLines(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_draw_pl>", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
        }//shiw_read_Volume_XLS(Database db, CivilDocument civDoc)


        private void btn_open_CPlan_Click(object sender, EventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog()
            {
                Filter = "文本文件|*.csv;*.txt"
            };
            var result = openFileDialog.ShowDialog();
            if (result == true)
            {
                txt_CPlan_path.Text = openFileDialog.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择批量多段线所在路径";
            //dialog.SelectedPath = Path.GetDirectoryName(m_db.Filename);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txt_dir_path.Text = dialog.SelectedPath;
            }
            
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'生成多选线'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (txt_CPlan_path.Text != "")
            {
                Point2dCollection pts = IOHandler.NPOI_Csv2Polyline(txt_CPlan_path.Text);
                cadHandler.draw_PolyLine(m_doc, m_db, m_ed, pts, true);
                Close();
                m_ed.WriteMessage("已完成'单根多段线'操作");
            }//btn_ok_Click

            if (txt_dir_path.Text != "")
            {
                cadHandler.draw_PolyLines(m_doc, m_db, m_ed, txt_dir_path.Text, "导入批量多段线");
                Close();
                m_ed.WriteMessage("已完成'批量多段线'操作");

                //var allfiles = GetFilesToProcess(txt_dir_path.Text, new[] { ".txt", ".csv" });
                //int nfile = allfiles.Count();

                //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "导入拉格朗日质子轨迹\n共"+ nfile.ToString()+"个文件");
                //int ipts = 0;
                //foreach (string ff in allfiles)
                //{
                //    Point3dCollection pts = excelHandler.NPOI_Csv2Polyline(ff);
                //    geomHandler.Draw_PolyLine(m_db, pts);

                //    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(ipts * 100 / nfile));
                //    ipts++;
                //}
                //DialogWindowsManager.CloseWaitingAndProgressForm();
            }//btn_ok_Click
        }

        private static IEnumerable<string> GetFilesToProcess(string path, IEnumerable<string> extensions)
        {
            return Directory.GetFiles(path, "*.*")
             .Where(f => extensions.Contains(Path.GetExtension(f).ToLower()));
        }


    }//class
}//namespace
