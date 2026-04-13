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
using Autodesk.Civil;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_reservoir_Volume : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_reservoir_Volume()
        {
            InitializeComponent();
        }// shiw_exportAverageSurface()

        public shiw_export_reservoir_Volume(Document doc, Database db, CivilDocument civDoc, Editor ed)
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

            lbl_info.ResetText();
            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();
        }//shiw_exportAverageSurface(db,dic,ed)

        private void shiw_reservoir_Load(object sender, EventArgs e)
        {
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

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectId id = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, id);
            GeneralSurfaceProperties surfaceProper = oSurface.GetGeneralProperties();
            double max = surfaceProper.MaximumElevation;
            double min = surfaceProper.MinimumElevation;
            lbl_info.Text = "曲面最高值：" + max.ToString("0.000") + "m;" +
                            "曲面最低值：" + min.ToString("0.000") + "m.";
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'库容计算'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            //【1】检查
            if (cmbox_surface.Items.Count == 0)
            {
                DialogResult result = MessageBox.Show("缺少必要的 曲面\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            //【2】获取地形曲面的信息
            ObjectId resvSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, resvSurfaceId);
            GeneralSurfaceProperties surfaceProper = oSurface.GetGeneralProperties();
            double x0 = surfaceProper.MinimumCoordinateX;
            double x1 = surfaceProper.MaximumCoordinateX;
            double y0 = surfaceProper.MinimumCoordinateY;
            double y1 = surfaceProper.MaximumCoordinateY;
            double max = surfaceProper.MaximumElevation;
            double min = surfaceProper.MinimumElevation;

            //【2】获取水面高程数组
            List<double> waterLevels = new List<double>();
            waterLevels = cal_waterLevels(max, min);

            //【3】计算输出
            string time = DateTime.Now.ToString("yyMMddHHMMss");
            string topoSurfaceName = "tempTopo" + time;
            string voluSurfaceName = "voluSurf" + time;

            string filepath = Path.GetDirectoryName(m_db.Filename);
            string dwgName = Path.GetFileNameWithoutExtension(m_db.Filename);
            string csvFileName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_库容曲线" + time + ".csv";
            StreamWriter sw = new StreamWriter(csvFileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写
            sw.WriteLine("水位高程(m),库容体积(m3),库容面积-注意校核(m2)");

            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "库容曲线计算...");
            int iWater = 0;
            foreach (double wtLevel in waterLevels)
            {
                //创建水面
                ObjectId waterSurfaceId = cadHandler.delete_gen_surface(m_db, m_civDoc, topoSurfaceName);
                TinSurface waterSurface = commandHandler.GetOpenObject<TinSurface>(m_db, waterSurfaceId);
                Point3dCollection vtxs = createVtxs(x0, x1, y0, y1, wtLevel);
                cadHandler.draw_PolyLine(m_doc, m_db, m_ed, vtxs);
                waterSurface.AddVertices(vtxs);

                //创建体积曲面（直接计算）
                ObjectId vouId = cadHandler.delete_gen_VolumeSurface(m_db, m_civDoc, voluSurfaceName, waterSurfaceId, resvSurfaceId);

                //获取对应的面积-体积
                TinVolumeSurface voluSurface = commandHandler.GetOpenObject<TinVolumeSurface>(m_db, vouId);
                VolumeSurfaceProperties voluProper = voluSurface.GetVolumeProperties();
                double volu_cut = voluProper.UnadjustedCutVolume;//挖方量

                #region 使用体积差计算面积 （曲线救国，用体积差/高度）
                double bias = 1e-8;
                SurfaceVolumeInfo surfVInfo5 = oSurface.GetBoundedVolumes(vtxs, wtLevel - bias);
                double surf_cut = (volu_cut - surfVInfo5.Cut) / bias;
                #endregion

                //输出
                sw.WriteLine(wtLevel + "," + volu_cut+"," + surf_cut);
                iWater = iWater + 1;
                DialogWindowsManager.setWaitingAndProgressFormPercent((int)(iWater * 100 / waterLevels.Count));
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();

            //【4】数据清理
            sw.Flush();
            sw.Close();
            cadHandler.delete_surface(m_db, m_civDoc, topoSurfaceName);
            cadHandler.delet_VolumeSurface(m_db, m_civDoc, voluSurfaceName);

            string info = "\n导出成功，位于源dwg同文件夹中，文件名：" + csvFileName;
            MessageBox.Show(info);
            m_ed.WriteMessage(info);

            Close();
            m_ed.WriteMessage("已完成");

        }//btn_ok_Click


        private List<double> cal_waterLevels(double max, double min)
        {
            List<double> waterLevels = new List<double>();
            double highest = Convert.ToDouble(num_highest.Value);
            double intvl = Convert.ToDouble(num_intvl.Value);

            double newLevel = highest;
            while (newLevel > min-intvl)
            {
                waterLevels.Add(newLevel);
                newLevel = newLevel - intvl;
            }

            return waterLevels;
        }//cal_waterLevels

        private Point3dCollection createVtxs(double x0, double x1, double y0, double y1, double wtLevel)
        {
            Point3dCollection pts = new Point3dCollection();

            Point3d startPoint = new Point3d(x0, y0, wtLevel);

            pts.Add(startPoint);
            pts.Add(new Point3d(x0, y1, wtLevel));
            pts.Add(new Point3d(x1, y1, wtLevel));
            pts.Add(new Point3d(x1, y0, wtLevel));
            pts.Add(startPoint);

            return pts;
        }//createVtxs


    }

}
