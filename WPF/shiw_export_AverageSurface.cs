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
    public partial class shiw_export_AverageSurface : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_AverageSurface()
        {
            InitializeComponent();
        }// shiw_exportAverageSurface()

        public shiw_export_AverageSurface(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_exportAverageSurface>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            cmbox_alignment.Items.Clear();
            alignmentIdsList.Clear();
            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();
        }//shiw_exportAverageSurface(db,dic,ed)

        private void shiw_exportAverageSurface_Load(object sender, EventArgs e)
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


            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                Autodesk.Civil.DatabaseServices.Surface oSurface =
                    commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Surface>(m_db, oSurfaceId);
                if (oSurface is TinSurface)
                {
                    cmbox_surface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                }

            }
            if (surfaceIdsList.Count > 0)
                cmbox_surface.SelectedIndex = 0;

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

            input_startStation.Value = Convert.ToDecimal(oAlignment.StartingStation);
            input_endStation.Value = Convert.ToDecimal(oAlignment.EndingStation);
        }

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'平均滩面'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            string filePath = Path.GetDirectoryName(m_db.Filename);
            if (double.Parse(input_startStation.Value.ToString()) >= double.Parse(input_endStation.Value.ToString()) + 1 + 1e-6)
            {
                DialogResult result = MessageBox.Show("起点桩号至少比终点桩号大1m!", "Warning",MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            if (cmbox_alignment.Items.Count > 0  && cmbox_surface.Items.Count > 0)
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
                TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);

                string filePathName = filePath + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) +"-"+ oSurface.Name +
                                     "-" + oAlignment.Name + "(" + input_startStation.Value.ToString("F2") + "-" + input_endStation.Value.ToString("F2") + ")平均滩面.dxf";

                List<Point2d> aSurface = new List<Point2d>();
                aSurface = geomHandler.Get_SurfaceSectionPts(m_db, m_ed, m_civDoc,
                                              surfaceIdsList[cmbox_surface.SelectedIndex], alignmentIdsList[cmbox_alignment.SelectedIndex],
                                              double.Parse(input_startStation.Value.ToString()), double.Parse(input_endStation.Value.ToString()),
                                             -100, 100);

                if (cadHandler.ExportDXF_single_PLine(aSurface, filePathName))
                {
                    m_ed.WriteMessage("\n【成功】提取'平均滩面'dxf" + filePathName);
                    Close();
                    Process.Start(filePath);
                }
                else
                {
                    Close();
                }

                
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 路线\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }


        }//btn_ok_Click


    }
}
