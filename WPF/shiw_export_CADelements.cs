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
using Shiw.Widget.ProgressBar;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_CADelements : Form
    {
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        ObjectIdCollection ids_DBText = new ObjectIdCollection();
        ObjectIdCollection ids_MText = new ObjectIdCollection();
        ObjectIdCollection ids_Line = new ObjectIdCollection();
        ObjectIdCollection ids_Polyline = new ObjectIdCollection();
        ObjectIdCollection ids_Spline = new ObjectIdCollection();
        ObjectIdCollection ids_Arc = new ObjectIdCollection();
        ObjectIdCollection ids_Circle = new ObjectIdCollection();
        ObjectIdCollection ids_Ellipse = new ObjectIdCollection();
        ObjectIdCollection ids_BlockRefs = new ObjectIdCollection();

        List<ObjectId> txtListIds = new List<ObjectId>();
        List<ObjectId> lineListIds = new List<ObjectId>();

        public shiw_export_CADelements()
        {
            InitializeComponent();
        }// shiw_export_CADelements()

        public shiw_export_CADelements(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_rotate_riverMP>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            txtListIds.Clear();
            lineListIds.Clear();
        }//shiw_export_CADelements(Database db, CivilDocument civDoc)

        private void shiw_export_CADelements_Load(object sender, EventArgs e)
        {
            resetAll();
            //if (m_civDoc.GetAlignmentIds().Count > 0)
            //{
            //    cmbox_alignment.SelectedIndex = 0;
            //}
        }//shiw_export_CADelements

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {}//cmbox_alignment_SelectedIndexChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'导出CAD元素'操作");
        }

        private void resetAll()
        {
            ids_DBText.Clear();
            ids_MText.Clear();
            ids_Line.Clear();
            ids_Polyline.Clear();
            ids_Spline.Clear();
            ids_Arc.Clear();
            ids_Circle.Clear();
            ids_Ellipse.Clear();
            ids_BlockRefs.Clear();

            msg_line.ResetText();
            msg_pline.ResetText();
            msg_spline.ResetText();
            msg_arc.ResetText();
            msg_circle.ResetText();
            msg_ellipse.ResetText();
            msg_text.ResetText();
            msg_blockRefs.ResetText();
            msg_total.ResetText();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            #region【1】生成表格
            System.Data.DataTable dt1 = new System.Data.DataTable("CADInfo");
            dt1.Columns.Add("类型");//1
            dt1.Columns.Add("特性");//2
            dt1.Columns.Add("属性");//3
            dt1.Columns.Add("图层");//4
            dt1.Columns.Add("备注");//5
            dt1.Columns.Add("几何");//6

            string constructMethod = "各类型的构造方法如下：\n"
                                    + "（1）直线：两点\n"
                                    + "（2）多段线：多个连续点，弧线或圆弧等混合线形将被细分拆解。闭合区内的多个文字将用英文分号隔开，多行文字用'<换行>'标识\n"
                                    + "（3）样条曲线：细分后的多个连续点。闭合区内的多个文字将用英文分号隔开，多行文字用'<换行>'标识\n"
                                    + "（4）圆弧：细分后的多个连续点，每9度一个点。\n"
                                    + "（5）圆：细分后的多个连续点，60+个点。闭合区内的多个文字将用英文分号隔开，多行文字用'<换行>'标识\n"
                                    + "（6）椭圆：细分后的多个连续点，60+个点。闭合区内的多个文字将用英文分号隔开，多行文字用'<换行>'标识\n"
                                    + "（7）文本：坐标点、文字, 多行文字用'<换行>'标识\n";
            DataRow dataRow1 = dt1.NewRow();
            dataRow1[0] = constructMethod;
            dt1.Rows.Add(dataRow1);
            #endregion

            #region【2】提取要素
            string precision = "0.000000";//坐标精度，小数点后6位，因为可能是经纬度

            #region 2-1直线
            if (chk_line.Checked == true)
            {
                
                foreach (ObjectId id in ids_Line)
                {
                    Line ob1 = commandHandler.GetOpenObject<Line>(m_db, id);

                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "Line";//1-类型
                    dataRow[1] = "";//2-特性
                    dataRow[2] = "";//3-属性
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = "";//5-备注
                    dataRow[5] = ob1.StartPoint.X.ToString(precision) + " " 
                                + ob1.StartPoint.Y.ToString(precision) + " " 
                                + ob1.StartPoint.Z.ToString(precision) + ";"
                                + ob1.EndPoint.X.ToString(precision) + " " 
                                + ob1.EndPoint.Y.ToString(precision) + " " 
                                + ob1.EndPoint.Z.ToString(precision);
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #region 2-2 多段线
            if (chk_pline.Checked == true)
            {
                foreach (ObjectId id in ids_Polyline)
                {
                    Object ob = commandHandler.GetOpenObject<Object>(m_db, id);
                    Polyline ob1 = commandHandler.GetOpenObject<Polyline>(m_db, id);
                    List<Point3d> pl_pts = new List<Point3d>();

                    //获取所有的点
                    Point3dCollection p3d0 = new Point3dCollection();
                    //Point3dCollection p3d = new Point3dCollection();
                    //ob1.GetStretchPoints(p3d);
                    string longstring = "";

                    int nseg = ob1.NumberOfVertices - 1;//有可能是合成多段线（多段线+圆弧）
                    longstring = longstring + ob1.StartPoint.X.ToString(precision) + " " + ob1.StartPoint.Y.ToString(precision) + " " + ob1.StartPoint.Z.ToString(precision) + ";";
                    pl_pts.Add(ob1.StartPoint);
                    for (int iSeg = 0; iSeg < nseg; iSeg = iSeg + 1)
                    {
                        SegmentType segType = ob1.GetSegmentType(iSeg);
                        
                        //Line增加End点即可
                        if (segType == SegmentType.Line)
                        {
                            Point3d p = ob1.GetLineSegmentAt(iSeg).EndPoint;
                            longstring = longstring + p.X.ToString(precision) + " " + p.Y.ToString(precision) + " " + p.Z.ToString(precision) + ";";
                            pl_pts.Add(p);
                        }
                        //Arc则需
                        else if (segType == SegmentType.Arc)
                        {
                            double startParam = ob1.GetParameterAtPoint(ob1.GetArcSegmentAt(iSeg).StartPoint);
                            double endParam = ob1.GetParameterAtPoint(ob1.GetArcSegmentAt(iSeg).EndPoint);
                            for (double j = startParam; j < endParam; j = j + 0.1)
                            {
                                //Arc是按照10%的比例切割加点的
                                Point3d pt = ob1.GetPointAtParameter(j);
                                longstring = longstring + pt.X.ToString(precision) + " " + pt.Y.ToString(precision) + " " + pt.Z.ToString(precision) + ";";
                                pl_pts.Add(pt);
                            }

                            Point3d pt1 = ob1.GetArcSegmentAt(iSeg).EndPoint;
                            longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision) + ";";
                            pl_pts.Add(pt1);
                        }
                    }

                    //if (longstring.Last().ToString() == ";")//删除最后一个文字符号
                    //{
                    //    longstring = longstring.Remove(longstring.Length - 1, 1);
                    //}

                    //切割过长数据（csv中不需要）
                    //int nLong_seg = (int)(longstring.Length / 32767) + 1;
                    //List<string> segments = new List<string>();
                    //string[] allPts = Regex.Split(longstring.Trim(), "\\s+|;", RegexOptions.IgnoreCase);
                    //int nPts = allPts.Length;
                    //int eachSegNo = nPts / nLong_seg;

                    //for (int iPt = 0; iPt < nLong_seg; iPt = iPt + 1)
                    //{
                    //    string newLine = "";
                    //    for (int eachSegStart = iPt * eachSegNo; eachSegStart < (iPt + 1) * eachSegNo; eachSegStart = eachSegStart + 1)
                    //    {
                    //        if (eachSegStart >= nPts) break;
                    //        newLine = newLine + allPts[eachSegStart] + ";";
                    //    }
                    //    if (newLine.Last().ToString() == ";") newLine = newLine.Remove(newLine.Length - 1, 1);
                    //    segments.Add(newLine);
                    //}

                    //存储到数据库
                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "PolyLine";//1-类型

                    //闭合
                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                    {
                        dataRow[1] = "Closed";//2-特性

                        if (chk_text_match_ClosedRegion.Checked == true)
                        {
                            //计算其中是否有文字
                            List<string> inTexts = findIndsideText(pl_pts);
                            string fillin = "";
                            foreach (string inText in inTexts)
                                fillin = fillin + inText + ";";
                            dataRow[2] = fillin.Replace("\r\n", "<换行>");//3-属性
                        }
                    }

                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = ob1.Area;//5-备注
                    dataRow[5] = longstring;//6-几何
                    dt1.Rows.Add(dataRow);
                }
            }

            #endregion

            #region 2-3样条曲线
            if (chk_spline.Checked == true)
            {
                int spl_preci = Convert.ToInt32(num_Spline_precision.Value);
                foreach (ObjectId id in ids_Spline)
                {
                    Spline ob1 = commandHandler.GetOpenObject<Spline>(m_db, id);
                    Point3dCollection p3d = new Point3dCollection();
                    Curve c = ob1.ToPolylineWithPrecision(spl_preci, false, true);
                    c.GetStretchPoints(p3d);

                    string longstring = "";
                    for (int i = 0; i < p3d.Count; i = i + 1)
                    {
                        Point3d p = p3d[i];
                        longstring = longstring + p.X.ToString(precision) + " " + p.Y.ToString(precision) + " " + p.Z.ToString(precision) + ";";
                    }

                    //存储到数据库
                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "SPline";//1-类型

                    //闭合
                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                    {
                        dataRow[1] = "Closed";//2-特性

                        if (chk_text_match_ClosedRegion.Checked == true)
                        {
                            //计算其中是否有文字
                            List<string> inTexts = findIndsideText(p3d);
                            string fillin = "";
                            foreach (string inText in inTexts)
                                fillin = fillin + inText + ";";
                            dataRow[2] = fillin.Replace("\r\n", "<换行>");//3-属性
                        }
                    }

                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = ob1.Area;//5-备注
                    dataRow[5] = longstring;//6-几何
                    dt1.Rows.Add(dataRow);

                }
            }
            #endregion

            #region 2-4圆弧
            if (chk_arc.Checked == true)
            {
                foreach (ObjectId id in ids_Arc)
                {
                    Arc ob1 = commandHandler.GetOpenObject<Arc>(m_db, id);
                    string longstring = "";

                    //以每隔0.1增量的方式切割加点
                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        longstring = longstring + pt.X.ToString(precision) + " " + pt.Y.ToString(precision) + " " + pt.Z.ToString(precision) + ";";
                    }

                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision);

                    //以起点、中点、终点的形式
                    //Point3d pt1 = ob1.GetPointAtParameter(ob1.StartParam);
                    //longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision)+";";
                    //pt1 = ob1.GetPointAtParameter(0.5 * (ob1.StartParam + ob1.EndParam));
                    //longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision)+";";
                    //pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    //longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision);

                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "Arc";//1-类型
                    dataRow[1] = "";//2-特性
                    dataRow[2] = "";//3-属性
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = ob1.Area;//5-备注
                    dataRow[5] = longstring;
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #region 2-5圆
            if (chk_circle.Checked == true)
            {
                foreach (ObjectId id in ids_Circle)
                {
                    Circle ob1 = commandHandler.GetOpenObject<Circle>(m_db, id);

                    List<Point3d> pt3ds = new List<Point3d>();
                    string longstring = "";

                    //以每9°一个点的方式提取
                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        pt3ds.Add(pt);
                        longstring = longstring + pt.X.ToString(precision) + " " + pt.Y.ToString(precision) + " " + pt.Z.ToString(precision) + ";";
                    }
                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision);

                    //以圆心半径的方式提取
                    //longstring = longstring + ob1.Center.X.ToString(precision) + " " + ob1.Center.Y.ToString(precision) + " " + ob1.Center.Z.ToString(precision) + ";";
                    //longstring = longstring + ob1.Radius.ToString(precision);

                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "Circle";//1-类型
                    //闭合
                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                    {
                        dataRow[1] = "Closed";//2-特性

                        if (chk_text_match_ClosedRegion.Checked == true)
                        {
                            //计算其中是否有文字
                            List<string> inTexts = findIndsideText(pt3ds);
                            string fillin = "";
                            foreach (string inText in inTexts)
                                fillin = fillin + inText + ";";
                            dataRow[2] = fillin.Replace("\r\n", "<换行>");//3-属性
                        }
                    }
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = ob1.Area;//5-备注
                    dataRow[5] = longstring;
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #region 2-6椭圆
            if (chk_ellipse.Checked == true)
            {
                foreach (ObjectId id in ids_Ellipse)
                {
                    Ellipse ob1 = commandHandler.GetOpenObject<Ellipse>(m_db, id);

                    List<Point3d> pt3ds = new List<Point3d>();
                    string longstring = "";
                    //以每9°一个点的方式提取
                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        pt3ds.Add(pt);
                        longstring = longstring + pt.X.ToString(precision) + " " + pt.Y.ToString(precision) + " " + pt.Z.ToString(precision) + ";";
                    }
                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + " " + pt1.Y.ToString(precision) + " " + pt1.Z.ToString(precision);

                    //以圆心半径的方式提取
                    //longstring = longstring + ob1.Center.X.ToString(precision) + " " + ob1.Center.Y.ToString(precision) + " " + ob1.Center.Z.ToString(precision) + ";";
                    //longstring = longstring + ob1.MajorRadius.ToString(precision)+";";
                    //longstring = longstring + ob1.MinorRadius.ToString(precision);

                    DataRow dataRow = null;
                    dataRow = dt1.NewRow();
                    dataRow[0] = "Ellipse";//1-类型
                    //闭合
                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                    {
                        dataRow[1] = "Closed";//2-特性

                        if (chk_text_match_ClosedRegion.Checked == true)
                        {
                            //计算其中是否有文字
                            List<string> inTexts = findIndsideText(pt3ds);
                            string fillin = "";
                            foreach (string inText in inTexts)
                                fillin = fillin + inText + ";";
                            dataRow[2] = fillin.Replace("\r\n", "<换行>");//3-属性
                        }
                    }
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = ob1.Area;//5-备注
                    dataRow[5] = longstring;
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #region 2-7 文字
            if (chk_text.Checked == true)
            {
                DataRow dataRow = null;
                foreach (ObjectId id in ids_DBText)
                {
                    DBText ob1 = commandHandler.GetOpenObject<DBText>(m_db, id);
                    dataRow = dt1.NewRow();
                    dataRow[0] = "Text";//1-类型
                    dataRow[1] = "单行";//2-特性
                    dataRow[2] = ob1.TextString;//3-属性
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = "";//5-备注
                    dataRow[5] = ob1.Position.X.ToString(precision) + " "
                                + ob1.Position.Y.ToString(precision) + " "
                                + ob1.Position.Z.ToString(precision);
                    dt1.Rows.Add(dataRow);
                }

                foreach (ObjectId id in ids_MText)
                {
                    MText ob1 = commandHandler.GetOpenObject<MText>(m_db, id);

                    dataRow = dt1.NewRow();
                    dataRow[0] = "Text";//1-类型
                    dataRow[1] = "多行";//2-特性
                    dataRow[2] = ob1.Text.Replace("\r\n", "<换行>");//3-属性
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = "";//5-备注
                    dataRow[5] = ob1.Location.X.ToString(precision) + " "
                                + ob1.Location.Y.ToString(precision) + " "
                                + ob1.Location.Z.ToString(precision);
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #region 2-8 块体
            if (chk_blockRef.Checked == true)
            {
                DataRow dataRow = null;
                foreach (ObjectId id in ids_BlockRefs)
                {
                    BlockReference ob1 = commandHandler.GetOpenObject<BlockReference> (m_db, id);
                    dataRow = dt1.NewRow();
                    dataRow[0] = "BlockReference";//1-类型
                    dataRow[1] = "";//2-特性
                    dataRow[2] = ob1.Name;//3-属性
                    dataRow[3] = ob1.Layer;//4-图层
                    dataRow[4] = "";//5-备注
                    dataRow[5] = ob1.Position.X.ToString(precision) + " "
                                + ob1.Position.Y.ToString(precision) + " "
                                + ob1.Position.Z.ToString(precision);
                    dt1.Rows.Add(dataRow);
                }
            }
            #endregion

            #endregion

            #region【3】设置输出路径
            string strFileName = Path.GetDirectoryName(m_db.Filename) + "//"
                                    + Path.GetFileNameWithoutExtension(m_db.Filename)
                                    + "-CAD元素" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv";
            if (dt1.Rows.Count > 0)
            {
                IOHandler.NPOI_export_Datatable2CSV(dt1, strFileName);
            }
            #endregion


            string info = "完成'导出CAD元素'操作,导出路径为：\n" + strFileName;
            DialogResult result = MessageBox.Show(info, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            m_ed.WriteMessage("\n" +info);
            Close();         
        }//btn_ok_Click
        
        //寻找内部点
        private List<string> findIndsideText(List<Point3d> polygonPts)
        {
            List<string> stringList = new List<string>();
            foreach (ObjectId id in ids_DBText)
            {
                DBText ob1 = commandHandler.GetOpenObject<DBText>(m_db, id);
                if (geomHandler.Check_PointInsidePolygon(polygonPts, ob1.Position))
                    stringList.Add(ob1.TextString);
            }
            foreach (ObjectId id in ids_MText)
            {
                MText ob1 = commandHandler.GetOpenObject<MText>(m_db, id);
                if (geomHandler.Check_PointInsidePolygon(polygonPts, ob1.Bounds.Value.MaxPoint))
                    stringList.Add(ob1.Text);
            }
            return stringList;
        }

        //寻找内部点
        private List<string> findIndsideText(Point3dCollection polygonPts0)
        {
            List<Point3d> polygonPts = new List<Point3d>();
            foreach (Point3d pt in polygonPts0) polygonPts.Add(pt);

            List<string> stringList = new List<string>();
            foreach (ObjectId id in ids_DBText)
            {
                DBText ob1 = commandHandler.GetOpenObject<DBText>(m_db, id);
                if (geomHandler.Check_PointInsidePolygon(polygonPts, ob1.Position))
                    stringList.Add(ob1.TextString);
            }
            foreach (ObjectId id in ids_MText)
            {
                MText ob1 = commandHandler.GetOpenObject<MText>(m_db, id);
                if (geomHandler.Check_PointInsidePolygon(polygonPts, ob1.Bounds.Value.MaxPoint))
                    stringList.Add(ob1.Text);
            }
            return stringList;
        }

        //框选按钮
        private void btn_select_Click(object sender, EventArgs e)
        {
            resetAll();

            PromptSelectionOptions peo = new PromptSelectionOptions();
            peo.MessageForAdding = "\n选择要输出的线、文字、数字";
            peo.MessageForRemoval = "\n需选择线、文字、数字";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<or"),
                    new TypedValue((int)DxfCode.Start, "TEXT"),
                    new TypedValue((int)DxfCode.Start, "MTEXT"),
                    new TypedValue((int)DxfCode.Start, "LINE"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    new TypedValue((int)DxfCode.Start, "ARC"),
                    new TypedValue((int)DxfCode.Start, "CIRCLE"),
                    new TypedValue((int)DxfCode.Start, "ELLIPSE"),
                    new TypedValue((int)DxfCode.Start, "SPLINE"),
                    new TypedValue((int)DxfCode.Start, "INSERT"),
                    new TypedValue((int)DxfCode.Operator, "or>"),
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult per = m_ed.GetSelection(peo, filterType);
            if (per.Status != PromptStatus.OK) return;
            ObjectId[] ids = per.Value.GetObjectIds();


            foreach (ObjectId id in ids)
            {
                Object ob = commandHandler.GetOpenObject<Object>(m_db, id);

                //文字
                if (ob.GetType() == typeof(DBText))
                {
                    DBText ob1 = commandHandler.GetOpenObject<DBText>(m_db, id);
                    ids_DBText.Add(id);
                }
                if (ob.GetType() == typeof(MText))
                {
                    DBText ob1 = commandHandler.GetOpenObject<DBText>(m_db, id);
                    ids_MText.Add(id);
                }
                //直线
                else if (ob.GetType() == typeof(Line))
                {
                    Line ob1 = commandHandler.GetOpenObject<Line>(m_db, id);
                    ids_Line.Add(id);
                }
                //多段线
                else if (ob.GetType() == typeof(Polyline))
                {
                    Polyline ob1 = commandHandler.GetOpenObject<Polyline>(m_db, id);
                    ids_Polyline.Add(id);
                }
                //样条曲线
                else if (ob.GetType() == typeof(Spline))
                {
                    Spline ob1 = commandHandler.GetOpenObject<Spline>(m_db, id);
                    ids_Spline.Add(id);
                }
                // 圆弧
                else if (ob.GetType() == typeof(Arc))
                {
                    Arc ob1 = commandHandler.GetOpenObject<Arc>(m_db, id);
                    ids_Arc.Add(id);
                }
                //圆形
                else if (ob.GetType() == typeof(Circle))
                {
                    Circle ob1 = commandHandler.GetOpenObject<Circle>(m_db, id);
                    ids_Circle.Add(id);
                }
                //椭圆
                else if (ob.GetType() == typeof(Ellipse))
                {
                    Ellipse ob1 = commandHandler.GetOpenObject<Ellipse>(m_db, id);
                    ids_Ellipse.Add(id);
                }
                //块
                else if (ob.GetType() == typeof(BlockReference))
                {
                    BlockReference ob1 = commandHandler.GetOpenObject<BlockReference>(m_db, id);
                    ids_BlockRefs.Add(id);
                }
            }

            //输出显示
            if (ids_Line.Count != 0) msg_line.Text = "含" + ids_Line.Count + "条直线";
            if (ids_Polyline.Count != 0) msg_pline.Text = "含" + ids_Polyline.Count + "条多段线";
            if (ids_Spline.Count != 0) msg_spline.Text = "含" + ids_Spline.Count + "条样条曲线";
            if (ids_Arc.Count != 0) msg_arc.Text = "含" + ids_Arc.Count + "个圆弧";
            if (ids_Circle.Count != 0) msg_circle.Text = "含" + ids_Circle.Count + "个圆";
            if (ids_Ellipse.Count != 0) msg_line.Text = "含" + ids_Ellipse.Count + "个椭圆";
            if (ids_DBText.Count != 0 || ids_MText.Count != 0) msg_text.Text = "含" + ids_DBText.Count + "个单行文字，" + ids_MText.Count + "个多行文字";
            if (ids_BlockRefs.Count != 0) msg_blockRefs.Text = "含" + ids_BlockRefs.Count + "个块";
        }//btn_select_Click

        //按键变化
        private void chk_line_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_line.Checked == true)
                msg_line.ForeColor = System.Drawing.Color.Red;
            else
                msg_line.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_pline_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_pline.Checked == true)
                msg_pline.ForeColor = System.Drawing.Color.Red;
            else
                msg_pline.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_spline_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_spline.Checked == true)
            {
                msg_spline.ForeColor = System.Drawing.Color.Red;
                num_Spline_precision.Enabled = true;
            }
            else
            {
                msg_spline.ForeColor = System.Drawing.Color.LightGray;
                num_Spline_precision.Enabled = false;
            }

        }

        private void chk_arc_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_arc.Checked == true)
                msg_arc.ForeColor = System.Drawing.Color.Red;
            else
                msg_arc.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_circle_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_circle.Checked == true)
                msg_circle.ForeColor = System.Drawing.Color.Red;
            else
                msg_circle.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_ellipse_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_ellipse.Checked == true)
                msg_ellipse.ForeColor = System.Drawing.Color.Red;
            else
                msg_ellipse.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_text_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_text.Checked == true)
                msg_text.ForeColor = System.Drawing.Color.Red;
            else
                msg_text.ForeColor = System.Drawing.Color.LightGray;
        }

        private void chk_blockRef_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_blockRef.Checked == true)
                msg_blockRefs.ForeColor = System.Drawing.Color.Red;
            else
                msg_blockRefs.ForeColor = System.Drawing.Color.LightGray;
        }
    }
}
