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

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_add_matList : Form
    {
        List<Baseline> baselineList = new List<Baseline>();
        List<Corridor> corridorList = new List<Corridor>();
        Corridor oCorridor;
        Baseline oBaseLine;
        Alignment oAlignment;
        SampleLineGroup oSapLineGroup;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_add_matList()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_gen_add_matList(Database db, CivilDocument civDoc, Editor ed)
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
            cmbox_saplineGroup.Items.Clear();
            txt_alignment.Clear();
            corridorList.Clear();
            baselineList.Clear();
            oBaseLine = null;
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

        private void cmbox_saplineGroup_SelectedIndexChanged(object sender, EventArgs e)
        {

        }//cmbox_saplineGroup_SelectedIndexChanged

        private void txt_alignment_TextChanged(object sender, EventArgs e)
        {
            cmbox_saplineGroup.Items.Clear();

            foreach (ObjectId oSapLineGroupId in oAlignment.GetSampleLineGroupIds())
            {
                oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapLineGroupId);
                cmbox_saplineGroup.Items.Add(oSapLineGroup.Name);
            }

            if (oAlignment.GetSampleLineGroupIds().Count > 0)
            {
                cmbox_saplineGroup.SelectedIndex = 0;
            }
        }//txt_alignment_TextChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'工程量列表'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            
            if (cmbox_corridor.Items.Count > 0 && cmbox_baseline.Items.Count > 0 && cmbox_saplineGroup.Items.Count > 0)
            {
                oCorridor = corridorList[cmbox_corridor.SelectedIndex];
                oBaseLine = oCorridor.Baselines[cmbox_baseline.SelectedIndex];
                oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oBaseLine.AlignmentId);
                cadHandler.create_new_QTOMatList(m_db,m_ed, oCorridor.Id, 
                        oAlignment.GetSampleLineGroupIds()[cmbox_saplineGroup.SelectedIndex], "工程量列表" + DateTime.Now.ToString("G"));
                
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 道路、路线或采样线\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            Close();
            m_ed.WriteMessage("已退出'工程量列表'操作");
        }//btn_ok_Click

    }
}
