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
using Shiw.Widget.ProgressBar;
using netDxf;
using System.Diagnostics;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_Alignment : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_Alignment()
        {
            InitializeComponent();
        }// shiw_exportAlignment()

        public shiw_export_Alignment(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_exportAlignment>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            cmbox_alignment.Items.Clear();
            alignmentIdsList.Clear();
        }//shiw_exportAlignment(db,dic,ed)

        private void shiw_exportAlignment_Load(object sender, EventArgs e)
        {
            ObjectIdCollection oAlignemetIds = m_civDoc.GetAlignmentIds();

            foreach (ObjectId oAlignemetId in oAlignemetIds)
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignemetId);
                cmbox_alignment.Items.Add(oAlignment.Name);
                alignmentIdsList.Add(oAlignemetId);
            }
            if (oAlignemetIds.Count > 0)
                cmbox_alignment.SelectedIndex = 0;

        }//shiw_exportAlignment_Load

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);

            input_startStation.Minimum = Convert.ToDecimal(oAlignment.StartingStation);
            input_endStation.Minimum = Convert.ToDecimal(oAlignment.StartingStation);
            input_startStation.Maximum = Convert.ToDecimal(oAlignment.EndingStation);
            input_endStation.Maximum = Convert.ToDecimal(oAlignment.EndingStation);

            SettingsAlignment alignmentSettings = m_civDoc.Settings.GetSettings<SettingsAlignment>();
            label_startStation.Text = "最小值为：" + oAlignment.StartingStation.ToString("F3") + alignmentSettings.Station.Unit.Value.ToString();
            label_endStation.Text = "最大值为：" + oAlignment.EndingStation.ToString("F3") + alignmentSettings.Station.Unit.Value.ToString();
            label_station_unit.Text = alignmentSettings.Station.Unit.Value.ToString();

            input_startStation.Value = Convert.ToDecimal(oAlignment.StartingStation);
            input_endStation.Value = Convert.ToDecimal(oAlignment.EndingStation);
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'轴线坐标'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            string filePath = Path.GetDirectoryName(m_db.Filename);
            string dxy = moveIncrements.Text;
            string[] dxylist = dxy.Split(',');

            double dx = 0.0;
            double dy = 0.0;
            if (dxylist.Length > 1)
            {
                dx = Convert.ToDouble(dxylist[0]);
                dy = Convert.ToDouble(dxylist[1]);
            }
            else
            {
                DialogResult result = MessageBox.Show("整体偏移量格式有误\n请重新填写!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            if (cmbox_alignment.Items.Count > 0)
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
                double gap = Convert.ToDouble(input_gap.Value);

                if (radio_points.Checked == true)
                {
                    string filePathName = filePath + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) +
                                         "-" + oAlignment.Name + "(" + input_startStation.Value.ToString("F3") + "-" + input_endStation.Value.ToString("F3") +
                                         ")点列表-偏移量("+dx.ToString()+","+dy.ToString()+").csv";

                    double startStation= Convert.ToDouble(input_startStation.Value);
                    double endStation= Convert.ToDouble(input_endStation.Value);
                    IOHandler.export_AlignmentInfo_Point_CSV(oAlignment, startStation, endStation, dx, dy, filePathName);
                }
                else if(radio_type_points.Checked == true)
                {
                    string filePathName = filePath + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) +
                                "-" + oAlignment.Name + "(" + input_startStation.Value.ToString("F3") + "-" + input_endStation.Value.ToString("F3") +
                                                        ")类型列表-偏移量(" + dx.ToString() + "," + dy.ToString() + ").csv";
                    double startStation = Convert.ToDouble(input_startStation.Value);
                    double endStation = Convert.ToDouble(input_endStation.Value);
                    IOHandler.export_AlignmentInfo_Type_CSV(oAlignment, startStation, endStation, dx, dy, filePathName);
                }
                else
                {
                    string filePathName = filePath + "\\轴线信息#" + oAlignment.Name + "-偏移量(" + dx.ToString() + ", " + dy.ToString() + ").csv";
                    IOHandler.export_AlignmentInfo_Type2_CSV(oAlignment, oAlignment.StartingStation, oAlignment.EndingStation, gap, dx,dy, filePathName);
                }

                Process.Start(filePath);
                Close();
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 路线\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "施工进度材质列表生成中...");
            //DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / sapGroupIdsList.Count));
            //DialogWindowsManager.CloseWaitingAndProgressForm();

            Close();
            m_ed.WriteMessage("已完成'工程量列表'操作");
        }//btn_ok_Click

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
