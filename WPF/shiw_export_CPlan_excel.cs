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
using System.Diagnostics;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_CPlan_excel : Form
    {
        List<Corridor> corridorList = new List<Corridor>();
        Corridor oCorridor;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_CPlan_excel()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_export_CPlan_excel(Database db, CivilDocument civDoc, Editor ed)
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
            corridorList.Clear();
        }//shiw_add_matList(Database db, CivilDocument civDoc)

        private void shiw_CPlan_excel_Load(object sender, EventArgs e)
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
            oCorridor = corridorList[cmbox_corridor.SelectedIndex] as Corridor;
        }//cmbox_corridor_SelectedIndexChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'施工进度 标准模板'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            string BIMSectionPath = Path.GetDirectoryName(m_db.Filename);
            if (cmbox_corridor.Items.Count > 0 )
            {
                oCorridor = corridorList[cmbox_corridor.SelectedIndex];
                string strFileName = BIMSectionPath + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename)
                                                           +"-" + oCorridor.Name + "-施工进度标准模板.xlsx";
                IOHandler.NPOI_export_CPlan(cadHandler.create_CPlan_EXCEL(m_db, m_ed, oCorridor.Id), strFileName);
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少道路!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();
            m_ed.WriteMessage("完成'施工进度 标准模板'操作");            
            Process.Start(BIMSectionPath); 
        }//btn_ok_Click

    }
}
