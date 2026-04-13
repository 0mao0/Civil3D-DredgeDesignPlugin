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
using System.Linq;
using Autodesk.Civil;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_envelopeSurfacePts : Form
    {
        List<TinSurface> surfacesList = new List<TinSurface>();
        Polyline userPl;
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_envelopeSurfacePts()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_export_envelopeSurfacePts(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_envelopeSurfacePoints>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            userPl = null;
            frame_stats.ResetText();
            listView_saplineGroups.Items.Clear();
            listView_saplineGroups.FullRowSelect = true;
            listView_saplineGroups.GridLines = true;
        }//shiw_add_matList(Database db, CivilDocument civDoc)

        private void shiw_add_matList_Load(object sender, EventArgs e)
        {
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                Autodesk.Civil.DatabaseServices.Surface oSurface = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Surface>(m_db, oSurfaceId);
                if (oSurface is TinSurface)
                {
                    TinSurface oSurface0 = commandHandler.GetOpenObject<TinSurface>(m_db, oSurfaceId);
                    surfacesList.Add(oSurface0);

                    ListViewItem lvi = new ListViewItem();
                    lvi.Text = surfacesList.Count.ToString();
                    lvi.SubItems.Add(oSurface0.Name);
                    listView_saplineGroups.Items.Add(lvi);
                }
            }

        }//shiw_add_matList_Load

        //框选按钮
        private void button1_Click(object sender, EventArgs e)
        {
            frame_stats.ResetText();

            PromptSelectionOptions frameSelection = new PromptSelectionOptions();
            frameSelection.AllowDuplicates = false;
            frameSelection.AllowSubSelections = false;
            frameSelection.MessageForAdding = "选择外轮廓";
            frameSelection.MessageForRemoval = "删除外轮廓";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<and"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    new TypedValue((int)DxfCode.Operator, "and>")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult frameSelectionRst = m_ed.GetSelection(frameSelection, filterType);
            if (frameSelectionRst.Status != PromptStatus.OK) return;

            //所有断面图view的边框情况
            int nFrames = frameSelectionRst.Value.GetObjectIds().Count();
            if (nFrames > 0)
            {
                userPl = commandHandler.GetOpenObject<Polyline>(m_db, frameSelectionRst.Value.GetObjectIds()[0]);
                Point3d minP = userPl.Bounds.Value.MinPoint;
                Point3d maxP = userPl.Bounds.Value.MaxPoint;
                double H = Math.Abs(maxP.Y - minP.Y);
                double L = Math.Abs(maxP.X - minP.X);
                double interval = Convert.ToDouble(transition_len.Value);
                frame_stats.Text = "已选，长度：" + L.ToString("0.0") + "m, 高度：" + H.ToString("0.0") + "m.";
            }           
        }//btn_ok_Click

        private void txt_alignment_TextChanged(object sender, EventArgs e)
        {
        }//txt_alignment_TextChanged


        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'包络面点'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {    
            if (surfacesList.Count == 0 && userPl == null)
            {
                MessageBox.Show("缺少必要的 曲面或边框\n请重新选择!", "Warning",
                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            cadHandler.create_new_layer(m_db, m_ed, "包络面点", 3);
            List<Point3d> p2d_plan = new List<Point3d>();

            #region 【1】内部边界点
            Point3d minP = userPl.Bounds.Value.MinPoint;
            Point3d maxP = userPl.Bounds.Value.MaxPoint;
            double H = Math.Abs(maxP.Y - minP.Y);
            double L = Math.Abs(maxP.X - minP.X);
            double interval = Convert.ToDouble(transition_len.Value);

            double nH = Math.Ceiling(H / interval);
            double nL = Math.Ceiling(L / interval);
            double p2d_x = 0.0;
            double p2d_y = 0.0;

            for (int j = 0; j <= nH; j = j + 1)
            {
                for (int k = 0; k <= nL; k = k + 1)
                {
                    p2d_x = minP.X + interval * k;
                    p2d_y = minP.Y + interval * j;
                    p2d_plan.Add(new Point3d(p2d_x, p2d_y, 0.0));
                    //commandHandler.gen_Text(m_db, m_civDoc, new Point3d(p2d_x, p2d_y, 0.0), "包络面点", 3);
                }
            }
            int normalPtsCnt = p2d_plan.Count();
            #endregion

            #region【2】曲面边界加点
            int boderPLine3DCount = 0;
            if (ckb_borders.Checked == true)
            {
                foreach (TinSurface ts in surfacesList)
                {
                    //获取边界Id
                    ObjectIdCollection borderIds = ts.ExtractBorder(SurfaceExtractionSettingsType.Model);
                    foreach (ObjectId id in borderIds)
                    {
                        boderPLine3DCount = boderPLine3DCount + 1;
                        //获取边界实体-多段线Polyline
                        Polyline border = commandHandler.GetOpenObject<Polyline>(m_db, id);
                        if (border != null)
                        {
                            //获取边界上的点
                            Point3dCollection bdPts = new Point3dCollection();
                            border.GetStretchPoints(bdPts);

                            ////补录入之前的曲线中
                            //foreach (Point3d pt in bdPts)
                            //{
                            //    p2d_plan.Add(new Point3d(pt.X, pt.Y, 0.0));
                            //}

                            //绘制3D多段线
                            cadHandler.draw_PolyLine(m_doc, m_db, m_ed, bdPts);
                        }

                        //获取边界实体-三维多段线Polyline3d
                        Polyline3d border3d = commandHandler.GetOpenObject<Polyline3d>(m_db, id);
                        if (border3d != null)
                        {
                            Point3dCollection bdPts = new Point3dCollection();
                            border3d.GetStretchPoints(bdPts);
                            //foreach (Point3d pt in bdPts)
                            //{
                            //    p2d_plan.Add(new Point3d(pt.X, pt.Y, 0.0));
                            //}

                            //绘制3D多段线
                            cadHandler.draw_PolyLine(m_doc, m_db, m_ed, bdPts);
                        }

                        //获取边界实体-三维面Face
                        Face borderFace = commandHandler.GetOpenObject<Face>(m_db, id);
                        if (borderFace != null)
                        {
                            //Point3dCollection bdPts = new Point3dCollection();
                            //borderFace.GetStretchPoints(bdPts);
                            //foreach (Point3d pt in bdPts)
                            //{
                            //    p2d_plan.Add(new Point3d(pt.X, pt.Y, 0.0));
                            //}
                        }

                    }//borderIds
                }//surface
                
            }
            int boderPtsCnt = p2d_plan.Count() - normalPtsCnt;
            #endregion

            #region【3】计算同一位置处的极值
            //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "包络面点...");
            List<Point3d> p3d_envelope = new List<Point3d>();
            int i = 0;
            foreach (Point3d planPt in p2d_plan)
            {
                double x = planPt.X;
                double y = planPt.Y;
                List<double> tempZLists = new List<double>();

                foreach (TinSurface ts in surfacesList)
                {
                    //获取z值
                    try
                    {
                        double sufaceZ = ts.FindElevationAtXY(x, y);
                        tempZLists.Add(sufaceZ);
                    }
                    catch
                    {
                        //point out of surface or alignment
                    }
                }

                if (tempZLists.Count > 0)
                {
                    if (rdo_low.Checked == true)
                    {
                        Point3d gis = new Point3d(planPt.X, planPt.Y, tempZLists.Min());
                        p3d_envelope.Add(gis);
                        cadHandler.gen_TextZ(m_db, m_doc, gis, "包络面点", 3);
                    }
                    else if (rdo_high.Checked == true)
                    {
                        Point3d gis = new Point3d(planPt.X, planPt.Y, tempZLists.Max());
                        p3d_envelope.Add(gis);
                        cadHandler.gen_TextZ(m_db, m_doc, gis, "包络面点", 3);
                    }

                }

                //DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / p2d_plan.Count));
                i = i + 1;
            }
            //DialogWindowsManager.CloseWaitingAndProgressForm();
            #endregion

            #region【4】信息汇总
            string dia = "运行完毕:\n共生成" + p3d_envelope.Count.ToString() + "个点（位于图层:包络面）;\n" +
                         "其中内部点：" + normalPtsCnt.ToString() + "个，边界" + boderPLine3DCount.ToString() +
                             "条。\n请注意核查！！！\n";

            DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            m_ed.WriteMessage(dia);
            #endregion

            Close();
            m_ed.WriteMessage("已完成'提取包络面高程点'操作");
        }//btn_ok_Click



    }

}
