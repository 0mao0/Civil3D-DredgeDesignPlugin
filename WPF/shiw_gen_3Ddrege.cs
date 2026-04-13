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
    public partial class shiw_gen_3Ddrege : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        ObjectIdCollection solidIds = new ObjectIdCollection();

        CivilDocument m_civDoc;
        Document m_doc;
        Database m_db;
        Editor m_ed;

        string unit_Dist;
        string unit_Area;
        string unit_Volu;

        public shiw_gen_3Ddrege()
        {
            InitializeComponent();
        }// shiw_hatch_CutArea()

        public shiw_gen_3Ddrege(Document doc, Database db, CivilDocument civDoc, Editor ed)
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

            cmbox_terrainSurface.Items.Clear();
            surfaceIdsList.Clear();

            SettingsGeneral docSettings = m_civDoc.Settings.GetSettings<SettingsGeneral>();
            unit_Dist = docSettings.Distance.Unit.Value.ToString();
            unit_Area = docSettings.Area.Unit.Value.ToString();
            unit_Volu = docSettings.Volume.Unit.Value.ToString();

            if (unit_Dist == "Meter") unit_Dist = "m";
            if (unit_Area == "SquareMeter") unit_Area = "㎡";
            if (unit_Volu == "CubicMeter") unit_Volu = "m³";

            l1.Text = unit_Dist;
            l2.Text = unit_Dist;
        }//shiw_hatch_CutArea(db,dic,ed)

        private void shiw_gen_3Ddrege_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(450, 240);
            this.Size = new System.Drawing.Size(450, 240);
            this.Refresh();

            //曲面情况
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                Autodesk.Civil.DatabaseServices.Surface oSurface =
                    commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Surface>(m_db, oSurfaceId);
                if (oSurface == null) continue;

                if (oSurface is TinSurface)
                {
                    cmbox_terrainSurface.Items.Add(oSurface.Name);
                    cmbox_digSurface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                }
            }
            if (surfaceIdsList.Count > 0)
            {
                cmbox_terrainSurface.SelectedIndex = 0;
                cmbox_digSurface.SelectedIndex = 0;
            }
        }//shiw_hatch_CutArea

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cmbox_digSurface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'三维超挖'操作");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            m_ed.WriteMessage("RFRESHPROJECT ");
            DateTime t0 = DateTime.Now;
            #region [0]基本数据
            double ultraDepth = double.Parse(num_ultraDepth.Value.ToString()); //超深
            double ultraWidth = double.Parse(num_ultraWidth.Value.ToString()); //超宽
            double slope = double.Parse(num_slope.Value.ToString());// 坡比;

            ObjectId oSurfaceid0 = surfaceIdsList[cmbox_terrainSurface.SelectedIndex];
            TinSurface oSurface0 = commandHandler.GetOpenObject<TinSurface>(m_db, oSurfaceid0);

            ObjectId oSurfaceid1 = surfaceIdsList[cmbox_digSurface.SelectedIndex];
            TinSurface oSurface1 = commandHandler.GetOpenObject<TinSurface>(m_db, oSurfaceid1);

            if (oSurfaceid0 == oSurfaceid1)
            {
                MessageBox.Show("两个曲面相同，请选择不同的曲面进行计算");
                return;
            }
            #endregion

            #region[1]√选择体积曲面oSurface，用于计算超挖
            ObjectId oSurfaceid = TinVolumeSurface.Create("体积曲面-"+ oSurface0.Name+"(上)-"+ oSurface1.Name+"下",
                                                                oSurfaceid0, oSurfaceid1);
            TinVolumeSurface oSurface = commandHandler.GetOpenObject<TinVolumeSurface>(m_db, oSurfaceid);
            double cutVolu = oSurface.GetVolumeProperties().AdjustedCutVolume;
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
            m_ed.WriteMessage("09、【计算】分块：" + (t9 - t8).ToString() +"其中平面：" + flatTriblocks.Count + "块、斜面：" + slopeTriblocks.Count + "块\n");

            #region [10]计算内外边界
            List<List<shiwBoundary>> flatBlock_bounds = new List<List<shiwBoundary>>();
            List<List<shiwBoundary>> slopeBlock_bounds = new List<List<shiwBoundary>>();

            //计算，水平边界
            foreach (List<int> block in flatTriblocks)
            {
                flatBlock_bounds.Add(findAllBounds2(block, allTris, allEdges, allPts));
            }
            reOrderBounds(ref flatBlock_bounds);            //确认边界类型
            List<shiwBoundary> flatBounds = flattenBounds(flatBlock_bounds);//展开边界排序


            //重复，斜坡边界
            foreach (List<int> block in slopeTriblocks)
            {
                slopeBlock_bounds.Add(findAllBounds2(block, allTris, allEdges, allPts));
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

            ObjectId rstSurface_slopeId = TinSurface.Create(m_db, "计算结果-超宽面-斜坡");
            TinSurface rstSurface_slope = commandHandler.GetOpenObject<TinSurface>(m_db, rstSurface_slopeId);
            rstSurface_slope.PasteSurface(oSurface.GetVolumeProperties().ComparisonSurface);

            //增加边界约束——平底
            for (int i = 0; i < flatBounds.Count; i = i + 1)
            {
                shiwBoundary bound = flatBounds[i];
                //IOHandler.exportXYZ_txt("C:\\Users\\X1\\Desktop\\1.txt", bound.pt3ds);
                
                try
                { 
                    rstSurface_flat.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, bound.Type, true);
                    cadHandler.draw_PolyLine(m_doc, m_db, m_ed, bound.pt3ds, true, Color.FromColor(System.Drawing.Color.White));
                }
                catch (System.Exception ex)
                {
                    cadHandler.draw_PolyLine(m_doc, m_db, m_ed, bound.pt3ds, true, Color.FromColor(System.Drawing.Color.Red));
                    m_ed.WriteMessage("报错了," + ex);
                }
                
            }

            for (int i = 0; i < slopeBounds.Count; i = i + 1)
            {
                shiwBoundary bound = slopeBounds[i];
                try
                {
                    rstSurface_slope.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, bound.Type, true);
                }
                catch (System.Exception ex)
                {
                    m_ed.WriteMessage("报错了," + ex);
                } 
            }

            ////样式和刷新
            rstSurface_flat.StyleId = cadHandler.shiwTri_SufStyleId(m_doc, m_db, m_civDoc, 1);
            rstSurface_slope.StyleId = cadHandler.shiwCutFill_SurfStyleId(m_doc, m_db, m_civDoc, 2);
            rstSurface_flat.Rebuild();
            rstSurface_slope.Rebuild();
            m_ed.Regen();
            m_ed.UpdateScreen();
            //m_ed.WriteMessage("RFRESHPROJECT ");

            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                cutfillSurface_paste = commandHandler.GetWriteObject<TinSurface>(m_db, cutfillSurfaceid);
                cutfillSurface_paste.Erase();
                oSurface = commandHandler.GetWriteObject<TinVolumeSurface>(m_db, oSurfaceid);
                oSurface.Erase();
                m_trans.Commit();
                m_trans.Dispose();
            }


            #endregion
            DateTime t11 = DateTime.Now;
            m_ed.WriteMessage("11、【绘制】挖区：" + (t11 - t10).ToString() + "\n");

            #region 信息输出
            //drawEachTriBlocks(flatTriblocks, allTris, allPts, 1);
            //drawEachTriBlocks(slopeTriblocks, allTris, allPts, 2);
            //drawBound(flatBounds, allPts, 2);
            //drawBound(slopeBounds, allPts, 4);
            oSurface0.StyleId = m_civDoc.Styles.SurfaceStyles["_No Display"];
            oSurface1.StyleId = m_civDoc.Styles.SurfaceStyles["_No Display"]; ;
            //m_ed.WriteMessage("RFRESHPROJECT ");
            m_ed.WriteMessage("【耗时统计分析】\n");
            m_ed.WriteMessage("点数：" + allPts.Length + "线数：" + allEdges.Length + "面数：" + allTris.Length + "\n");
            m_ed.WriteMessage("【【总耗时】】：" + (t11 - t0).ToString() + "\n");



            double flatVolu = flatArea * ultraDepth;
            double slopeVolu = slopeArea * ultraWidth * (1.0/Math.Sqrt(1+slope*slope));
            string info = "开挖体积：" + cutVolu.ToString("0.00") + unit_Volu + "；   超挖体积：" + (flatVolu + slopeVolu).ToString("0.00") + unit_Volu+
                            "\n-----------------------------：" +
                            "\n其中，开（超）挖总面积：" + (flatArea + slopeArea).ToString("0.00") + unit_Area +
                            "\n（1）超深面积：" + flatArea.ToString("0.00") + unit_Area + "； 超深体积：" + flatVolu.ToString("0.00") + unit_Volu +
                            "\n（2）超宽面积：" + slopeArea.ToString("0.00") + unit_Area + "； 超宽体积：" + slopeVolu.ToString("0.00") + unit_Volu +

                            "\n-----------------------------\n【计算总耗时】：" + (t11 - t0).TotalSeconds.ToString("0.00") + "秒\n" +
                            "计算点数：" + allPts.Length + "线数：" + allEdges.Length + "面数：" + allTris.Length + "\n";
            showResults(info);
            #endregion
        }


        //合成曲面
        private void button2_Click(object sender, EventArgs e)
        {
            m_ed.WriteMessage("RFRESHPROJECT ");
            DateTime t0 = DateTime.Now;
            #region [0]基本数据
            ObjectId oSurfaceid0 = surfaceIdsList[cmbox_terrainSurface.SelectedIndex];
            TinSurface oSurface0 = commandHandler.GetOpenObject<TinSurface>(m_db, oSurfaceid0);

            ObjectId oSurfaceid1 = surfaceIdsList[cmbox_digSurface.SelectedIndex];
            TinSurface oSurface1 = commandHandler.GetOpenObject<TinSurface>(m_db, oSurfaceid1);

            if (oSurfaceid0 == oSurfaceid1)
            {
                MessageBox.Show("两个曲面相同，请选择不同的曲面进行计算");
                return;
            }
            #endregion

            #region[1]√选择体积曲面oSurface，用于计算超挖
            ObjectId oSurfaceid = TinVolumeSurface.Create("体积曲面-" + oSurface0.Name + "(上)-" + oSurface1.Name + "下",
                                                                oSurfaceid0, oSurfaceid1);
            TinVolumeSurface oSurface = commandHandler.GetOpenObject<TinVolumeSurface>(m_db, oSurfaceid);
            double cutVolu = oSurface.GetVolumeProperties().AdjustedCutVolume;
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

            DateTime t3 = DateTime.Now;
 
            #region [4]√获取C3D的点和面信息
            shiwPoint[] allPts = cadHandler.getSurfacePts(cutfillSurface_paste.Vertices);
            shiwTriangle[] allTris = cadHandler.getSurfaceTris(cutfillSurface_paste.Triangles);
            #endregion
            m_ed.WriteMessage("\n点数：" + allPts.Length + "面数：" + allTris.Length + "\n");
            DateTime t4 = DateTime.Now;
            m_ed.WriteMessage("04、【API】点面信息：" + (t4 - t3).ToString() + "\n");

            #region[5]√遍历切割，点面扩容
            //设置切割水位
            double wtlevel = 0.0;

            //删除高于水位的三角形
            List<int> toDeleteTris = new List<int>();
            for (int i = 0; i < allTris.Length; i = i + 1)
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
                    update_TriPt_Info(i, pmax, pmin, wtlevel, ref allTris, ref allPts, ref addedTris, ref addedPts, ref newPtNo);
                    update_TriPt_Info(i, pmid, pmin, wtlevel, ref allTris, ref allPts, ref addedTris, ref addedPts, ref newPtNo);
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

            DateTime t8 = DateTime.Now;

            #region[9]√求连接成块儿的三角形connectTriangles 
            List<List<int>> allTriblocks = new List<List<int>>();
            allTriblocks = getTriBlocks(allTris);
            #endregion
            DateTime t9 = DateTime.Now;
            m_ed.WriteMessage("09、【计算】分块：" + (t9 - t8).ToString() + "其中平面：" + allTriblocks.Count + "块\n");

            #region [10]计算内外边界
            List<List<shiwBoundary>> allBlock_bounds = new List<List<shiwBoundary>>();
            //计算边界
            foreach (List<int> block in allTriblocks)
            {
                allBlock_bounds.Add(findAllBounds2(block, allTris, allEdges, allPts));
            }
            reOrderBounds(ref allBlock_bounds);//确定边界类型
            List<shiwBoundary> allBounds = flattenBounds(allBlock_bounds);
            #endregion
            DateTime t10 = DateTime.Now;
            m_ed.WriteMessage("10、【计算】边界：" + (t10 - t9).ToString() + "其中边界" + allBounds.Count + "条.\n");

            #region[11]曲面开挖、保留与合成
            //复制两个结果曲面
            ObjectId rstSurface_baseId = TinSurface.Create(m_db, "原曲面A（天然）");
            TinSurface rstSurface_base = commandHandler.GetOpenObject<TinSurface>(m_db, rstSurface_baseId);
            rstSurface_base.PasteSurface(oSurface.GetVolumeProperties().BaseSurface);

            ObjectId rstSurface_compareId = TinSurface.Create(m_db, "原曲面B（设计）");
            TinSurface rstSurface_compare = commandHandler.GetOpenObject<TinSurface>(m_db, rstSurface_compareId);
            rstSurface_compare.PasteSurface(oSurface.GetVolumeProperties().ComparisonSurface);

            //原曲面A-通过边界来隐藏
            for (int i = 0; i < allBounds.Count; i = i + 1)
            {
                shiwBoundary bound = allBounds[i];
                rstSurface_base.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, SurfaceBoundaryType.Hide, true);
            }

            //原曲面B-通过边界来显示
            for (int i = 0; i < allBounds.Count; i = i + 1)
            {
                shiwBoundary bound = allBounds[i];
                rstSurface_compare.BoundariesDefinition.AddBoundaries(bound.pt2ds, 1.0, bound.Type, true);
            }

            //删除所有临时曲面
            //using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            //{
            //    cutfillSurface_paste = commandHandler.GetWriteObject<TinSurface>(m_db, cutfillSurfaceid);
            //    cutfillSurface_paste.Erase();

            //    oSurface = commandHandler.GetWriteObject<TinVolumeSurface>(m_db, oSurfaceid);
            //    oSurface.Erase();

            //    rstSurface_base = commandHandler.GetWriteObject<TinSurface>(m_db, rstSurface_baseId);
            //    rstSurface_base.Erase();

            //    rstSurface_compare = commandHandler.GetWriteObject<TinSurface>(m_db, rstSurface_compareId);
            //    rstSurface_compare.Erase();

            //    m_trans.Commit();
            //    m_trans.Dispose();
            //}

            ////样式和刷新
            m_ed.Regen();
            m_ed.UpdateScreen();
            //m_ed.WriteMessage("RFRESHPROJECT ");
            #endregion
            DateTime t11 = DateTime.Now;
            m_ed.WriteMessage("11、【绘制】合成：" + (t11 - t10).ToString() + "\n");

            #region 信息输出
            //drawEachTriBlocks(flatTriblocks, allTris, allPts, 1);
            //drawEachTriBlocks(allTriblocks, allTris, allPts, 2);
            drawBound(allBounds, allPts, 4);
            //oSurface0.StyleId = m_civDoc.Styles.SurfaceStyles["_No Display"];
            //oSurface1.StyleId = m_civDoc.Styles.SurfaceStyles["_No Display"]; ;
            //m_ed.WriteMessage("RFRESHPROJECT ");

            string info = "开挖体积：" + cutVolu.ToString("0.00") + unit_Volu +
                            "\n-----------------------------\n【计算总耗时】：" + (t11 - t0).TotalSeconds.ToString("0.00") + "秒\n" +
                            "计算点数：" + allPts.Length + "线数：" + allEdges.Length + "面数：" + allTris.Length + "\n" +
                            "完成粘贴曲面，已导出为LandXML！";
            showResults(info);
            #endregion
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
        private List<shiwBoundary> findAllBounds2(List<int> block, shiwTriangle[] allTris, shiwEdge[] allEdges, shiwPoint[] allPts)
        {
            List<shiwBoundary> all_bounds = new List<shiwBoundary>();

            #region【1】获取边界边

            //三角形属性重置，将block里的设置为存在
            foreach (shiwTriangle t in allTris)
            {
                if (t != null) t.isExsited = false;
            }
            foreach (int i in block)
                allTris[i].isExsited = true;

            //重置边属性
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
            #endregion

            #region【2】给点分类，多源点和单源点
            //把邻边的点都摘出来
            List<int> allBoundPoints = new List<int>();
            for (int i = 0; i < blockEdges.Count; i = i + 1)
            {
                allBoundPoints.Add(allEdges[blockEdges[i]].ipa);
                allBoundPoints.Add(allEdges[blockEdges[i]].ipb);
            }
            List<int> cleanPoints = allBoundPoints.Distinct().ToList();
            #endregion
            //drawPts(cleanPoints, allPts);

            //【3】遍历所有边界边(boundary),单条边界的终止条件是起点终点重合
            foreach (int iEdge in blockEdges)
            {
                if (allEdges[iEdge].isBoundary == false) continue;

                //初始值为自己的起点
                int next = allEdges[iEdge].ipa;

                //先计算1型内边界
                List<int> single_bound = new List<int>();
                single_bound.Add(next);
                do
                {
                    //计算下一个点
                    next = getNextInnerBoundaryPt2(ref allPts, next, allTris, allEdges);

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
                } while (single_bound.Last() != allEdges[iEdge].ipa);
            }
            return all_bounds;
        }
        //获取邻点里的下一个未访问点
        private int getNextInnerBoundaryPt2(ref shiwPoint[] allPts, int iStart, shiwTriangle[] allTris, shiwEdge[] allEdges)
        {
            //if(!allPts[iStart].isMultiBounded)
            //    allPts[iStart].visited = true;//常规点设置为访问过了，非常规点不能设置因为可能重复访问

            List<int> nbEdges = allPts[iStart].neighbourEdges;
            foreach (int iEdge in nbEdges)
            {
                shiwEdge ed = allEdges[iEdge];
                if (ed.isBoundary == false) continue;

                //查询该邻边的邻面
                ed.isBoundary = false;

                if (iStart == ed.ipa)
                {
                    return ed.ipb;
                }
                else
                {
                    return ed.ipa;
                }
            }
            return iStart;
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


        private void showResults( string infos)
        {
            if (infos == "") return;
            btn_cancel.Text = "退出";
            button1.Visible = false;

            rstBox.Text = infos;

            this.MinimumSize = new System.Drawing.Size(450, 450);
            this.Size = new System.Drawing.Size(450, 450);
            this.Refresh();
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

    }
}
