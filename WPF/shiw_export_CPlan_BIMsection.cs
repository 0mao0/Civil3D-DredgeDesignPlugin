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
    public partial class shiw_export_CPlan_BIMsection : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> sapGroupIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_CPlan_BIMsection()
        {
            InitializeComponent();
        }// shiw_CPlan_BIMsection()

        public shiw_export_CPlan_BIMsection(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_BIMsection>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            cmbox_alignment.Items.Clear();
            listView_saplineGroups.Items.Clear();
            alignmentIdsList.Clear();
            sapGroupIdsList.Clear();

            listView_saplineGroups.FullRowSelect = true;
            listView_saplineGroups.GridLines = true;
        }//shiw_CPlan_BIMsection(Database db, CivilDocument civDoc)

        private void shiw_CPlan_BIMsection_Load(object sender, EventArgs e)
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

        }//shiw_CPlan_BIMsection_Load

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            listView_saplineGroups.Items.Clear();
            sapGroupIdsList.Clear();
            Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);

            foreach (ObjectId oSapLineGroupId in oAlignment.GetSampleLineGroupIds())
            {
                SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapLineGroupId);

                if (oSapLineGroup.Name.Contains("施工进度"))
                {
                    sapGroupIdsList.Add(oSapLineGroupId);

                    ListViewItem lvi = new ListViewItem();
                    lvi.Text = sapGroupIdsList.Count.ToString();
                    lvi.SubItems.Add(oSapLineGroup.Name);
                    if(oSapLineGroup.MaterialLists.Count != 0)
                    {
                        lvi.SubItems.Add(oSapLineGroup.MaterialLists.Count.ToString());
                        lvi.SubItems.Add(oSapLineGroup.GetSampleLineIds().Count.ToString());
                    }
                    listView_saplineGroups.Items.Add(lvi);
                }
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'施工进度BIM切片'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (cmbox_alignment.Items.Count > 0 && listView_saplineGroups.Items.Count > 0)
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);

                string BIMSectionPath = Path.GetDirectoryName(m_db.Filename) + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) + "-施工进度";
                System.IO.Directory.CreateDirectory(BIMSectionPath);

                int i = 0;
                DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "施工进度BIM切片输出中...请耐心等待");
                foreach (ObjectId oSapId in sapGroupIdsList)
                {
                    SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapId);
                    if(oSapLineGroup.MaterialLists.Count !=0)
                        cadHandler.extract_QTOItem_mat(m_db, m_ed, oSapLineGroup, oAlignment, oSapLineGroup.MaterialLists[0], BIMSectionPath);

                    i = i + 1;
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / sapGroupIdsList.Count));
                }
                DialogWindowsManager.CloseWaitingAndProgressForm();
                Process.Start(BIMSectionPath);
                Close();
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 路线或材质编组\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();
            m_ed.WriteMessage("已完成'生成施工进度切片'操作");
        }//btn_ok_Click


    }
}
