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

namespace shiw_C3D.WPF
{
    public partial class shiw_read_CPlan : Form
    {
        List<Baseline> baselineList = new List<Baseline>();
        List<Corridor> corridorList = new List<Corridor>();
        Corridor oCorridor;
        Baseline oBaseLine;
        Alignment oAlignment;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_read_CPlan()
        {
            InitializeComponent();
        }// shiw_read_CPlan()

        public shiw_read_CPlan(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_AddMatList>", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
            cmbox_corridor.Items.Clear();
            cmbox_baseline.Items.Clear();
            txt_alignment.Clear();
            corridorList.Clear();
            baselineList.Clear();
            oBaseLine = null;
            oCorridor = null;
            oAlignment = null;
        }//shiw_read_CPlan(Database db, CivilDocument civDoc)

        private void shiw_read_CPlan_Load(object sender, EventArgs e)
        {
            CorridorCollection oCorridorCollection = m_civDoc.CorridorCollection;

            foreach (ObjectId oCorridorId in oCorridorCollection)
            {
                Corridor oCorridor = commandHandler.GetOpenObject<Corridor>(m_db, oCorridorId);
                cmbox_corridor.Items.Add(oCorridor.Name);
                corridorList.Add(oCorridor);
                //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("道路数目" + oCorridorCollection.Count.ToString + " " + cmbox_corridor.Items.Count.ToString + vbLf)
            }

            if (oCorridorCollection.Count > 0)
            {
                cmbox_corridor.SelectedIndex = 0;
            }
        }//shiw_read_CPlan_Excel_Load

        private void cmbox_corridor_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbox_baseline.Items.Clear();
            txt_alignment.Clear();
            baselineList.Clear();

            oCorridor = corridorList[cmbox_corridor.SelectedIndex] as Corridor;
            foreach (Baseline oBaseline in oCorridor.Baselines)
            {
                cmbox_baseline.Items.Add(oBaseline.Name);
                baselineList.Add(oBaseline);
            }

            if (cmbox_baseline.Items.Count > 0)
            {
                cmbox_baseline.SelectedIndex = 0;
            }

        }//cmbox_corridor_SelectedIndexChanged

        private void cmbox_baseline_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_alignment.Clear();
            oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oCorridor.Baselines[cmbox_baseline.SelectedIndex].AlignmentId);
            txt_alignment.Text = oAlignment.Name;
        }//cmbox_baseline_SelectedIndexChanged

        private void txt_alignment_TextChanged(object sender, EventArgs e)
        {

        }//txt_alignment_TextChanged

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
            m_ed.WriteMessage("已退出'工程量列表'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (cmbox_corridor.Items.Count > 0 && cmbox_baseline.Items.Count > 0 &&  txt_CPlan_path.Text != "")
            {
                oCorridor = corridorList[cmbox_corridor.SelectedIndex];
                oBaseLine = oCorridor.Baselines[cmbox_baseline.SelectedIndex];
                oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oBaseLine.AlignmentId);
                
                //1-读取shiw施工进度表
                System.Data.DataTable cPlan_info = IOHandler.NPOI_Excel2DataTable_ConstructPlan(txt_CPlan_path.Text);

                //2-对每个材质循环，根据进度表分割桩号
                if (cPlan_info == null)
                {
                    DialogResult result = MessageBox.Show("施工进度表为空\n请检查!", "Warning",
                                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                else
                {
                    DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "施工进度采样线生成中...");
                    for (int i = 0; i < cPlan_info.Rows.Count; i++)
                    {
                        string itemName = cPlan_info.Rows[i][0].ToString();
                        double d1, d2;
                        bool r1 = double.TryParse(cPlan_info.Rows[i][1].ToString(), out d1);
                        bool r2 = double.TryParse(cPlan_info.Rows[i][2].ToString(), out d2);
                        DateTime dat1, dat2;
                        bool r3 = DateTime.TryParse(cPlan_info.Rows[i][3].ToString(), out dat1);
                        bool r4 = DateTime.TryParse(cPlan_info.Rows[i][4].ToString(), out dat2);
                        string unit = cPlan_info.Rows[i][4].ToString();

                        List<double> sapGroup_stations = new List<double>();
                        sapGroup_stations = cadHandler.cal_sations_to_CPlan(d1, d2, dat1, dat2, unit);

                        //foreach (double ss in sapGroup_stations) m_ed.WriteMessage("\n" + string.Format("{0:K0+000.00}", ss));
                        //3-生成采样线编组和采样线
                        cadHandler.gen_sapLines_byItem(m_db, m_ed, oCorridor.Id, oAlignment.Id, sapGroup_stations, itemName);
                        DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / cPlan_info.Rows.Count));
                    }// i
                    DialogWindowsManager.CloseWaitingAndProgressForm();
                }
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 道路、路线或施工进度表\n请重新选择!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();
            m_ed.WriteMessage("已完成'读取施工进度表'操作");
            MessageBox.Show("命令已执行，软件需要消化1分钟\n请耐心等待!", "Info",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }//btn_ok_Click


    }//class
}//namespace
