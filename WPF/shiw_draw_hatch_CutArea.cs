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
using civSurface = Autodesk.AutoCAD.DatabaseServices.Surface;
using System.Linq;

namespace shiw_C3D.WPF
{
    public partial class shiw_draw_hatch_CutArea : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        ObjectIdCollection solidIds = new ObjectIdCollection();
        Color color = null;

        CivilDocument m_civDoc;
        Document m_doc;
        Database m_db;
        Editor m_ed;

        string unit_Dist;
        string unit_Area;
        string unit_Volu;

        public shiw_draw_hatch_CutArea()
        {
            InitializeComponent();
        }// shiw_hatch_CutArea()

        public shiw_draw_hatch_CutArea(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_hatch_CutArea>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 

            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();

            SettingsGeneral docSettings = m_civDoc.Settings.GetSettings<SettingsGeneral>();
            unit_Dist = docSettings.Distance.Unit.Value.ToString();
            unit_Area = docSettings.Area.Unit.Value.ToString();
            unit_Volu = docSettings.Volume.Unit.Value.ToString();

            if (unit_Dist == "Meter") unit_Dist = "m";
            if (unit_Area == "SquareMeter") unit_Area = "㎡";
            if (unit_Volu == "CubicMeter") unit_Volu = "m³";


        }//shiw_hatch_CutArea(db,dic,ed)

        private void shiw_draw_hatch_CutArea_Load(object sender, EventArgs e)
        {
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                try
                {
                    TinVolumeSurface oSurface = commandHandler.GetOpenObject<TinVolumeSurface>(m_db, oSurfaceId);
                    cmbox_surface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                }
                catch
                {
                    continue;
                }
            }
            if (surfaceIdsList.Count > 0)
                cmbox_surface.SelectedIndex = 0;

        }//shiw_hatch_CutArea

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'曲面指定区域打阴影'操作");
        }

        private void sample_select_Click(object sender, EventArgs e)
        {
            //【1】选取试点单元
            PromptEntityOptions peo = new PromptEntityOptions("拾取提取的曲面高程色块：");
            peo.SetRejectMessage("\n请选择高程色块。 二维色块、三维色块、网格面均可");
            peo.AddAllowedClass(typeof(Solid), true);
            peo.AddAllowedClass(typeof(Face), true);
            peo.AddAllowedClass(typeof(Hatch), true);
            PromptEntityResult per = m_ed.GetEntity(peo);

            ObjectId slcEntityId = ObjectId.Null;
            if (per.Status == PromptStatus.OK)
                slcEntityId = per.ObjectId;
            else
                return;


            //【2】执行任务 计算填充删除
            Object tri = commandHandler.GetWriteObject<Object>(m_db, slcEntityId);
            Type slcType = tri.GetType();

            if (slcType == typeof(Solid))
            {
                //[0]Get the entity
                Solid solidExample = commandHandler.GetWriteObject<Solid>(m_db, slcEntityId);
                color = solidExample.Color;

                //[1]FIND all solids
                //System.Windows.Forms.MessageBox.Show("网格较密时，可能耗时较长...\n请耐心等待", "Information");
                solidIds = cadHandler.Find_AllSolid(m_doc, m_db, color);
            }
            lbl_rst.Text = "颜色值：" + color.ToString() + ";\n" +
                           "色块数：" + solidIds.Count.ToString();



        }//btn_ok_Click


        private void btn_ok2_Click_1(object sender, EventArgs e)
        {
            //资料来源 https://0x9.me/GQT1h
            if (solidIds.Count > 2000)
            {
                MessageBox.Show("面数超过2000时，耗时较长...\n 6万个面约需15分钟\n请耐心等待~ ", "Information");
            }


            #region [1]data checking
            //if (cmbox_surface.Items.Count <= 0)
            //{
            //    DialogResult result = MessageBox.Show("缺少必要的 体积曲面\n请使用体积面板至少生成一个体积曲面!", "Warning",
            //                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}

            if(solidIds.Count == 0)
            {
                DialogResult result = MessageBox.Show("未选中有效的色块\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            #endregion

            //[2]create all polylines
            ObjectIdCollection polyLineIds = cadHandler.Draw_PolylinesFrom_SolidHatch(m_doc, m_db, solidIds);

            //[3]create temp Surface by those polylines
            ObjectId surfaceId = cadHandler.createSurface_from_polygons(m_db, m_civDoc, polyLineIds);
            TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, surfaceId);
            ObjectIdCollection surfaceBoundariesIds = oSurface.ExtractBorder(SurfaceExtractionSettingsType.Model);

            //[4]HATCH all solids
            cadHandler.hatchObjects(m_doc, m_db, surfaceBoundariesIds, color);
            //ebimHandler.hatchObjects(ids, color);

            //[5]DELETE original solids
            cadHandler.deleteObjects(m_doc, m_db, solidIds);
            cadHandler.deleteObjects(m_doc, m_db, polyLineIds);
            cadHandler.deleteObject(m_doc, m_db, surfaceId);

            Close();
            m_ed.WriteMessage("已完成");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            m_ed.WriteMessage("RFRESHPROJECT ");
            Hide();
            DateTime t0 = DateTime.Now;

            #region[1]√选择体积曲面oSurface，用于计算超挖
            ObjectId oSurfaceid = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinVolumeSurface oSurface = commandHandler.GetOpenObject<TinVolumeSurface>(m_db, oSurfaceid);
            #endregion
            DateTime t1 = DateTime.Now;
            m_ed.WriteMessage("\n01、选择体积曲面：" + (t1 - t0).ToString() + "\n");

            #region[2]√新建一个Tin曲面cutfillSurface_paste，把体积曲面贴上去以获取triangles
            ObjectId cutfillSurfaceid = TinSurface.Create(m_db, "cutfill" + DateTime.Now.ToString("YYYYMMddHHmmss"));
            TinSurface cutfillSurface_paste = commandHandler.GetWriteObject<TinSurface>(m_db, cutfillSurfaceid);
            cutfillSurface_paste.PasteSurface(oSurfaceid);
            #endregion
            DateTime t2 = DateTime.Now;
            m_ed.WriteMessage("02、粘贴体积曲面：" + (t2 - t1).ToString() + "\n");

            #region[3]√表示方法：用曲面sytle显示开挖三角形，红色，用于比对【即C3D计算的开挖区】
            //ObjectId shiwCutFill_Sytle_id = cadHandler.shiwCutFill_SurfStyleId(m_doc, m_db,m_civDoc);
            //cutfillSurface_paste.StyleId = shiwCutFill_Sytle_id;

            ////调整颜色样式，+0-
            //SurfaceAnalysisElevationData[] cut_fill_Scheme = new SurfaceAnalysisElevationData[2];
            //cut_fill_Scheme[0] = new SurfaceAnalysisElevationData(cutfillSurface_paste.GetGeneralProperties().MinimumElevation, -0.0000001,
            //                                                      Color.FromColorIndex(ColorMethod.ByAci, 1));
            //cut_fill_Scheme[1] = new SurfaceAnalysisElevationData(0.0, cutfillSurface_paste.GetGeneralProperties().MaximumElevation,
            //                                                      Color.FromColorIndex(ColorMethod.ByAci, 250));
            //cadHandler.setSurfaceElevation(m_doc, m_db, cutfillSurfaceid, cut_fill_Scheme);
            #endregion
            DateTime t3 = DateTime.Now;
            m_ed.WriteMessage("03、设置挖填样式：" + (t3 - t2).ToString() + "\n");

            #region [4]√获取C3D的点和面信息
            shiwPoint[] allPts = cadHandler.getSurfacePts(cutfillSurface_paste.Vertices);
            shiwTriangle[] allTris = cadHandler.getSurfaceTris(cutfillSurface_paste.Triangles);
            #endregion
            m_ed.WriteMessage("\n点数：" + allPts.Length   + "面数：" + allTris.Length + "\n");
            DateTime t4 = DateTime.Now;
            m_ed.WriteMessage("04、【API】点面信息：" + (t4 - t3).ToString() + "\n");

            #region[5]√遍历切割，点面扩容
            //设置切割水位
            double wtlevel = 0.0;

            //删除高于水位的三角形
            List<int> toDeleteTris = new List<int>();
            for (int i =  0; i < allTris.Length; i = i + 1)
            {
                //遍历三角形
                shiwTriangle t = allTris[i];
                if (t == null) continue;

                //提取z值
                double min = allPts[t.ip1].Location.Z;
                if (allPts[t.ip2].Location.Z < min) min = allPts[t.ip2].Location.Z;
                if (allPts[t.ip3].Location.Z < min) min = allPts[t.ip3].Location.Z;

                //删除高于指定高程（wtlevel = 0.0m）的三角形
                if (min >= wtlevel || Math.Abs(min - wtlevel) < 1e-6)
                    allTris[i] = null;//不符合要求的，直接设置null
            }

            #region 数学切割
            //有效三角形的切割计算
            PlanarEntity plane0 = new Plane(new Point3d(0, 0, wtlevel), new Vector3d(0, 0, 1));//设置切割平面
            //http://help.autodesk.com/view/OARX/2019/ENU/?guid=OREFNET-__OVERLOADED_Plane_Autodesk_AutoCAD_Geometry_Plane

            List<shiwPoint> addedPts = new List<shiwPoint>(); //新增点集
            List<shiwTriangle> addedTris = new List<shiwTriangle>(); //新增面集
            int newPtNo = allPts.Length - 1; // p3ds.Select(g => g.No).Max(); //最大点号
            for (int i = 0; i < allTris.Length; i = i + 1)
            {
                //遍历三角形
                shiwTriangle t = allTris[i];
                if (t == null) continue;

                //pmax pmid pmin 区分方法1
                List<shiwPoint> pList = new List<shiwPoint>() { allPts[t.ip1], allPts[t.ip2], allPts[t.ip3] };
                List<double> zList = pList.Select(g => g.Location.Z).ToList();

                if (zList.Max() <= wtlevel || Math.Abs(zList.Max() - wtlevel) < 1e-6) continue; //全部小于wtLevel，不用切割

                //给三个点排序
                int max = zList.IndexOf(zList.Max());//最大值
                int min = zList.IndexOf(zList.Min());//最小值

                shiwPoint pmax = pList[max];
                shiwPoint pmin = pList[min];
                pList.Remove(pmax); pList.Remove(pmin);
                shiwPoint pmid = pList[0];

                //对三种情况进行操作
                if (pmid.Location.Z == 0.0 || Math.Abs(pmid.Location.Z - wtlevel) < 1e-6)
                {
                    //[1]+0- ，增加1个点和0个三角形
                    update_TriPt_Info(i, pmax, pmin, wtlevel, ref allTris, ref allPts, ref addedTris, ref addedPts, ref newPtNo);
                }
                
                else if (pmid.Location.Z > 0.0)
                {
                    //[2]++-类似 ，增加2个点和0个三角形
                    update_TriPt_Info(i, pmax, pmin, wtlevel,ref allTris, ref allPts,ref addedTris, ref addedPts, ref newPtNo);
                    update_TriPt_Info(i, pmid, pmin, wtlevel,ref allTris, ref allPts,ref addedTris, ref addedPts, ref newPtNo);
                }
                
                else if (pmid.Location.Z < 0.0)
                {
                    //[3]+--最复杂，增加2个点1个三角形
                    //int Padd1 = update_TriPt_Info(i, pmax, pmin, wtlevel, ref allTris, ref allPts, ref addedTris, ref addedPts, ref newPtNo);

                    #region
                    ////第一条边，把原始三角形改一下
                    ////Line3d l1 = new Line3d(pmax.Location, pmin.Location);
                    ////Point3d[] tempPts = plane0.IntersectWith(l1, Tolerance.Global);
                    ////Point3d insctPt = new Point3d(0, 0, i);// tempPts.FirstOrDefault();//交点
                    Point3d insctPt = new Point3d();
                    geomHandler.pt_intesect_zPlane(pmax.Location, pmin.Location, wtlevel, ref insctPt);
                    int Padd1 = 0;
                    bool hasSamePoint = false;
                    for (int j = 0; j < addedPts.Count; j = j + 1)
                    {
                        if (Math.Abs(addedPts[j].Location.X - insctPt.X) < 1e-6 && Math.Abs(addedPts[j].Location.Y - insctPt.Y) < 1e-6)
                        {
                            //共点，则不需要增加点，只需要把面的点信息修改即可
                            //三角形点更新
                            if (allTris[i].ip1 == pmax.No) allTris[i].ip1 = addedPts[j].No;
                            if (allTris[i].ip2 == pmax.No) allTris[i].ip2 = addedPts[j].No;
                            if (allTris[i].ip3 == pmax.No) allTris[i].ip3 = addedPts[j].No;

                            Padd1 = addedPts[j].No;
                            hasSamePoint = true;
                        }
                    }//for

                    //add没有共同的点，或者第一个点
                    if (hasSamePoint == false)
                    {
                        newPtNo = newPtNo + 1;
                        shiwPoint newPt = new shiwPoint(newPtNo, insctPt);
                        addedPts.Add(newPt);
                        //p3ds.Add(newPt);

                        //三角形的点更新
                        if (allTris[i].ip1 == pmax.No) allTris[i].ip1 = newPtNo;
                        if (allTris[i].ip2 == pmax.No) allTris[i].ip2 = newPtNo;
                        if (allTris[i].ip3 == pmax.No) allTris[i].ip3 = newPtNo;

                        Padd1 = newPtNo;
                    }
                    #endregion

                    //第二条边。 前一条边的操作已经把三角形修改为(pmin,pmid,padd1)，增加了一个点Padd1。
                    //本条边的操作就是把pmax和pmin求padd2,然后增加一个三角形（padd1,padd2,pmid）
                    //l1 = new Line3d(pmax.Location, pmid.Location);
                    //tempPts = plane0.IntersectWith(l1, Tolerance.Global);
                    //insctPt = new Point3d(0, 0, i);//  tempPts.FirstOrDefault();
                    insctPt = new Point3d();
                    geomHandler.pt_intesect_zPlane(pmax.Location, pmid.Location, wtlevel, ref insctPt);

                    hasSamePoint = false;
                    for (int j = 0; j < addedPts.Count; j = j + 1)
                    {
                        if (Math.Abs(addedPts[j].Location.X - insctPt.X) < 1e-6 && Math.Abs(addedPts[j].Location.Y - insctPt.Y) < 1e-6)
                        {
                            //有共点，增加一个三角形
                            addedTris.Add(new shiwTriangle(addedPts[j].No, pmid.No, Padd1));
                            hasSamePoint = true;
                        }
                    }//for

                    //add没有共同的点，或者第一个点
                    if (hasSamePoint == false)
                    {
                        newPtNo = newPtNo + 1;
                        shiwPoint newPt = new shiwPoint(newPtNo, insctPt);
                        addedPts.Add(newPt);
                        //p3ds.Add(newPt);

                        //增加一个三角形
                        addedTris.Add(new shiwTriangle(newPtNo, pmid.No, Padd1));
                    }

                }//三种情形

            }//对所有三角形循环

            //合并点面信息
            //p3ds = p3ds.Concat(addedPts).ToList();
            allPts = allPts.Concat(addedPts).ToArray();
            allTris = allTris.Concat(addedTris).ToArray();
            #endregion



            #endregion
            DateTime t5 = DateTime.Now;
            m_ed.WriteMessage("05、【计算】切割：" + (t5 - t4).ToString() + "\n");

            #region [6]√线结构，建立点-线-面关联信息
            List<shiwEdge> allEdges0 = new List<shiwEdge>();
            int iEdge = 0;
            for (int i = 0; i < allTris.Length; i = i + 1)
            {
                if (allTris[i] == null) continue;

                int a = allTris[i].ip1;
                int b = allTris[i].ip2;
                int c = allTris[i].ip3;

                allPts[a].neighbourFaces.Add(i);
                allPts[b].neighbourFaces.Add(i);
                allPts[c].neighbourFaces.Add(i);

                //第一根线
                if (!allPts[a].neighbourPts.Contains(b))
                {
                    //a的邻点集合里没有b，那就说明从来没有出现过这条线，因此新建一条线
                    shiwEdge shed1 = new shiwEdge(iEdge, a, b);
                    allPts[a].neighbourPts.Add(b);//a点的邻点+
                    allPts[b].neighbourPts.Add(a);//b点的邻点+
                    allPts[a].neighbourEdges.Add(iEdge);//a点的邻边+
                    allPts[b].neighbourEdges.Add(iEdge);//b点的邻边+

                    //shiwEdge(iEdge, a, b);//线的两点：add
                    shed1.Triangles.Add(i);//线的邻面：add
                    allEdges0.Add(shed1);//线集+

                    allTris[i].il1 = iEdge;//面增加线号
                    iEdge = iEdge + 1;
                }
                else
                {
                    //说明重合
                    int indexL = allPts[a].neighbourEdges.Intersect(allPts[b].neighbourEdges).First();
                    int neighborTri = allEdges0[indexL].Triangles[0];
                    allTris[i].nebTris.Add(neighborTri);//面增加临面号，共用这个indexL，一条边只能被两个三角形使用
                    allTris[neighborTri].nebTris.Add(i);//互相增加
                    allTris[i].il1 = indexL;//面增加线号
                    allEdges0[indexL].Triangles.Add(i); //线增加面号
                }

                //第2根线
                if (!allPts[b].neighbourPts.Contains(c))
                {
                    //a的邻点集合里没有b，那就说明从来没有出现过这条线，因此新建一条线
                    shiwEdge shed1 = new shiwEdge(iEdge, b, c);
                    allPts[b].neighbourPts.Add(c);//a点的邻点+
                    allPts[c].neighbourPts.Add(b);//b点的邻点+
                    allPts[b].neighbourEdges.Add(iEdge);//a点的邻边+
                    allPts[c].neighbourEdges.Add(iEdge);//b点的邻边+

                    //shiwEdge(iEdge, a, b);//线的两点：add
                    shed1.Triangles.Add(i);//线的邻面：add
                    allEdges0.Add(shed1);//线集+

                    allTris[i].il2 = iEdge;//面增加线号
                    iEdge = iEdge + 1;
                }
                else
                {
                    //说明重合
                    int indexL = allPts[b].neighbourEdges.Intersect(allPts[c].neighbourEdges).First();
                    int neighborTri = allEdges0[indexL].Triangles[0];
                    allTris[i].nebTris.Add(neighborTri);//面增加临面号，共用这个indexL，一条边只能被两个三角形使用
                    allTris[neighborTri].nebTris.Add(i);//互相增加
                    allTris[i].il2 = indexL;//面增加线号
                    allEdges0[indexL].Triangles.Add(i); //线增加面号
                }

                //第3根线
                if (!allPts[c].neighbourPts.Contains(a))
                {
                    //a的邻点集合里没有b，那就说明从来没有出现过这条线，因此新建一条线
                    shiwEdge shed1 = new shiwEdge(iEdge, c, a);
                    allPts[c].neighbourPts.Add(a);//a点的邻点+
                    allPts[a].neighbourPts.Add(c);//b点的邻点+
                    allPts[c].neighbourEdges.Add(iEdge);//a点的邻边+
                    allPts[a].neighbourEdges.Add(iEdge);//b点的邻边+

                    //shiwEdge(iEdge, a, b);//线的两点：add
                    shed1.Triangles.Add(i);//线的邻面：add
                    allEdges0.Add(shed1);//线集+

                    allTris[i].il3 = iEdge;//面增加线号
                    iEdge = iEdge + 1;
                }
                else
                {
                    //说明重合
                    int indexL = allPts[c].neighbourEdges.Intersect(allPts[a].neighbourEdges).First();
                    int neighborTri = allEdges0[indexL].Triangles[0];
                    allTris[i].nebTris.Add(neighborTri);//面增加临面号，共用这个indexL，一条边只能被两个三角形使用
                    allTris[neighborTri].nebTris.Add(i);//互相增加
                    allTris[i].il3 = indexL;//面增加线号
                    allEdges0[indexL].Triangles.Add(i); //线增加面号
                }
            }

            ////线号入库
            int nEd = allEdges0.Count;
            shiwEdge[] allEdges = new shiwEdge[nEd];
            for (int i = 0; i < allEdges0.Count; i = i + 1)
            {
                int index = allEdges0[i].No;
                allEdges[index] = allEdges0[i];
            }

            //绘制线信息
            //List<Point3dCollection> tempEdgPts = getp3ds_Edg(allEdges0, allPts);
            //for (int i = 0; i < allEdges0.Count; i = i + 1)
            //{
            //    shiwEdge ed = allEdges0[i];
            //    if (ed == null) continue;
            //    if (ed.Triangles.Count == 1)
            //    {
            //        Point3dCollection pt0s = new Point3dCollection();
            //        pt0s.Add(allPts[ed.ipa].Location);
            //        pt0s.Add(allPts[ed.ipb].Location);
            //        cadHandler.draw_PolyLine(m_doc, m_db, m_ed, pt0s);
            //    }

            //}
            #endregion
            DateTime t6 = DateTime.Now;
            m_ed.WriteMessage("06、【计算】信息：" + (t6 - t5).ToString() + "\n");

            #region [7]z值投影到开挖曲面上
            //获取开挖曲面
            ObjectId oSurface_dig_id = oSurface.GetVolumeProperties().ComparisonSurface;
            TinSurface oSurface_dig = commandHandler.GetOpenObject<TinSurface>(m_db, oSurface_dig_id);

            foreach (shiwPoint pt in allPts)
            {
                if (pt == null) continue;

                try
                {
                    double z = oSurface_dig.FindElevationAtXY(pt.Location.X, pt.Location.Y);
                    pt.Location = new Point3d(pt.Location.X, pt.Location.Y, z);
                }
                catch
                {
                    m_ed.WriteMessage("\n存在开挖面以外的点：" + pt.Location.ToString());
                }
            }

            #endregion
            DateTime t7 = DateTime.Now;
            m_ed.WriteMessage("07、【API】投影：" + (t7 - t6).ToString() + "\n");

            #region [8]分区，按照斜面和平面
            shiwTriangle[] slopeTris = new shiwTriangle[allTris.Length];//与原数组一样大，只是把自己人放进来而已
            shiwTriangle[] flatTris = new shiwTriangle[allTris.Length];
            double flatArea = 0.0;
            double slopeArea = 0.0;
            for (int i = 0; i < allTris.Length; i = i + 1)
            {
                shiwTriangle t = allTris[i];
                if (t == null) continue;
                Point3d a = allPts[t.ip1].Location;
                Point3d b = allPts[t.ip2].Location;
                Point3d c = allPts[t.ip3].Location;

                if (Math.Abs(a.Z - b.Z) < 1e-6 && Math.Abs(b.Z - c.Z) < 1e-6 && Math.Abs(c.Z - a.Z) < 1e-6)
                {
                    flatTris[i] = t;//准入
                    t.area = geomHandler.TriangleArea(a, b, c);
                    flatArea = flatArea + t.area;
                }
                else
                {
                    slopeTris[i] = t;//准入
                    t.area = geomHandler.TriangleArea(a, b, c);
                    slopeArea = slopeArea + t.area;
                }
            }

            #endregion
            DateTime t8 = DateTime.Now;
            m_ed.WriteMessage("08、【计算】分区：" + (t8 - t7).ToString() + "超深面积："+flatArea.ToString("0")  +"超宽面积：" + slopeArea.ToString("0") + "\n");

            #region[9]√求连接成块儿的三角形connectTriangles 
            List<List<int>> flatTriblocks = new List<List<int>>();
            List<List<int>> slopeTriblocks = new List<List<int>>();

            flatTriblocks = getTriBlocks(flatTris);
            slopeTriblocks = getTriBlocks(slopeTris);

            #endregion
            DateTime t9 = DateTime.Now;
            m_ed.WriteMessage("09、【计算】分块：" + (t9 - t8).ToString() +"其中平面：" + flatTriblocks.Count + "块、斜面：" + flatTriblocks.Count + "块\n");

            #region [10]计算内外边界
            List<List<shiwBoundary>> flatBlock_bounds = new List<List<shiwBoundary>>();
            List<List<shiwBoundary>> slopeBlock_bounds = new List<List<shiwBoundary>>();

            //计算，水平边界
            foreach (List<int> block in flatTriblocks)
            {
                flatBlock_bounds.Add(findAllBounds(block, allTris, allEdges, allPts));
            }
            reOrderBounds(ref flatBlock_bounds);            //确认边界类型
            List<shiwBoundary> flatBounds = flattenBounds(flatBlock_bounds);//展开边界排序


            //重复，斜坡边界
            foreach (List<int> block in slopeTriblocks)
            {
                slopeBlock_bounds.Add(findAllBounds(block, allTris, allEdges, allPts));
            }
            reOrderBounds(ref slopeBlock_bounds);
            List<shiwBoundary> slopeBounds = flattenBounds(slopeBlock_bounds);
            #endregion
            DateTime t10 = DateTime.Now;
            m_ed.WriteMessage("10、【计算】边界：" + (t10 - t9).ToString() + "条，其中平底：" + flatBounds.Count + "条，斜坡" + slopeBounds.Count + "条.\n");

            #region[11]绘制曲面and边界
            //复制两个结果曲面
            ObjectId rstSurface_flatId = TinSurface.Create(m_db, "计算结果-超深面-平底");
            TinSurface rstSurface_flat = commandHandler.GetOpenObject<TinSurface>(m_db, rstSurface_flatId);
            rstSurface_flat.PasteSurface(oSurface.GetVolumeProperties().ComparisonSurface);

            ObjectId rstSurface_slopeId = TinSurface.Create(m_db, "计算结果-超深面-斜坡");
            TinSurface rstSurface_slope = commandHandler.GetOpenObject<TinSurface>(m_db, rstSurface_slopeId);
            rstSurface_slope.PasteSurface(oSurface.GetVolumeProperties().ComparisonSurface);

            //增加边界约束——平底
            for (int i = 0; i < flatBounds.Count; i = i + 1)
            {
                shiwBoundary bound = flatBounds[i];
                rstSurface_flat.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, bound.Type, true);
            }

            for (int i = 0; i < slopeBounds.Count; i = i + 1)
            {
                shiwBoundary bound = slopeBounds[i];
                rstSurface_slope.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, bound.Type, true);
            }

            ////样式和刷新
            rstSurface_flat.StyleId = cadHandler.shiwTri_SufStyleId(m_doc, m_db, m_civDoc, 1);
            rstSurface_slope.StyleId = cadHandler.shiwCutFill_SurfStyleId(m_doc, m_db, m_civDoc, 2);
            rstSurface_flat.Rebuild();


            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                cutfillSurface_paste = commandHandler.GetWriteObject<TinSurface>(m_db, cutfillSurfaceid);
                cutfillSurface_paste.Erase();
                m_trans.Commit();
                m_trans.Dispose();
            }

            m_ed.Regen();
            m_ed.UpdateScreen();
            #endregion

            //drawEachTriBlocks(flatTriblocks, allTris, allPts, 1);
            //drawEachTriBlocks(slopeTriblocks, allTris, allPts, 2);
            //drawBound(flatBounds, allPts, 2);
            //drawBound(slopeBounds, allPts, 4);


            DateTime t11 = DateTime.Now;
            m_ed.WriteMessage("11、【绘制】挖区：" + (t11 - t10).ToString() + "\n");

            #region 信息输出
            m_ed.WriteMessage("【耗时统计分析】\n");
            m_ed.WriteMessage("点数：" + allPts.Length + "线数：" + allEdges.Length + "面数：" + allTris.Length + "\n");
            m_ed.WriteMessage("【【总耗时】】：" + (t11 - t0).ToString() + "\n");
            #endregion

            
            #region 显示方法[1]：hatch
            //Hatch hatch = cadHandler.hatchObjects(m_doc, m_db, triangles, Color.FromColorIndex(ColorMethod.ByAci, (short)24));
            #endregion

            #region 显示方法[2] 用曲面+三角形边界，第1个外边界+第n个显示
            //oSurface_dig.BoundariesDefinition.AddBoundaries(trianglesPts[0], 1.0, SurfaceBoundaryType.Outer, true);
            //for (int i = 1; i < trianglesPts.Count-1; i = i + 1)
            //{
            //    oSurface_dig.BoundariesDefinition.AddBoundaries(trianglesPts[i], 1.0, SurfaceBoundaryType.Show, true);
            //}
            #endregion

            #region 显示方法[3]  0.0m的等高线
            //ObjectIdCollection surfaceBoundariesIds = cutfillSurface_paste.ExtractContoursAt(0.0);
            //SurfaceAnalysisUserDefinedContourData[] srfUser = new SurfaceAnalysisUserDefinedContourData[1];
            //srfUser[0] = new SurfaceAnalysisUserDefinedContourData(0.0, Color.FromColorIndex(ColorMethod.ByAci, 6), 
            //                                                       m_db.ByLayerLinetype, 
            //                                                       LineWeight.ByLineWeightDefault);
            //cutfillSurface_paste.Analysis.SetUserDefinedContourData(srfUser);

            //导出
            //app.ActiveDocument.SendCommand("_AeccSurfaceExtractObjects ", false, false, false);

            //foreach (ObjectId id in surfaceBoundariesIds)
            //{
            //    Polyline pl = commandHandler.GetOpenObject<Polyline>(m_db, id);
            //}
            #endregion

            Close();

            MessageBox.Show("超宽面积："+ flatArea.ToString("0.00") + unit_Area + "； 超深体积：" + (flatArea * 0.5).ToString("0.00") + unit_Volu +
                            "\n超宽面积：" + slopeArea.ToString("0.00") + unit_Area + "； 超深体积：" + (slopeArea*0.48).ToString("0.00") + unit_Volu +
                            "\n   总面积：" + (flatArea + slopeArea).ToString("0.00") + unit_Area + "；    总体积：" + (flatArea * 0.5+ slopeArea * 0.48).ToString("0.00") + unit_Volu,
                            "计算结果", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        //绘制三角形

        void drawEachTriBlocks(List<List<int>> Triblocks, shiwTriangle[] allTris, shiwPoint[] allPts, short icolor)
        {
            for (int i = 0; i < Triblocks.Count; i = i + 1)
            {
                //增加一片三角形
                List<Point3dCollection> tempTris = new List<Point3dCollection>();
                List<int> iblock = Triblocks[i];
                for (int j = 0; j < iblock.Count; j = j + 1)
                {
                    Point3dCollection tempPts = new Point3dCollection();
                    shiwTriangle iTri = allTris[iblock[j]];
                    tempPts.Add(allPts[iTri.ip1].Location);
                    tempPts.Add(allPts[iTri.ip2].Location);
                    tempPts.Add(allPts[iTri.ip3].Location);

                    Point3d textPos = new Point3d((allPts[iTri.ip1].Location.X + allPts[iTri.ip2].Location.X + allPts[iTri.ip3].Location.X) / 3.0,
                        (allPts[iTri.ip1].Location.Y + allPts[iTri.ip2].Location.Y + allPts[iTri.ip3].Location.Y) / 3.0, 0.0);
                    //cadHandler.gen_Text(m_db, m_doc, textPos, "0", (short)i, iblock[j].ToString());
                    //增加一个三角形
                    tempTris.Add(tempPts);
                }
                //绘制一片三角形
                cadHandler.draw_PolyLines(m_doc, m_db, m_ed, tempTris, true, Color.FromColorIndex(ColorMethod.ByAci, icolor));
            }
        }

        void drawAllTriBlocks(List<List<int>> Triblocks, shiwTriangle[] allTris, shiwPoint[] allPts)
        {
            List<Point3dCollection> tempTris = new List<Point3dCollection>();
            for (int j = 0; j < allTris.Length; j = j + 1)
            {
                if (allTris[j] == null) continue;

                Point3dCollection tempPts = new Point3dCollection();
                shiwTriangle iTri = allTris[j];
                tempPts.Add(allPts[iTri.ip1].Location);
                tempPts.Add(allPts[iTri.ip2].Location);
                tempPts.Add(allPts[iTri.ip3].Location);

                Point3d textPos = new Point3d((allPts[iTri.ip1].Location.X + allPts[iTri.ip2].Location.X + allPts[iTri.ip3].Location.X) / 3.0,
                    (allPts[iTri.ip1].Location.Y + allPts[iTri.ip2].Location.Y + allPts[iTri.ip3].Location.Y) / 3.0, 0.0);
                cadHandler.gen_Text(m_db, m_doc, textPos, "0", (short)1, j.ToString());
                //增加一个三角形
                tempTris.Add(tempPts);
            }

            cadHandler.draw_PolyLines(m_doc, m_db, m_ed, tempTris, true, Color.FromColorIndex(ColorMethod.ByAci, (short)2));
        }

        //绘制边界
        void drawBound(List<shiwBoundary> all_bounds, shiwPoint[] allPts, short color)
        {
            #region  绘制边界
            for (int i = 0; i < all_bounds.Count; i = i + 1)
            {
                cadHandler.draw_PolyLine(m_doc, m_db, m_ed, all_bounds[i].pt3ds, true, Color.FromColorIndex(ColorMethod.ByAci, color));
            }
            #endregion
        }

        void drawBound2(List<List<int>> all_bounds, shiwPoint[] allPts)
        {
            #region  绘制边界
            for (int i = 0; i < all_bounds.Count; i = i + 1)
            {
                Point3dCollection newbound = new Point3dCollection();
                for (int j = 0; j < all_bounds[i].Count; j = j + 1)
                {
                    newbound.Add(allPts[all_bounds[i][j]].Location);
                }
                cadHandler.draw_PolyLine(m_doc, m_db, m_ed, newbound, true, Color.FromColorIndex(ColorMethod.ByAci, 0));
            }
            #endregion
        }

        void drawSingleBound(List<int> all_bounds, shiwPoint[] allPts)
        {
            Point3dCollection newbound = new Point3dCollection();
            for (int j = 0; j < all_bounds.Count; j = j + 1)
            {
                newbound.Add(allPts[all_bounds[j]].Location);
            }
            cadHandler.draw_PolyLine(m_doc, m_db, m_ed, newbound, true, Color.FromColorIndex(ColorMethod.ByAci, 0));
        }

        void drawPts(List<int> pts, shiwPoint[] allPts)
        {
            for (int j = 0; j < pts.Count; j = j + 1)
            {
                cadHandler.gen_Text(m_db, m_doc, allPts[pts[j]].Location, "0", (short)1, pts[j].ToString());
            }
            
        }



        //计算相连的三角形(并查集算法)
        private List<List<int>>  getTriBlocks(shiwTriangle[] allTris)
        {
            List<List<int>> Triblocks = new List<List<int>>();

            //并查集算法
            commandHandler.DIsjointSet DJS_tris = new commandHandler.DIsjointSet(allTris.Count());
            //--初始化
            for (int i = 0; i < DJS_tris.Count; i = i + 1)
            {
                if (allTris[i] != null)
                    DJS_tris.exsit[i] = 1;
            }
            //--邻面合并
            for (int i = 0; i < DJS_tris.Count; i = i + 1)
            {
                shiwTriangle shiwt = allTris[i];
                if (shiwt == null) continue;

                for (int j = 0; j < shiwt.nebTris.Count(); j = j + 1)
                    DJS_tris.union(i, shiwt.nebTris[j]);
            }
            //--获取连接体
            Triblocks = DJS_tris.groups();

            return Triblocks;
        }






        // 获取“连结三角区”的内外边界(自编算法1)
        private List<shiwBoundary> findAllBounds(List<int> block, shiwTriangle[] allTris, shiwEdge[] allEdges, shiwPoint[] allPts)
        {
            List<shiwBoundary> all_bounds = new List<shiwBoundary>();

            #region【1】获取所有的点

            //三角形属性重置，将block里的设置为存在
            foreach (shiwTriangle t in allTris)
            {
                if (t != null) t.isExsited = false;
            } 
            foreach (int i in block)
                allTris[i].isExsited = true;

            //边属性重置
            foreach (shiwEdge i in allEdges)
            {
                i.isVisited = false;
                i.isExisted = false;
                i.isBoundary = false;
            }

            //查找boundary，设置为exsit
            List<int> blockEdges = new List<int>();
            for (int i = 0; i < block.Count; i = i + 1)
            {
                int iTri = block[i];

                //边1
                int iEdge = allTris[iTri].il1;
                shiwEdge ed = allEdges[iEdge];
                ed.isExisted = true;
                int nCount = ed.Triangles.Count;//邻边三角形，至少有一个，至多有两个，不可能同时null（因为自己是一个）

                if (nCount == 1)
                {
                    blockEdges.Add(iEdge);
                    ed.isBoundary = true;
                }
                else if (nCount == 2)
                {
                    if (allTris[ed.Triangles[0]].isExsited == true && allTris[ed.Triangles[1]].isExsited == true)
                    { }
                    else
                    {
                        blockEdges.Add(iEdge);
                        ed.isBoundary = true;
                    }
                }

                //边2
                iEdge = allTris[iTri].il2;
                ed = allEdges[iEdge];
                ed.isExisted = true;
                nCount = ed.Triangles.Count;//邻边三角形，至少有一个，至多有两个，不可能同时null（因为自己是一个）

                if (nCount == 1)
                {
                    blockEdges.Add(iEdge);
                    ed.isBoundary = true;
                }
                else if (nCount == 2)
                {
                    if (allTris[ed.Triangles[0]].isExsited == true && allTris[ed.Triangles[1]].isExsited == true)
                    { }
                    else
                    {
                        blockEdges.Add(iEdge);
                        ed.isBoundary = true;
                    }
                }

                //边3
                iEdge = allTris[iTri].il3;
                ed = allEdges[iEdge];
                ed.isExisted = true;
                nCount = ed.Triangles.Count;//邻边三角形，至少有一个，至多有两个，不可能同时null（因为自己是一个）

                if (nCount == 1)
                {
                    blockEdges.Add(iEdge);
                    ed.isBoundary = true;
                }
                else if (nCount == 2)
                {
                    if (allTris[ed.Triangles[0]].isExsited == true && allTris[ed.Triangles[1]].isExsited == true)
                    { }
                    else
                    {
                        blockEdges.Add(iEdge);
                        ed.isBoundary = true;
                    }
                }
            }


            //把邻边的点都摘出来
            List<int> allBoundPoints = new List<int>();
            for (int i = 0; i < blockEdges.Count; i = i + 1)
            {
                allBoundPoints.Add(allEdges[blockEdges[i]].ipa);
                allBoundPoints.Add(allEdges[blockEdges[i]].ipb);
            }

            #endregion

            #region【2】给点分类，多源点和单源点
            List<int> cleanPoints = allBoundPoints.Distinct().ToList();
            ///List<IGrouping<int,int>> groupedPts = allBoundPoints.GroupBy(g=>g).ToList();
            //List<int> twiceSrcPoint = new List<int>();
            //List<int> multiSrcPoint = new List<int>();
            //foreach (int i in cleanPoints)
            //{
            //    int nBoundaries = 0;
            //    foreach (int j in allPts[i].neighbourEdges)
            //    {
            //        if (allEdges[j].isBoundary)
            //            nBoundaries = nBoundaries + 1;
            //    }
            //    if (nBoundaries == 2)
            //        allPts[i].isMultiBounded = false;
            //    else if (nBoundaries == 1)
            //        allPts[i].isMultiBounded = true;
            //    else
            //        allPts[i].isMultiBounded = true;
            //}
            #endregion
            //drawPts(cleanPoints, allPts);

            //【3】从遍历每个多源点一次，寻找其可能的边界.多源点visit始终=false，单源点可设置为true
            //单条边界的终止条件是起点终点重合
            foreach (int i in cleanPoints)
            {
                //初始值为自己
                int next = i;
                //if (allPts[i].visited == true) continue;

                //先计算1型内边界
                List<int> single_bound = new List<int>();
                single_bound.Add(i);
                do
                {
                    //计算下一个点
                    next = getNextInnerBoundaryPt(ref allPts, next, allTris, allEdges);

                    //如果数组里已经有这个点了，截断尾部一部分
                    if (single_bound.Contains(next))
                    {
                        int index = single_bound.IndexOf(next);
                        List<int> subbound = new List<int>();
                        for (int j = single_bound.Count - 1; j >= index; j--)
                        {
                            subbound.Insert(0, single_bound[j]);
                            single_bound.Remove(single_bound[j]);
                        }
                        if (subbound.Count > 1) all_bounds.Add(new shiwBoundary(subbound, allPts));
                    }

                    single_bound.Add(next);//补充点
                } while (single_bound.Last() != i);
            }
            return all_bounds;
        }

        //获取邻点里的下一个未访问点
        private int getNextInnerBoundaryPt(ref shiwPoint[] allPts, int iStart, shiwTriangle[] allTris, shiwEdge[] allEdges)
        {
            //if(!allPts[iStart].isMultiBounded)
            //    allPts[iStart].visited = true;//常规点设置为访问过了，非常规点不能设置因为可能重复访问

            List<int> nbEdges = allPts[iStart].neighbourEdges;
            foreach (int iEdge in nbEdges)
            {
                shiwEdge ed = allEdges[iEdge];
                if (ed.isVisited == true || ed.isExisted == false) continue;

                //遍历所有的邻边
                if (ed.isExisted == true && ed.isBoundary == true)
                {
                    //查询该邻边的邻面
                    ed.isVisited = true;

                    if (iStart == ed.ipa)
                    {
                        return ed.ipb;
                    }
                    else
                    {
                        return ed.ipa;
                    }
                }  
            }
            return iStart;
        }


        //给shiwBoundary排序
        private void reOrderBounds(ref List<List<shiwBoundary>> block_bounds)
        {
            //每一个区的每一个组 都需要指定一个outer，剩下的第一个都是show，其他的全是hide(默认)

            foreach (List<shiwBoundary> regionBounds in block_bounds)
            {
                if (regionBounds.Count == 0) continue;
                int iRegion = 0;
                //通过极值来判断，xMax、yMax最大，xMin与yMin最小的就是外轮廓，其他都是内轮廓
                List<double> maxXList = regionBounds.Select(g => g.xMax).ToList();
                List<double> minYList = regionBounds.Select(g => g.yMin).ToList();
                int index_maxX = commandHandler.IndexOfMax(maxXList);
                int index_maxY = commandHandler.IndexOfMin(minYList);
                if (index_maxX == index_maxY)
                {
                    if (iRegion == 0)
                        regionBounds[index_maxX].Type = SurfaceBoundaryType.Outer;//outer边界
                    else
                        regionBounds[index_maxX].Type = SurfaceBoundaryType.Hide;//show显示

                    iRegion = iRegion + 1;
                }
                else
                {
                    m_ed.WriteMessage("Warning，出现了非常非常诡异的内外边界不一致情况" + index_maxX + "," + index_maxY + "\n");
                }
            }

            return;
        }


        //添加边界
        private List<shiwBoundary> flattenBounds(List<List<shiwBoundary>> block_bounds)
        {
            List<shiwBoundary> rst = new List<shiwBoundary>();
            int iBound = 0;
            foreach (List<shiwBoundary> regionBounds in block_bounds)
            {
                iBound = iBound + 1;
                foreach (shiwBoundary bound in regionBounds)
                {
                    if (bound.Type == SurfaceBoundaryType.Outer)
                    {
                        if (iBound == 1)
                            rst.Insert(0, bound);
                        else
                        {
                            bound.Type = SurfaceBoundaryType.Show;
                            rst.Insert(1, bound);
                        }
                    }
                    else if (bound.Type == SurfaceBoundaryType.Hide)
                    {
                        rst.Add(bound);
                    }
                }
            }

            return rst;
        }

       
        //修改1个三角形，与水面相交
        private int update_TriPt_Info(int i, shiwPoint pmax, shiwPoint pmin, double wtlevel,
                                       ref shiwTriangle[] allTris, ref shiwPoint[] allPts, 
                                       ref List<shiwTriangle> addedTris, ref List<shiwPoint> addedPts, ref int newPtNo)
        {
            int rstNo = 0;
            //Line3d l1 = new Line3d(pmax.Location, pmin.Location);
            //Point3d[] tempPts = plane0.IntersectWith(l1, Tolerance.Global);
            //Point3d insctPt = tempPts.FirstOrDefault();
            Point3d insctPt = new Point3d();
            geomHandler.pt_intesect_zPlane(pmax.Location, pmin.Location, wtlevel, ref insctPt);

            bool hasSamePoint = false;
            for (int j = 0; j < addedPts.Count; j = j + 1)
            {
                if (Math.Abs(addedPts[j].Location.X - insctPt.X) < 1e-6 && Math.Abs(addedPts[j].Location.Y - insctPt.Y) < 1e-6)
                {
                    //共点，则不需要增加点，只需要把面的点信息修改即可
                    //三角形更新
                    if (allTris[i].ip1 == pmax.No) allTris[i].ip1 = addedPts[j].No;
                    if (allTris[i].ip2 == pmax.No) allTris[i].ip2 = addedPts[j].No;
                    if (allTris[i].ip3 == pmax.No) allTris[i].ip3 = addedPts[j].No;

                    rstNo = pmax.No;

                    hasSamePoint = true;
                }
            }//for

            //add没有共同的点，或者第一个点
            if (hasSamePoint == false)
            {
                newPtNo = newPtNo + 1;
                shiwPoint newPt = new shiwPoint(newPtNo, insctPt);
                addedPts.Add(newPt);
                //p3ds.Add(newPt);

                //三角形更新
                if (allTris[i].ip1 == pmax.No) allTris[i].ip1 = newPtNo;
                if (allTris[i].ip2 == pmax.No) allTris[i].ip2 = newPtNo;
                if (allTris[i].ip3 == pmax.No) allTris[i].ip3 = newPtNo;

                rstNo = newPtNo;
            }

            return rstNo;
        }

        //增加1个三角形，与水面相交





        #region
        ////获取“连结三角区”的内外边界(自编算法2，无效)
        //private List<shiwBoundary> getBlockBounds(List<int> block, shiwTriangle[] allTris, shiwEdge[] allEdges, shiwPoint[] allPts)
        //{
        //    //【1】根据block三角形信息，获取所有的边，筛除不在block里的边
        //    for (int i = 0; i < allEdges.Length; i = i + 1)
        //    {
        //        allEdges[i].isVisited = true;
        //    }

        //    for (int i = 0; i < block.Count; i = i + 1)
        //    {
        //        allEdges[allTris[block[i]].il1].isVisited = false;
        //        allEdges[allTris[block[i]].il2].isVisited = false;
        //        allEdges[allTris[block[i]].il3].isVisited = false;
        //    }

        //    //【2】求内边，分离出所有的边界线，用线是否两个邻边三角形
        //    int nEd = allEdges.Length;
        //    for (int i = 0; i < nEd; i = i + 1)
        //    {
        //        shiwEdge edg = allEdges[i];
        //        if (edg.isVisited == true) continue;

        //        if (edg.Triangles.Count == 2)
        //        {
        //            allEdges[i].isVisited = true;//说明是内边，以访问过来表示
        //        }
        //    }

        //    //【3】求边界，递归算法，首尾相连算一条 allEdges是最原始的边集合，只是不在里面的边被设置为null了
        //    List<shiwBoundary> all_bounds = new List<shiwBoundary>();//所有Pt连接起来的边界DateTime t10_1 = DateTime.Now;
        //    bool finish = false;//跳出条件
        //    while (finish == false)
        //    {
        //        //初始边界和点值，第一个没被访问过的线
        //        int startLine = 0;
        //        for (int i = 0; i < allEdges.Length; i = i + 1)
        //        {
        //            finish = true;
        //            if (allEdges[i].isVisited == false)
        //            {
        //                startLine = i;
        //                finish = false; //有没有访问过的边，就说明有新的边界
        //                break;
        //            }
        //        }
        //        if (finish == true) break;//跳出条件
        //        int startPt = allEdges[startLine].ipa;

        //        //递归出一条边界线
        //        List<int> single_bound = new List<int>();
        //        recurseOneBound(startPt, startPt, startLine, ref allEdges, allPts, ref single_bound);
        //        all_bounds.Add(new shiwBoundary(single_bound, allPts));
        //    }

        //    return all_bounds;
        //}
        ////递归出一条边界线 起始点：constFirst，初始循环点：confirmed_ptNo，初始线confirmed_lineNo
        //private void recurseOneBound(int constFirst, int confirmed_ptNo, int confirmed_lineNo,
        //                                  ref shiwEdge[] lines, shiwPoint[] allPts, ref List<int> resultBound)
        //{

        //    if (confirmed_ptNo == constFirst && resultBound.Count != 0)
        //        return;//看终点是不是起点，是就跳出了，不是就走下一个循环

        //    //增加下一个点
        //    //confirmed_ptNo = (lines[confirmed_lineNo].ipa == confirmed_ptNo ? lines[confirmed_lineNo].ipb : lines[confirmed_lineNo].ipa);
        //    if (lines[confirmed_lineNo].ipa == confirmed_ptNo)
        //        confirmed_ptNo = lines[confirmed_lineNo].ipb;
        //    else
        //        confirmed_ptNo = lines[confirmed_lineNo].ipa;

        //    resultBound.Add(confirmed_ptNo);


        //    //初始线被访问过了
        //    lines[confirmed_lineNo].isVisited = true;

        //    //先算一条线
        //    foreach (int next in allPts[confirmed_ptNo].neighbourEdges)
        //    {
        //        if (lines[next].isVisited == false)
        //        {
        //            confirmed_lineNo = lines[next].No;
        //            break;
        //        }
        //    }

        //    //递归
        //    recurseOneBound(constFirst, confirmed_ptNo, confirmed_lineNo, ref lines, allPts, ref resultBound);
        //    //oneBound = oneBound.Union(recurseOneBound(constFirst, endPt, nextLineNo, ref lines, allPts)).ToList();
        //}

        ////获取“连结三角区”的内外边界（并查集算法，无效）
        //private List<List<int>> getBlockBounds2(List<int> block, shiwTriangle[] allTris, shiwEdge[] allEdges, shiwPoint[] allPts)
        //{
        //    //【1】根据block三角形信息，获取所有的边，筛除不在block里的边
        //    for (int i = 0; i < allEdges.Length; i = i + 1)
        //    {
        //        allEdges[i].isVisited = true;//都访问过，不能再访问
        //    }

        //    for (int i = 0; i < block.Count; i = i + 1)
        //    {
        //        shiwEdge tempEdge1 = allEdges[allTris[block[i]].il1];
        //        if (tempEdge1.Triangles.Count == 1) tempEdge1.isVisited = false;//可以再访问的有效线

        //        shiwEdge tempEdge2 = allEdges[allTris[block[i]].il2];
        //        if (tempEdge2.Triangles.Count == 1) tempEdge2.isVisited = false;

        //        shiwEdge tempEdge3 = allEdges[allTris[block[i]].il3];
        //        if (tempEdge3.Triangles.Count == 1) tempEdge3.isVisited = false;
        //    }

        //    //【2】根据block三角形信息，获取所有的边，筛除不在block里的边
        //    for (int i = 0; i < allPts.Length; i = i + 1)
        //    {
        //        if (allPts[i] == null) continue;
        //        allPts[i].visited = true; //都访问过了，预先关闭所有点的访问通道
        //    }

        //    int startPointNo = 0;
        //    for (int i = 0; i < allEdges.Length; i = i + 1)
        //    {
        //        shiwEdge edg = allEdges[i];
        //        if (edg.isVisited == true) continue;

        //        allPts[allEdges[i].ipa].visited = false;
        //        allPts[allEdges[i].ipb].visited = false;
        //        startPointNo = allEdges[i].ipb;
        //    }

        //    //【3】并查集分块儿
        //    commandHandler.DIsjointSet DJS_pts = new commandHandler.DIsjointSet(allPts.Count());
        //    //--初始化
        //    for (int i = 0; i < DJS_pts.Count; i = i + 1)
        //    {
        //        if (allPts[i] == null)
        //            continue;//点集不是通过是否存在来设置exist，是通过visit，因此很多存在的点要被排除
        //        if (allPts[i].visited == false)
        //            DJS_pts.exsit[i] = 1;
        //    }
        //    //--邻点合并
        //    for (int i = 0; i < DJS_pts.Count; i = i + 1)
        //    {
        //        shiwPoint shiwt = allPts[i];
        //        if (shiwt == null) continue;

        //        for (int j = 0; j < shiwt.neighbourPts.Count(); j = j + 1)
        //            DJS_pts.union(i, shiwt.neighbourPts[j]);
        //    }

        //    List<List<int>> pointBlocks = DJS_pts.groups();

        //    //【4】排序，深度优先算法。注意，这里非闭环的点都已经用visited=true剔除了
        //    //List<shiwBoundary> adjustedblocks = new List<shiwBoundary>();
        //    //foreach (List<int> pblock in pointBlocks)
        //    //{
        //    //    List<int> adjustedBlock = new List<int>();
        //    //    adjustedBlock.Add(startPointNo);
        //    //    findNext(pblock, startPointNo, allPts, ref adjustedBlock);

        //    //    adjustedblocks.Add(new shiwBoundary(adjustedBlock, allPts));
        //    //}
        //    //return adjustedblocks;

        //    return pointBlocks;
        //}
        //private void findNext(List<int> confusedBlock, int i, shiwPoint[] allPts, ref List<int> rst)
        //{
        //    foreach (int nbPtNo in allPts[i].neighbourPts)
        //    {
        //        if (allPts[nbPtNo].visited == false)
        //        {
        //            if (nbPtNo == rst[0]) return; //跳出条件，起点终点重合了

        //            rst.Add(nbPtNo);
        //            findNext(confusedBlock, nbPtNo, allPts, ref rst);
        //        }
        //    }
        //}

        #endregion


    }
}
