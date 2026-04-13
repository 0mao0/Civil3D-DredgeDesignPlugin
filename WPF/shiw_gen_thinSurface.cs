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
using System.Text.RegularExpressions;

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_thinSurface : Form
    {

        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;
        string unit;

        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        ObjectIdCollection ids_polyline =  new ObjectIdCollection();
        Point3dCollection thiningPoints = new Point3dCollection(); //疏化点
        TinSurfaceVertex[] vertices;//原始边界里的点

        public shiw_gen_thinSurface()
        {
            InitializeComponent();
        }// shiw_gen_thinSurface()

        public shiw_gen_thinSurface(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_gen_thinSurface>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();
            lbl_thiningInfo.ResetText();
            lbl_surfaceInfo.ResetText();
            lbl_bounds.ResetText();


        }//shiw_gen_thinSurface(Database db, CivilDocument civDoc)

        private void shiw_gen_thinSurface_Load(object sender, EventArgs e)
        {
            SettingsSurface surfaceSettings = m_civDoc.Settings.GetSettings<SettingsSurface>();
            if (surfaceSettings.Distance.Unit.Value.ToString() == "Meter")
            {
                unit_gapX.Text = "米";
                unit_gapY.Text = "米";
                unit = "米";
            }
            else
            {
                unit_gapX.Text = "英尺";
                unit_gapY.Text = "英尺";
                unit = "英尺";
            }

            //曲面情况
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                Autodesk.Civil.DatabaseServices.Surface oSurface =
                    commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Surface>(m_db, oSurfaceId);
                if (oSurface == null) continue;

                if (oSurface is TinSurface)
                {
                    cmbox_surface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                }
            }
            if (surfaceIdsList.Count > 0)
                cmbox_surface.SelectedIndex = 0;

        }//shiw_gen_thinSurface_Load


        //疏化计算
        private void btn_test_Click(object sender, EventArgs e)
        {
            #region 【1】有效性核查
            double gapX = double.Parse(num_gapX.Value.ToString()); //疏化的横向
            double gapY = double.Parse(num_gapY.Value.ToString()); //疏化的纵向间距
            ObjectId Id_surf = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, Id_surf);

            Extents3d surfaceBoundbox = oSurface.Bounds.Value;
            Point3d minP = surfaceBoundbox.MinPoint;
            Point3d maxP = surfaceBoundbox.MaxPoint;
            double boundWidth = Math.Abs(maxP.X - minP.X);
            double boundHeight = Math.Abs(maxP.Y - minP.Y);
            double nL = Math.Ceiling(boundWidth / gapX);
            double nH = Math.Ceiling(boundHeight / gapY);

            if(chk_localBounds.Checked == true) {
                if (vertices.Length == 0)
                {
                    MessageBox.Show("未选择局部边界，请重新选择!!", "Warning",
                                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }


            //if (gapY >= boundHeight)
            //{
            //    MessageBox.Show("疏化Y纵向间距大于曲面高度，错误!", "Warning",
            //                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}
            //#endregion


            //#region 【3】打网格点
            //Point3dCollection thiningPoints = new Point3dCollection();

            //double p2d_x = 0.0;
            //double p2d_y = 0.0;

            //cadHandler.create_new_layer(m_db, m_ed, "拉格朗日质子", 3);
            //int thinPtsOnC3d = 0;
            //for (int j = 0; j < nH; j = j + 1)
            //{
            //    for (int k = 0; k < nL; k = k + 1)
            //    {
            //        p2d_x = minP.X + gapX * k;
            //        p2d_y = minP.Y + gapY * j;
            //        try
            //        {
            //            //判断是否在曲面内
            //            double ptInsideTheSurface = oSurface.FindElevationAtXY(p2d_x, p2d_y);

            //            //添加到疏化点集合
            //            thiningPoints.Add(new Point3d(p2d_x, p2d_y, ptInsideTheSurface));

            //            //绘制到C3D中
            //            //cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, ptInsideTheSurface), "拉格朗日质子", 3, thinPtsOnC3d.ToString());

            //            //有效点数
            //            thinPtsOnC3d++;
            //        }
            //        catch
            //        {
            //        }
            //    }
            //}
            //if (thiningPoints.Count == 0)
            //{
            //    MessageBox.Show("无有 效疏化点，退出\n请重新选择!", "Warning",
            //                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    this.Show();
            //    return;
            //}
            #endregion

            #region【2】新建一个疏化曲面疏化曲面
            string thinningSurfaceName = "疏化" + oSurface.Name + "(" + gapX + "," + gapY + ")" + DateTime.Now.ToString("yyyyMMddHHmmss");
            ObjectId tinSurfaceId = cadHandler.delete_gen_surface(m_db, m_civDoc, thinningSurfaceName);
            TinSurface newSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);
            #endregion

            //【3】两种方式，
            //（1）整个曲面重新生成，Point3dCollection
            //（2）局部删除换成疏化点,IEnumerable<TinSurfaceVertex>
            string info = "";
            if (chk_localBounds.Checked == false)
            {
                #region【3-1】整个曲面重新生成
                double p2d_x = 0.0;
                double p2d_y = 0.0;
                //cadHandler.create_new_layer(m_db, m_ed, "拉格朗日质子", 3);
                for (int j = 0; j < nH; j = j + 1)
                {
                    for (int k = 0; k < nL; k = k + 1)
                    {
                        p2d_x = minP.X + gapX * k;
                        p2d_y = minP.Y + gapY * j;
                        try
                        {
                            //判断是否在曲面内
                            double ptInsideTheSurface = oSurface.FindElevationAtXY(p2d_x, p2d_y);

                            //添加到疏化点集合
                            thiningPoints.Add(new Point3d(p2d_x, p2d_y, ptInsideTheSurface));

                            //绘制到C3D中
                            //cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, ptInsideTheSurface), "拉格朗日质子", 3, thinPtsOnC3d.ToString());
                        }
                        catch
                        {
                        }
                    }
                }

                using (Transaction ts = m_db.TransactionManager.StartTransaction())
                {
                    try
                    {
                        //增加新的点
                        newSurface.AddVertices(thiningPoints);
                        newSurface.StyleId = cadHandler.shiwTri_SufStyleId(m_doc, m_db, m_civDoc, 1);

                        //刷新曲面
                        if (newSurface.IsOutOfDate)
                            newSurface.Rebuild();

                        info = string.Format("\n成功生成曲面: {0} 含{1}个点", thinningSurfaceName, newSurface.Vertices.Count);
                    }
                    catch (System.Exception ex)
                    {
                        info = string.Format("\n生成失败: {0}", ex.Message);
                    }
                    ts.Commit();
                    ts.Dispose();
                }
                #endregion
            }
            else
            {

                #region【3-2】局部疏化
                using (Transaction ts = m_db.TransactionManager.StartTransaction())
                {
                    //[1]打疏化网格
                    Point3dCollection newPoints = new Point3dCollection();
                    foreach (ObjectId id in ids_polyline)
                    {
                        //获取边界
                        Polyline ob = commandHandler.GetOpenObject<Polyline>(m_db, id);

                        //计算网格点是否在边界内
                        Point3dCollection newPoints0 = geomHandler.gen_Pts_inPolygon(ob, gapX, gapY);
                        foreach (Point3d pt in newPoints0) newPoints.Add(pt);
                    }

                    //[2]利用曲面函数再度筛选，因为可能遇到中空的情况
                    //Point3dCollection thiningPoints = new Point3dCollection();
                    foreach (Point3d pt in newPoints)
                    {
                        try
                        {
                            //判断是否在曲面内
                            double ptInsideTheSurface = oSurface.FindElevationAtXY(pt.X, pt.Y);

                            //添加到疏化点集合
                            thiningPoints.Add(new Point3d(pt.X, pt.Y, ptInsideTheSurface));

                            //绘制到C3D中
                            //cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, ptInsideTheSurface), "拉格朗日质子", 3, thinPtsOnC3d.ToString());
                        }
                        catch
                        {
                        }
                    }
                    //[3]生成
                    vertices = oSurface.GetVerticesInsidePolylines(ids_polyline);
                    try
                    {
                        //复制一个新的曲面
                        newSurface.PasteSurface(Id_surf);
                        newSurface.Name = oSurface.Name + "_copy" + DateTime.Now.ToString("yyyyMMddHHmmss");

                        //删除疏化区域的点
                        oSurface.Name = oSurface.Name + "_局部疏化" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        oSurface.DeleteVertices(vertices);

                        //增加新的点
                        oSurface.AddVertices(thiningPoints);
                        oSurface.StyleId = cadHandler.shiwTri_SufStyleId(m_doc, m_db, m_civDoc, 1);

                        //刷新曲面
                        if (oSurface.IsOutOfDate)
                            oSurface.Rebuild();

                        info = string.Format("\n成功生成曲面: {0} 含{1}个点", thinningSurfaceName, oSurface.Vertices.Count);
                    }
                    catch (System.Exception ex)
                    {
                        info = string.Format("\n生成失败: {0}", ex.Message);
                    }
                    ts.Commit();
                    ts.Dispose();
                }
                #endregion
            }

            m_ed.WriteMessage(info);
            MessageBox.Show(info, "Information", MessageBoxButtons.OK, MessageBoxIcon.None);
            Close();
            Dispose();
        }


        private void btn_cancel_Click_1(object sender, EventArgs e)
        {
            //Hide();
            //OpenTextStyleDialogBox();
            //Show();
            Close();
            Dispose();
            m_ed.WriteMessage("已退出'疏化'操作");
        }



        //框选按钮，【作为局部疏化的选项】
        private void button1_Click(object sender, EventArgs e)
        {
            //PromptEntityOptions polylineSel = new PromptEntityOptions("拾取闭合多段线");
            //polylineSel.SetRejectMessage("\n选取失败，请重新闭合多段线");
            //polylineSel.AddAllowedClass(typeof(Polyline), true);
            //PromptEntityResult polylineRst = m_doc.Editor.GetEntity(polylineSel);
            PromptSelectionOptions peo = new PromptSelectionOptions();
            peo.MessageForAdding = "\n选择闭合多段线";
            peo.MessageForRemoval = "\n需选择闭合多段线";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<or"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    //new TypedValue((int)DxfCode.Start, "CIRCLE"),
                    //new TypedValue((int)DxfCode.Start, "ELLIPSE"),
                    //new TypedValue((int)DxfCode.Start, "SPLINE"),
                    new TypedValue((int)DxfCode.Operator, "or>"),
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult per = m_ed.GetSelection(peo, filterType);
            if (per.Status != PromptStatus.OK) return;
            ObjectId[] ids = per.Value.GetObjectIds();


            if (per.Status == PromptStatus.OK)
            {
                //更改ObjectId[]到ObjectIdCollection
                ids_polyline.Clear();
                foreach (ObjectId id in ids) ids_polyline.Add(id);
                lbl_bounds.Text = "已选择" + ids_polyline.Count + "条边界";

                //计算疏化点
                infoReset();
            }
        }//button1_Click


        //输入变化引起界面提示文字的变化
        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {
            infoReset();
        }

        private void num_gapX_ValueChanged(object sender, EventArgs e)
        {
            infoReset();
        }

        private void num_gapY_ValueChanged_1(object sender, EventArgs e)
        {
            infoReset();
        }


        private void infoReset()
        {
            double gapX = double.Parse(num_gapX.Value.ToString()); //疏化的横向
            double gapY = double.Parse(num_gapY.Value.ToString()); //疏化的纵向间距
            ObjectId Id_surf = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, Id_surf);
            Extents3d surfaceBoundbox = oSurface.Bounds.Value;
            Point3d minP = surfaceBoundbox.MinPoint;
            Point3d maxP = surfaceBoundbox.MaxPoint;
            double boundWidth = Math.Abs(maxP.X - minP.X);
            double boundHeight = Math.Abs(maxP.Y - minP.Y);
            lbl_surfaceInfo.Text = "曲面宽：" + boundWidth.ToString("0.0") + unit
                                             + "；高：" + boundHeight.ToString("0.0") + unit 
                                             +"；含"+oSurface.Vertices.Count+"个点";
            string info = "";
            thiningPoints.Clear();

            if (chk_localBounds.Checked == true && ids_polyline.Count != 0)
            {
                //[1]计算边界里的vertices
                vertices = oSurface.GetVerticesInsidePolylines(ids_polyline);

                //[2]替换点
                Point3dCollection newPoints = new Point3dCollection();
                foreach (ObjectId id in ids_polyline)
                {
                    //获取边界
                    Polyline ob = commandHandler.GetOpenObject<Polyline>(m_db, id);

                    //计算网格点是否在边界内
                    Point3dCollection newPoints0 = geomHandler.gen_Pts_inPolygon(ob, gapX, gapY);
                    foreach (Point3d pt in newPoints0) newPoints.Add(pt);
                }
                //[3]分析统计
                info = string.Format("界内原有{0}个点\n 拟替换为共{1}个点\n 疏化后曲面共{2}个点",
                                                vertices.Length,
                                                newPoints.Count,
                                                oSurface.Vertices.Count - vertices.Length + newPoints.Count);
            }
            else
            {
                //整个曲面疏化
                //Point3dCollection thiningPoints = new Point3dCollection();
                double nL = Math.Ceiling(boundWidth / gapX);
                double nH = Math.Ceiling(boundHeight / gapY);

                info = "水平网格点" + nL + "个\n纵向网格点" + nH + "个\n"
                                  + "拟疏化为" + nL* nH + "个点";
            }

            lbl_thiningInfo.Text = info;
        }




        private void chk_localBounds_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_localBounds.Checked == true)
            {
                btn_bounds.Visible = true;
                lbl_bounds.Visible = true;
            }
            else
            {
                btn_bounds.Visible = false;
                lbl_bounds.Visible = false;
            }
            infoReset();
        }
    }





}
