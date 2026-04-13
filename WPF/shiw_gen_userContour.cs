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
    public partial class shiw_gen_userContour : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> surfaceIdsList = new List<ObjectId>();

        TinSurface oSurface;
        Alignment oAlignment;
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_userContour()
        {
            InitializeComponent();
        }// shiw_settlement()

        public shiw_gen_userContour(Database db, Document doc, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_settlement>", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_db = db;
            m_doc = doc;
            m_civDoc = civDoc;
            m_ed = ed;

            cmbox_surface.Items.Clear();
            cmbox_alignment.Items.Clear();
            alignmentIdsList.Clear();
            surfaceIdsList.Clear();
            lbl_filesInfo.ResetText();

            oSurface = null;
            oAlignment = null;
        }//shiw_settlement(Database db, CivilDocument civDoc)

        private void shiw_settlement_Load(object sender, EventArgs e)
        {
            foreach (ObjectId oSurfaceId in m_civDoc.GetSurfaceIds())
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
            {
                cmbox_surface.SelectedIndex = 0;
            }
            foreach (ObjectId oAlignmentId in m_civDoc.GetAlignmentIds())
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignmentId);
                cmbox_alignment.Items.Add(oAlignment.Name);
                alignmentIdsList.Add(oAlignmentId);
                //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("道路数目" + oCorridorCollection.Count.ToString + " " + cmbox_surface.Items.Count.ToString + vbLf)
            }
            if (alignmentIdsList.Count > 0)
            {
                cmbox_alignment.SelectedIndex = 0;
            }
        }//shiw_settlement_Excel_Load

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {
        }//cmbox_surface_SelectedIndexChanged

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
        }//cmbox_baseline_SelectedIndexChanged

        private void csv_path_TextChanged(object sender, EventArgs e)
        {

        }//txt_CPlan_path_TextChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'用户等高线'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            List<ObjectId> textIds = new List<ObjectId>();
            if (cmbox_surface.Items.Count > 0 && cmbox_alignment.Items.Count > 0)
            {
                oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);
                oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
                double interval = Convert.ToDouble(transition_len.Value);

            }

            Close();

            string info = "已完成'用户等高线'操作！";

            m_ed.WriteMessage(info);
            MessageBox.Show(info, "Info",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }//btn_ok_Click

        private ObjectId genTxtInside(System.Data.DataTable dt, double station,int i, int j)
        {
            ObjectId id = ObjectId.Null;
            try
            {
                double x = 0, y = 0, z = 0, sufaceZ = 0;
                double offset = double.Parse(dt.Rows[j][0].ToString());
                double dz = double.Parse(dt.Rows[j][1].ToString());
                oAlignment.PointLocation(station, offset, ref x, ref y);
                sufaceZ = oSurface.FindElevationAtXY(x, y);
                z = sufaceZ - dz / 1000.0;
                Point3d gis = new Point3d(x, y, z);
                id = cadHandler.gen_TextZ(m_db, m_doc, gis, "沉降线高程点", 3);
            }
            catch
            {
                //point out of surface or alignment
            }

            return id;
        }

        private List<double> getStationList(double a, double b, double c)
        {
            List<double> stalist = new List<double>();
            double d = 0;

            if (a >= b) return null;

            a = a + 0.5 * c;
            d = a;
            while (d < (b - 0.5 * c))
            {
                d = d + c;
                stalist.Add(d);
            }
            stalist.Add(b - 0.5 * c);


            return stalist;
        }

    }//class
}//namespace
