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

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_add_CPlan_matList : Form
    {
        List<Baseline> baselineList = new List<Baseline>();
        List<Corridor> corridorList = new List<Corridor>();
        List<ObjectId> sapGroupIdsList = new List<ObjectId>();
        Corridor oCorridor;
        Baseline oBaseLine;
        Alignment oAlignment;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_add_CPlan_matList()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_gen_add_CPlan_matList(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_AddMatList>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
            cmbox_corridor.Items.Clear();
            cmbox_baseline.Items.Clear();
            listView_saplineGroups.Items.Clear();
            txt_alignment.Clear();
            corridorList.Clear();
            baselineList.Clear();
            sapGroupIdsList.Clear();
            oBaseLine = null;

            listView_saplineGroups.FullRowSelect = true;
            listView_saplineGroups.GridLines = true;
        }//shiw_add_matList(Database db, CivilDocument civDoc)

        private void shiw_add_matList_Load(object sender, EventArgs e)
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
        }//shiw_read_cPlan_Excel_Load

        private void cmbox_corridor_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbox_baseline.Items.Clear();
            txt_alignment.Clear();
            baselineList.Clear();
            sapGroupIdsList.Clear();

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
            sapGroupIdsList.Clear();
            oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oCorridor.Baselines[cmbox_baseline.SelectedIndex].AlignmentId);
            txt_alignment.Text = oAlignment.Name;
        }//cmbox_baseline_SelectedIndexChanged

        private void txt_alignment_TextChanged(object sender, EventArgs e)
        {
            listView_saplineGroups.Items.Clear();
            sapGroupIdsList.Clear();

            foreach (ObjectId oSapLineGroupId in oAlignment.GetSampleLineGroupIds())
            {
                SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapLineGroupId);

                if (oSapLineGroup.Name.Contains("施工进度"))
                {
                    sapGroupIdsList.Add(oSapLineGroupId);

                    ListViewItem lvi = new ListViewItem();
                    lvi.Text = sapGroupIdsList.Count.ToString();
                    lvi.SubItems.Add(oSapLineGroup.Name);

                    listView_saplineGroups.Items.Add(lvi);
                }       
            }

        }//txt_alignment_TextChanged


        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'工程量列表'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            
            if (cmbox_corridor.Items.Count > 0 && cmbox_baseline.Items.Count > 0 && listView_saplineGroups.Items.Count > 0)
            {
                oCorridor = corridorList[cmbox_corridor.SelectedIndex];
                oBaseLine = oCorridor.Baselines[cmbox_baseline.SelectedIndex];
                oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oBaseLine.AlignmentId);

                DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "施工进度材质列表生成中...");
                int i = 0;
                foreach (ObjectId m_id in sapGroupIdsList)
                {
                    SampleLineGroup sapGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, m_id);
                    if (sapGroup.MaterialLists.Count == 0) //施工进度的工程量列表只能有一个
                        cadHandler.create_new_QTOMatList(m_db, m_ed, oCorridor.Id, m_id, sapGroup.Name + "-工程量列表");
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / sapGroupIdsList.Count));
                    i = i + 1;
                }
                DialogWindowsManager.CloseWaitingAndProgressForm();
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 道路、路线或采样线\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            Close();
            m_ed.WriteMessage("已完成'生成施工进度-单结构列表'操作，请计算材质");
        }//btn_ok_Click


    }
}
