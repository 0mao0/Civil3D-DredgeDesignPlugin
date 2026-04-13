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
    public partial class shiw_export_BIMsection : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> sapGroupIdsList = new List<ObjectId>();
        List<QTOMaterialList> QTOmatsList = new List<QTOMaterialList>();
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_BIMsection()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_export_BIMsection(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_BIMsection>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            cmbox_alignment.Items.Clear();
            cmbox_saplineGroup.Items.Clear();
            cmbox_matLists.Items.Clear();
            alignmentIdsList.Clear();
            sapGroupIdsList.Clear();
            QTOmatsList.Clear();
        }//shiw_add_matList(Database db, CivilDocument civDoc)

        private void shiw_BIMsection_Load(object sender, EventArgs e)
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

        }//shiw_read_cPlan_Excel_Load

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbox_saplineGroup.Items.Clear();
            cmbox_matLists.Items.Clear();
            sapGroupIdsList.Clear();
            QTOmatsList.Clear();

            Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);

            foreach (ObjectId oSapLineGroupId in oAlignment.GetSampleLineGroupIds())
            {
                SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapLineGroupId);
                if (oSapLineGroup == null) continue;
                cmbox_saplineGroup.Items.Add(oSapLineGroup.Name);
                sapGroupIdsList.Add(oSapLineGroupId);
            }
            if (sapGroupIdsList.Count > 0)
                cmbox_saplineGroup.SelectedIndex = 0;
        }

        private void cmbox_saplineGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbox_matLists.Items.Clear();
            QTOmatsList.Clear();

            SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, sapGroupIdsList[cmbox_saplineGroup.SelectedIndex]);

            foreach (QTOMaterialList oMatlist in oSapLineGroup.MaterialLists)
            {
                cmbox_matLists.Items.Add(oMatlist.Name);
                QTOmatsList.Add(oMatlist);
            }
            if (cmbox_matLists.Items.Count > 0)
                cmbox_matLists.SelectedIndex = 0;
        }



        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'BIM切片'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (cmbox_alignment.Items.Count > 0 && cmbox_saplineGroup.Items.Count > 0 && cmbox_matLists.Items.Count > 0)
            {
                Hide();
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
                SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, sapGroupIdsList[cmbox_saplineGroup.SelectedIndex]);
                QTOMaterialList oMatlist = QTOmatsList[cmbox_matLists.SelectedIndex];

                ObjectIdCollection secViewIds = new ObjectIdCollection();
                secViewIds = getAllSectionViewIds(oSapLineGroup, oAlignment, oMatlist);

                //double startStation;
                //double endStation;

                if (rdo_section.Checked == true)
                {
                    string BIMSectionPath = Path.GetDirectoryName(m_db.Filename) + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename);
                    System.IO.Directory.CreateDirectory(BIMSectionPath);

                    //材质文件
                    IOHandler.export_Materials_CSV(BIMSectionPath, oMatlist);

                    //轴线文件
                    string fileName = BIMSectionPath + "\\" + "轴线.csv";
                    //commandHandler.get_sapGroup_Min_Max(m_db, oSapLineGroup, out startStation, out endStation);
                    IOHandler.export_AlignmentInfo_Type_CSV(oAlignment, oAlignment.StartingStation, oAlignment.EndingStation, 0, 0, fileName);

                    //断面图片
                    IOHandler.export_SectionView_JPG(m_doc, m_db, m_ed, secViewIds, BIMSectionPath);

                    //工程量数据
                    System.Data.DataTable QTOdata = new System.Data.DataTable();
                    QTOdata = cadHandler.get_single_QTO_data(m_db, m_ed, oSapLineGroup, oAlignment, oMatlist);
                    string resultPath = BIMSectionPath + "\\工程量.csv";
                    if (QTOdata.Rows.Count > 1)
                        IOHandler.NPOI_export_Datatable2CSV(QTOdata, resultPath);

                    //断面文件
                    cadHandler.extract_QTO_mats(m_db, m_ed, oSapLineGroup, oAlignment, oMatlist, BIMSectionPath);


                    //合成brf文件
                    commandHandler.createzip(BIMSectionPath,true);
                }
                else
                {
                    string BIMSectionPath = Path.GetDirectoryName(m_db.Filename) + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) +"-构件";
                    System.IO.Directory.CreateDirectory(BIMSectionPath);
                    cadHandler.extract_QTOItems_mats(m_db, m_ed, oSapLineGroup, oAlignment,oMatlist, BIMSectionPath);
                }

                Process.Start(Path.GetDirectoryName(m_db.Filename));
                Close();
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 路线、采样线或材质编组\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();
            m_ed.WriteMessage("已完成'导出断面'操作");
        }//btn_ok_Click


        private ObjectIdCollection getAllSectionViewIds(SampleLineGroup oSapLineGroup, Alignment oAlignment,
                                                QTOMaterialList oMatlist)
        {
            ObjectIdCollection ids = new ObjectIdCollection();

            //遍历每一根采样线
            int nSapLine = oSapLineGroup.GetSampleLineIds().Count;
            for (int i = 0; i < nSapLine; i++)
            {
                ObjectId oSplineId = oSapLineGroup.GetSampleLineIds()[i];
                SampleLine oSapline = commandHandler.GetOpenObject<SampleLine>(m_db, oSplineId);
                ObjectIdCollection sp_ids = oSapline.GetSectionViewIds();

                if (sp_ids.Count > 0)
                {
                    try
                    {
                        SectionView s = commandHandler.GetOpenObject<SectionView>(m_db, sp_ids[0]);
                        if(s != null) ids.Add(s.Id);
                    }
                    catch
                    {
                        continue;
                    }
                }

            }

            return ids;
        }//getAllSectionViewIds

    }
}
