using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using netDxf;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.ApplicationServices;
using Shiw.Widget.ProgressBar;
using Autodesk.AutoCAD.ApplicationServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Autodesk.AutoCAD.Colors;

namespace shiw_C3D.Handler
{
    class geomHandler
    {

        #region
        // 三点关系
        // 0 --> 共线或者同点 
        // 1 --> 顺时针
        // 2 --> 逆时针 
        //https://www.geeksforgeeks.org/orientation-3-ordered-points/
        public static int orientation_XYPlane(Point3d p1, Point3d p2, Point3d p3)
        {
            // See 10th slides from following link for derivation 
            // of the formula 
            double val = (p2.Y - p1.Y) * (p3.X - p2.X) - (p2.X - p1.X) * (p3.Y - p2.Y);

            if (val.CompareTo(0.0) == 0) return 0;  // colinear 

            return (val > 0) ? 1 : 2; // clock or counterclock wise 
        }

        #endregion

        #region [1]多边形质心、内部判断算法
        //寻找质心
        public static Vector2  Get_Polygon_InnerPt(List<netDxf.Entities.LwPolylineVertex> polygon)
        {
            Vector2 centriod = new Vector2(0,0);

            if (polygon.Count == 0) return centriod;

            centriod = Calculate_PolygonCentroid(polygon);
            Console.WriteLine(centriod.X.ToString(), centriod.Y.ToString());
            if (Check_PointInsidePolygon(polygon, centriod) == true)
                return centriod;//.WriteMessage("质心处就返回了" + centriod.ToString + vbLf)
            else
            {
                for (int i = 0; i < polygon.Count - 2; i++)//每三个点的质心去测试，直到点在polygon内
                {
                    List<netDxf.Entities.LwPolylineVertex> triangleTest = new List<netDxf.Entities.LwPolylineVertex>();
                    triangleTest.Add(polygon[i]);
                    triangleTest.Add(polygon[i + 1]);
                    triangleTest.Add(polygon[i + 2]);
                    triangleTest.Add(polygon[i]);
                    Vector2 cent_TriangleTest = Calculate_PolygonCentroid(triangleTest);
                    
                    if (Check_PointInsidePolygon(polygon, cent_TriangleTest) == true)//三点循环
                        return cent_TriangleTest;
                }
            }
            return centriod;
        }//Get_Polygon_InnerPt

        //理论质心
        public static Vector2 Calculate_PolygonCentroid(List<netDxf.Entities.LwPolylineVertex> polygon)
        {
            //算法来源 https://en.wikipedia.org/wiki/Centroid#Centroid_of_a_polygon

            if (polygon.Count == 0) return new Vector2(0, 0);

            double polygon_area = Calculate_SignedPolygonArea(polygon);
            // Find the centroid.
            double X = 0.0;
            double Y = 0.0;
            double X0 = 0.0;
            double Y0 = 0.0;
            double X1 = 0.0;
            double Y1 = 0.0;
            double a = 0.0;

            for (int i = 0; i < polygon.Count - 1; i++)
            {
                X0 = polygon[i].Position.X;
                Y0 = polygon[i].Position.Y;
                X1 = polygon[i + 1].Position.X;
                Y1 = polygon[i + 1].Position.Y;
                a = X0 * Y1 - X1 * Y0;
                X += ((X0 + X1) * a) / (6.0 * polygon_area);
                Y += ((Y0 + Y1) * a) / (6.0 * polygon_area);
            }
            return new Vector2(X, Y);
        }//Calculate_PolygonCentroid

        //多边形面积
        public static double Calculate_SignedPolygonArea(List<netDxf.Entities.LwPolylineVertex> polygon)
        {
            if (polygon.Count == 0) return 0.0;

            double X0 = 0.0;
            double Y0 = 0.0;
            double X1 = 0.0;
            double Y1 = 0.0;
            double a = 0.0;
            double signedArea = 0.0;

            for (int i = 0; i < polygon.Count - 1; i++)
            {

                X0 = polygon[i].Position.X;
                Y0 = polygon[i].Position.Y;
                X1 = polygon[i + 1].Position.X;
                Y1 = polygon[i + 1].Position.Y;
                a = X0 * Y1 - X1 * Y0;
                signedArea += a;
            }
            signedArea *= 0.5;

            return signedArea;
        }//Calculate_SignedPolygonArea

        //多边形面积
        public static double Calculate_SignedPolygonArea(Point3dCollection polygon)
        {
            if (polygon.Count == 0) return 0.0;

            double X0 = 0.0;
            double Y0 = 0.0;
            double X1 = 0.0;
            double Y1 = 0.0;
            double a = 0.0;
            double signedArea = 0.0;

            for (int i = 0; i < polygon.Count - 1; i++)
            {

                X0 = polygon[i].X;
                Y0 = polygon[i].Y;
                X1 = polygon[i + 1].X;
                Y1 = polygon[i + 1].Y;
                a = X0 * Y1 - X1 * Y0;
                signedArea += a;
            }
            signedArea *= 0.5;

            return signedArea;
        }//Calculate_SignedPolygonArea

        //多边形面积
        public static double TriangleArea(Point3d a, Point3d b, Point3d c)
        {
            double signedArea = 0.0;

            signedArea = a.X * b.Y - b.X * a.Y;
            signedArea += b.X * c.Y - c.X * b.Y;
            signedArea += c.X * a.Y - a.X * c.Y;

            signedArea *= 0.5;

            return Math.Abs(signedArea);
        }//Calculate_SignedPolygonArea

        //点是否在内部，netdxf版本，polygon的起点终点可以重合
        public static bool Check_PointInsidePolygon(List<netDxf.Entities.LwPolylineVertex> polygon, Vector2 pt)
        {
            // Get the vector2.
            List<Vector2> mPts = new List<Vector2>();
            foreach (netDxf.Entities.LwPolylineVertex vertex in polygon)
            {
                mPts.Add(vertex.Position);
            }

            netDxf.BoundingRectangle boundingbox = new netDxf.BoundingRectangle(mPts);
            if (boundingbox.PointInside(pt) == false)
            {
                return false; //不在boundingbox内部，直接返回
            }
            else
            {
                int nvert = polygon.Count; //PNPoly算法 http://www.bubuko.com/infodetail-2359025.html 
                int crossings = 0;

                for (int i = 0; i < nvert; i++)
                {
                    int j;
                    if (i == 0)
                        j = nvert - 1;
                    else
                        j = i - 1;

                    double ratio = (mPts[j].X - mPts[i].X) / (mPts[j].Y - mPts[i].Y);
                    if (((mPts[i].Y > pt.Y) != (mPts[j].Y > pt.Y)) && (pt.X < ratio * (pt.Y - mPts[i].Y) + mPts[i].X))
                    {
                        crossings = crossings + 1;
                    }
                }

                if (crossings % 2 == 0)
                    return false;//不在内部
                else
                    return true;
            }

        }//Check_PointInsidePolygon

        //点是否在内部,常规2d数组，polygon的起点终点可以重合
        public static bool Check_PointInsidePolygon(List<Point2d> polygon0, Point2d pt0)
        {
            //赋值
            Vector2 pt = new Vector2(pt0.X, pt0.Y );
            List<netDxf.Entities.LwPolylineVertex> polygon = new List<netDxf.Entities.LwPolylineVertex>();
            foreach (Point2d pot2d in polygon0)
            {
                polygon.Add(new netDxf.Entities.LwPolylineVertex(pot2d.X, pot2d.Y));
            }

            // 计算，与Check_PointInsidePolygon(List<netDxf.Entities.LwPolylineVertex> polygon, Vector2 pt)一致
            List<Vector2> mPts = new List<Vector2>();
            foreach (netDxf.Entities.LwPolylineVertex vertex in polygon)
            {
                mPts.Add(vertex.Position);
            }

            netDxf.BoundingRectangle boundingbox = new netDxf.BoundingRectangle(mPts);
            if (boundingbox.PointInside(pt) == false)
            {
                return false; //不在boundingbox内部，直接返回
            }
            else
            {
                int nvert = polygon.Count; //PNPoly算法 http://www.bubuko.com/infodetail-2359025.html 
                int crossings = 0;

                for (int i = 0; i < nvert; i++)
                {
                    int j;
                    if (i == 0)
                        j = nvert - 1;
                    else
                        j = i - 1;

                    double ratio = (mPts[j].X - mPts[i].X) / (mPts[j].Y - mPts[i].Y);
                    if (((mPts[i].Y > pt.Y) != (mPts[j].Y > pt.Y)) && (pt.X < ratio * (pt.Y - mPts[i].Y) + mPts[i].X))
                    {
                        crossings = crossings + 1;
                    }
                }

                if (crossings % 2 == 0)
                    return false;//不在内部
                else
                    return true;
            }

        }//Check_PointInsidePolygon

        //点是否在内部,常规3d数组，polygon的起点终点可以重合
        public static bool Check_PointInsidePolygon(List<Point3d> polygon0, Point3d pt0)
        {
            //赋值
            Vector2 pt = new Vector2(pt0.X, pt0.Y);
            List<netDxf.Entities.LwPolylineVertex> polygon = new List<netDxf.Entities.LwPolylineVertex>();
            foreach (Point3d pot3d in polygon0)
            {
                polygon.Add(new netDxf.Entities.LwPolylineVertex(pot3d.X, pot3d.Y));
            }

            // 计算，与Check_PointInsidePolygon(List<netDxf.Entities.LwPolylineVertex> polygon, Vector2 pt)一致
            List<Vector2> mPts = new List<Vector2>();
            foreach (netDxf.Entities.LwPolylineVertex vertex in polygon)
            {
                mPts.Add(vertex.Position);
            }

            netDxf.BoundingRectangle boundingbox = new netDxf.BoundingRectangle(mPts);
            if (boundingbox.PointInside(pt) == false)
            {
                return false; //不在boundingbox内部，直接返回
            }
            else
            {
                int nvert = polygon.Count; //PNPoly算法 http://www.bubuko.com/infodetail-2359025.html 
                int crossings = 0;

                for (int i = 0; i < nvert; i++)
                {
                    int j;
                    if (i == 0)
                        j = nvert - 1;
                    else
                        j = i - 1;

                    double ratio = (mPts[j].X - mPts[i].X) / (mPts[j].Y - mPts[i].Y);
                    if (((mPts[i].Y > pt.Y) != (mPts[j].Y > pt.Y)) && (pt.X < ratio * (pt.Y - mPts[i].Y) + mPts[i].X))
                    {
                        crossings = crossings + 1;
                    }
                }

                if (crossings % 2 == 0)
                    return false;//不在内部
                else
                    return true;
            }

        }//Check_PointInsidePolygon       

        //点是否在内部,常规3d数组，polygon的起点终点可以重合
        public static bool Check_PointInsidePolygon(Curve polygon0, Point3d pt0)
        {
            //赋值
            Point3dCollection curvePts = new Point3dCollection();
            polygon0.GetStretchPoints(curvePts);

            //转换为netDxf的参数
            Vector2 pt = new Vector2(pt0.X, pt0.Y);
            List<netDxf.Entities.LwPolylineVertex> polygon = new List<netDxf.Entities.LwPolylineVertex>();
            foreach (Point3d pot3d in curvePts)
            {
                polygon.Add(new netDxf.Entities.LwPolylineVertex(pot3d.X, pot3d.Y));
            }

            // 计算，与Check_PointInsidePolygon(List<netDxf.Entities.LwPolylineVertex> polygon, Vector2 pt)一致
            List<Vector2> mPts = new List<Vector2>();
            foreach (netDxf.Entities.LwPolylineVertex vertex in polygon)
            {
                mPts.Add(vertex.Position);
            }

            netDxf.BoundingRectangle boundingbox = new netDxf.BoundingRectangle(mPts);
            if (boundingbox.PointInside(pt) == false)
            {
                return false; //不在boundingbox内部，直接返回
            }
            else
            {
                int nvert = polygon.Count; //PNPoly算法 http://www.bubuko.com/infodetail-2359025.html 
                int crossings = 0;

                for (int i = 0; i < nvert; i++)
                {
                    int j;
                    if (i == 0)
                        j = nvert - 1;
                    else
                        j = i - 1;

                    double ratio = (mPts[j].X - mPts[i].X) / (mPts[j].Y - mPts[i].Y);
                    if (((mPts[i].Y > pt.Y) != (mPts[j].Y > pt.Y)) && (pt.X < ratio * (pt.Y - mPts[i].Y) + mPts[i].X))
                    {
                        crossings = crossings + 1;
                    }
                }

                if (crossings % 2 == 0)
                    return false;//不在内部
                else
                    return true;
            }

        }//Check_PointInsidePolygon       
        #endregion


        #region [2]多段线\直线相交算法
        //两根多段线相交求交点
        public static Point2dCollection Calcutae_2PLines_intersectPt(Point2dCollection a, Point2dCollection b)
        {
            Point2dCollection intersects = new Point2dCollection();
            int a_pts = a.Count;
            int b_pts = b.Count;

            for (int i = 0; i < a_pts - 1; i++)
            {
                Point2d a0 = a[i];
                Point2d a1 = a[i + 1];

                for (int j = 0; j < b_pts - 1; j++)
                {
                    Point2d b0 = b[j];
                    Point2d b1 = b[j + 1];

                    Point2d rst;
                    if (Calcutae_2Lines_intersectPt(a0, a1, b0, b1, out rst))
                        intersects.Add(rst);
                }
            }

            return intersects;
        }//Calcutae_2PLines_intersectPt

        //两个直线相交求内交点
        public static bool Calcutae_2Lines_intersectPt(Point2d l1a, Point2d l1b, Point2d l2a, Point2d l2b, out Point2d insct)
        {
            insct = Point2d.Origin;


            double A1 = l1a.Y - l1b.Y;
            double B1 = l1b.X - l1a.X;
            double C1 = (l1a.X - l1b.X) * l1a.Y + (l1b.Y - l1a.Y) * l1a.X;


            double A2 = l2a.Y - l2b.Y;
            double B2 = l2b.X - l2a.X;
            double C2 = (l2a.X - l2b.X) * l2a.Y + (l2b.Y - l2a.Y) * l2a.X;



            double delta = A1 * B2 - A2 * B1;

            if (delta == 0)
            {
                //throw new ArgumentException("Lines are parallel");
                return false;
            }

            double x = (B2 * C1 - B1 * C2) / delta;
            double y = (A1 * C2 - A2 * C1) / delta;
            if ((x - l1a.X) * (x - l2a.X) < 0 && (y - l1a.Y) * (y - l2a.Y) < 0)
            {
                //有段内交点，记录
                insct = new Point2d(x, y);
            }
            else
            {
                //没有段内交点，退出
                return false;
            }

            return true;
        }//Calcutae_2Lines_intersectPt

        //多边形polyline自相交
        public static bool Check_PlineSelfIntersect(Database db, Polyline3d polyline)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                DBObjectCollection entities = new DBObjectCollection();
                polyline.Explode(entities);

                for (int i = 0; i < entities.Count; ++i)
                {
                    for (int j = i + 1; j < entities.Count; ++j)
                    {
                        Curve curve1 = entities[i] as Curve;
                        Curve curve2 = entities[j] as Curve;
                        Point3dCollection points = new Point3dCollection();
                        curve1.IntersectWith(
                            curve2,
                            Intersect.OnBothOperands,
                            points,
                            IntPtr.Zero,
                            IntPtr.Zero);

                        foreach (Point3d point in points)
                        {
                            // Make a check to skip the start/end points since they are connected vertices
                            if (point == curve1.StartPoint || point == curve1.EndPoint)
                            {
                                if (point == curve2.StartPoint || point == curve2.EndPoint)
                                {
                                    // If two consecutive segments, then skip
                                    if (j == i + 1)
                                    {
                                        continue;
                                    }
                                }
                            }
                            else
                            {
                                return true;//相交
                            }
                        }
                    }
                    // Need to be disposed explicitely since entities are not DB resident
                    entities[i].Dispose();
                }
            }
            return false;
        }//Check_PlineSelfIntersect pl3d

        //多边形netdxf-polyline自相交
        public static bool Check_PlineSelfIntersect(Database db, List<netDxf.Entities.LwPolylineVertex> polygon)
        {
            if (polygon.Count == 0) return false;

            Point3dCollection p3d = new Point3dCollection();          
            foreach (netDxf.Entities.LwPolylineVertex pt in polygon)
            {
                p3d.Add(new Point3d(pt.Position.X,pt.Position.Y,0));
            }

            Polyline3d pl = new Polyline3d(0, p3d, false);

            return Check_PlineSelfIntersect(db, pl);
        }//Check_PlineSelfIntersect netdxf

        //直线和路线的最近交点
        public static bool get_line_align_isct(Database db, Point2d pa, Point2d pb, Alignment al, out Point2d nearestPt)
        {
            nearestPt = new Point2d();

            //[1]创建直线
            Point3d centerPoint = new Point3d(pa.X, pa.Y, 0.0);
            Point3d endPoint = new Point3d(pb.X, pb.Y, 0.0);
            Line line = new Line(centerPoint, endPoint);

            //[2]计算交点
            Point3dCollection points = new Point3dCollection();
            line.IntersectWith(
                al,
                Intersect.ExtendThis,
                points,
                IntPtr.Zero,
                IntPtr.Zero);

            //[3]确定最短点
            if (points.Count == 0) return false;

            double minLen = points[0].DistanceTo(centerPoint);//第一个交点距离中心的距离
            foreach (Point3d pt3d in points)
            {
                double newleng = pt3d.DistanceTo(centerPoint);

                if (newleng <= minLen || Math.Abs(newleng - minLen) < 1e-5)
                {
                    nearestPt = new Point2d(pt3d.X, pt3d.Y);
                    minLen = newleng;
                }
                    
            }

            return true;
        }

        //直线(al1)垂足(p0)外(alo,dire)指定距离(dis)的点
        public static bool get_perpend_Pt(Document doc, Database db, 
                                          Point2d pa, Point2d pb,
                                          ObjectId alId, double swath, bool half,
                                          out Point2d prependPt)
        {
            prependPt = new Point2d(0, 0);

            //【1】有效性核查
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(db, alId);
            if (oAlign == null)
            {
                return false;
            }

            //【2】计算桩号
            double station = 0.0;
            double offset = 0.0;
            try
            {
                oAlign.StationOffset(pb.X, pb.Y, ref station, ref offset);
            }
            catch
            {
                return false;
            }
            

            //【3】左中右三个点
            Point2dCollection pts = cadHandler.get_sapLine_Pts(doc, db, alId, station, swath, half);

            //【4】向量点积
            Vector2d line0 = new Vector2d(pb.X - pa.X, pb.Y - pa.Y).GetNormal();
            Vector2d line1 = new Vector2d(pts[0].X - pts[1].X, pts[0].Y - pts[1].Y).GetNormal();
            double dir = line0.X * line1.X + line0.Y * line1.Y;
            //doc.Editor.WriteMessage("\n【垂直桩号】：" + oAlign.Name +""+ station);
            //doc.Editor.WriteMessage("\npa：" + pa + "; pb:" + pb);
            //doc.Editor.WriteMessage("\n中心pt1：" + pts[1] + "; 左pt0:" + pts[0] + "; 右pt2:" + pts[2]);
            //doc.Editor.WriteMessage("\n原始向量：" + line0.ToString());
            //doc.Editor.WriteMessage("\n垂直向量：" + line1.ToString());
            //doc.Editor.WriteMessage("\n点积：" + dir.ToString());

            if (dir > 0)
            {
                prependPt = new Point2d(pts[0].X, pts[0].Y);
            }
            else
            {
                prependPt = new Point2d(pts[2].X, pts[2].Y);
            }

            return true;
        }


        //获取两条直线的夹角
        public static double Get_2Lines_Angle(Point2dCollection line1, Point2dCollection line2)
        {
            Vector3d v1 = new Vector3d(line1[0].X - line1[1].X, line1[0].Y - line1[1].Y, 0);
            Vector3d v2 = new Vector3d(line2[0].X - line2[1].X, line2[0].Y - line2[1].Y, 0);
            Vector3d referencePlane = new Vector3d(0, 0, 1);

            return v1.GetAngleTo(v2, referencePlane);
        }

        //获取一条有方向的测线ml
        public static Point2dCollection Get_LRlineVetices(Alignment al, Line ml)
        {
            Point2dCollection result = new Point2dCollection(2);

            double mStation = 0.0;
            double mOffset = 0.0;
            Plane xyPlane = new Plane(new Point3d(0, 0, 0), new Vector3d(0, 0, 1));

            try
            {
                al.StationOffset(ml.StartPoint.X, ml.StartPoint.Y, ref mStation, ref mOffset);
                //shiwCommands.m_Editor.WriteMessage(“【使用测线startPoint】：” + ml.StartPoint.ToString + ",偏移值：" + mOffset.ToString + vbLf）
            }
            catch
            {
                al.StationOffset(ml.EndPoint.X, ml.EndPoint.Y, ref mStation, ref mOffset);
                mOffset = mOffset * -1.0;
                //shiwCommands.m_Editor.WriteMessage(“【使用测线endPoint】：” +  ml.EndPoint.ToString + “，偏移值：” + mOffset.ToString + vbLf）
            }

            if (mOffset < 0)
            {
                result.Add(ml.StartPoint.Convert2d(xyPlane));
                result.Add(ml.EndPoint.Convert2d(xyPlane));
            }
            else
            {
                result.Add(ml.EndPoint.Convert2d(xyPlane));
                result.Add(ml.StartPoint.Convert2d(xyPlane));
            }

            return result;
        }//Get_LRlineVetices

        //获取某个桩号左右offset上的点（折点存在问题）
        public static Point2dCollection Get_OffsetPoints(Alignment al, double station, double leftOffset, double rightOffset)
        {
            Point2dCollection result = new Point2dCollection(2);
            //Alignment al = commandHandler.GetOpenObject<Alignment>(db, alId);
            double x = 0.0;
            double y = 0.0;

            al.PointLocation(station, -leftOffset, ref x, ref y);
            Point2d pt = new Point2d(x, y);
            result.Add(pt);

            al.PointLocation(station, rightOffset, ref x, ref y);
            pt = new Point2d(x, y);
            result.Add(pt);

            return result;
        }//Get_OffsetPoints


        //计算折点的角平分线
        public static Point2dCollection line_bisector(Document m_doc, Database m_db, 
                                                      ObjectId alignId, AlignmentEntity preEnt, AlignmentEntity afterEnt,
                                                      double sta, double swath)
        {
            Point2dCollection p2d = new Point2dCollection();
            Point2d center = new Point2d();
            Point2d center0 = new Point2d();//上一个点，用于确认方向
            Point2d center1 = new Point2d();//下一个点，用于确认方向

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return p2d;
            //if (iEnt == oAlign.Entities.Count - 1)
            //    return geomHandler.line_prepend(m_doc, m_db, alignId, sta, swath);
            #endregion

            #region 【2】轴线中点
            double x = 0.0;
            double y = 0.0;
            try
            {
                oAlign.PointLocation(sta, 0.0, ref x, ref y);
                center = new Point2d(x, y);
                oAlign.PointLocation(sta - 1e-3, 0.0, ref x, ref y);
                center0 = new Point2d(x, y);
                oAlign.PointLocation(sta + 1e-3, 0.0, ref x, ref y);
                center1 = new Point2d(x, y);
            }
            catch
            {
                //m_ed.WriteMessage("\n几何底线计算错误，桩号" + sta);
            }
            #endregion

            #region【3】计算
            //[3-1]前一个AlignmentEnt的角度
            //AlignmentEntity preEnt = sortedAlEnts.ElementAt(iEnt);
            double preSlope = geomHandler.direction(m_db, alignId, preEnt, 1);
            double preAngle = angleByDirection(preSlope);

            //[3-2]后一个AlignmentEnt的角度
            //AlignmentEntity afterEnt = sortedAlEnts.ElementAt(iEnt + 1);
            double afterSlope = geomHandler.direction(m_db, alignId, afterEnt, 0);
            double afterAngle = angleByDirection(afterSlope);

            //[3-3]角平分 角度和斜率
            double bisAngle = 0.0;
            if ((center0.X - center.X) * (center1.X - center.X) >= 0)
                bisAngle = 0.5 * (preAngle + afterAngle);
            else
                bisAngle = 90.0 - 0.5 * (preAngle + afterAngle);
            double bisArc = bisAngle * Math.PI / 180.0;
            //m_doc.Editor.WriteMessage("\n【桩号】：" + sta + "\n前角：" + preAngle + ";后角：" + afterAngle + ";均角：" + bisAngle);

            //[3-4]计算两个端点
            Point2d a1 = new Point2d(center.X - swath * Math.Cos(bisArc), center.Y + swath * Math.Sin(bisArc));
            Point2d a2 = new Point2d(center.X + swath * Math.Cos(bisArc), center.Y - swath * Math.Sin(bisArc));

            //[3-5]判断左右，叉乘
            Vector2d line0 = new Vector2d(center1.X - center.X, center1.Y-center.Y).GetNormal();
            Vector2d line1 = new Vector2d(a2.X - a1.X, a2.Y - a1.Y).GetNormal();
            double dir = line0.X * line1.Y - line0.Y * line1.X;
            
            if (dir < 0)
            {
                p2d.Add(a1);
                //cadHandler.gen_TextZ(m_db, m_doc, new Point3d(center.X - swath * Math.Cos(bisArc), center.Y + swath * Math.Sin(bisArc),0.0), "0", 3);
                p2d.Add(center);
                p2d.Add(a2);
            }
            else
            {
                p2d.Add(a2);
                //cadHandler.gen_TextZ(m_db, m_doc, new Point3d(center.X + swath * Math.Cos(bisArc), center.Y - swath * Math.Sin(bisArc), 0.0), "0", 3);
                p2d.Add(center);
                p2d.Add(a1);
            }

            #endregion

            return p2d;
        }

        //计算折点的垂直线
        public static Point2dCollection line_prepend(Document m_doc, Database m_db, ObjectId alignId, double sta, double swath)
        {
            Point2dCollection p2d = new Point2dCollection();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return p2d;
            #endregion

            #region 【2】计算
            double x = 0.0;
            double y = 0.0;
            try
            {
                oAlign.PointLocation(sta, -swath, ref x, ref y);
                p2d.Add(new Point2d(x, y));
                //cadHandler.gen_TextZ(m_db, m_doc, new Point3d(x, y,0.0), "0", 3);

                oAlign.PointLocation(sta, 0.0, ref x, ref y);
                p2d.Add(new Point2d(x, y));

                oAlign.PointLocation(sta, swath, ref x, ref y);
                p2d.Add(new Point2d(x, y));
            }
            catch
            {
                //m_ed.WriteMessage("\n几何底线计算错误，桩号" + sta);
            }
            #endregion

            return p2d;
        }

        //根据斜率 计算角度
        public static double angleByDirection(double d)
        {
            double angle = 0.0;
            double arc = Math.Atan(d);
            angle = arc * 180.0 / Math.PI;

            return angle;
        }

        //计算 折点处 的斜率
        public static double direction(Database m_db, ObjectId alignId, AlignmentEntity myAe, int pos)
        {
            double d = 0.0;
            double dx = 0.0;
            double dy = 0.0;

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return d;
            #endregion


            switch (myAe.EntityType)
            {
                case AlignmentEntityType.Arc:
                    AlignmentArc myArc = myAe as AlignmentArc;
                    //msg = String.Format("Entity{0} is an Arc, length: {1}\n", i, myArc.Length);
                    if (pos == 0)
                    {
                        dx = myArc.CenterPoint.X - myArc.StartPoint.X;
                        dy = myArc.CenterPoint.Y - myArc.StartPoint.Y;

                        d = dx / dy;
                        d = -d;
                    }
                    else if (pos == 1)
                    {
                        dx = myArc.CenterPoint.X - myArc.EndPoint.X;
                        dy = myArc.CenterPoint.Y - myArc.EndPoint.Y;

                        d = dx / dy;
                        d = -d;
                    }
                    break;

                case AlignmentEntityType.Spiral:
                    AlignmentSpiral mySpiral = myAe as AlignmentSpiral;
                    //msg = String.Format("Entity{0} is a Spiral, length: {1}\n", i, mySpiral.Length);

                    if (pos == 0)
                    {
                        Point3d spiralStartP = oAlign.GetPointAtDist(mySpiral.StartStation);
                        Point3d spiralStartP1 = oAlign.GetPointAtDist(mySpiral.StartStation + 1e-6);
                        dx = spiralStartP1.X - spiralStartP.X;
                        dy = spiralStartP1.Y - spiralStartP.Y;
                        d = dy / dx;
                    }
                    else if (pos == 1)
                    {
                        Point3d spiralEndP0 = oAlign.GetPointAtDist(mySpiral.EndStation - 1e-6);
                        Point3d spiralEndP = oAlign.GetPointAtDist(mySpiral.EndStation);
                        dx = spiralEndP.X - spiralEndP0.X;
                        dy = spiralEndP.Y - spiralEndP0.Y;
                        d = dy / dx;
                    }
                    break;
                // we could detect other entity types as well, such as 
                // Tangent, SpiralCurve, SpiralSpiral, etc.

                case AlignmentEntityType.Line:
                    AlignmentLine myLine = myAe as AlignmentLine;
                    //msg = String.Format("Entity{0} is a Line, length: {1}\n", i, myLine.Length);
                    dx = myLine.EndPoint.X - myLine.StartPoint.X;
                    dy = myLine.EndPoint.Y - myLine.StartPoint.Y;
                    d = dy / dx;
                    break;

                default:
                    //msg = String.Format("Entity{0} is not a spiral or arc.\n", i);
                    break;

            }
            // write out the Entity information
            //m_ed.WriteMessage(msg);
            return d;
        }

        //计算 三维直线与水平面的交点
        public static bool pt_intesect_zPlane(Point3d p1, Point3d p2, double z0, ref Point3d rst)
        {
            double z1 = p1.Z;
            double z2 = p2.Z;

            //同边，没有交点，退出
            //double sideDetection = (z1 - z) * (z2 - 2);
            //if (sideDetection > 0 || Math.Abs(sideDetection) < 1e-6)
            //    return false; 

            double m = (z0 - p1.Z)/(p2.Z - p1.Z) ;
            double x = p1.X + m * (p2.X - p1.X);
            double y = p1.Y + m * (p2.Y - p1.Y);

            rst = new Point3d(x, y, z0);

            return true;
        }

        //给多段线边界打网格点，并且只取边界内的点（非闭合边界错了也不管了）
        public static Point3dCollection gen_Pts_inPolygon(Curve ob, double gapX, double gapY)
        {
            Point3dCollection gridPts = new Point3dCollection();

            //打网格
            Point3d minP = ob.Bounds.Value.MinPoint;
            Point3d maxP = ob.Bounds.Value.MaxPoint;
            double H = Math.Abs(maxP.Y - minP.Y);
            double L = Math.Abs(maxP.X - minP.X);

            double nH = Math.Ceiling(H / gapX);
            double nL = Math.Ceiling(L / gapY);
            double p2d_x = 0.0;
            double p2d_y = 0.0;

            //cadHandler.create_new_layer(m_db, m_ed, "拉格朗日质子", 3);
            for (int j = 0; j < nH; j = j + 1)
            {
                for (int k = 0; k < nL; k = k + 1)
                {
                    p2d_x = minP.X + gapX * k;
                    p2d_y = minP.Y + gapX * j;

                    if (geomHandler.Check_PointInsidePolygon(ob, new Point3d(p2d_x, p2d_y, 0.0)))
                            gridPts.Add(new Point3d(p2d_x, p2d_y, 0.0));

                    //绘制到C3D中
                    //cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, 0.0), "拉格朗日质子", 3, lagPtsOnC3d.ToString());
                }
            }

            return gridPts;
        }
        #endregion


        #region [3]CFD计算里的一些几何算法

        //从曲面内插值UV，两次
        public static List<shiwCFDPt> get_interopl_UV(Database m_db, Document m_doc, CivilDocument m_civDoc, ObjectId originSurfaceId,
                                                   List<shiwCFDPt> allUV, List<shiwCFDPt> queryPts, string surfaceName, string styleName)
        {
            Point3dCollection orginU = new Point3dCollection();
            Point3dCollection orginV = new Point3dCollection();

            //提取UV
            foreach (shiwCFDPt p in allUV)
            {
                orginU.Add(new Point3d(p.X, p.Y, p.U));
                orginV.Add(new Point3d(p.X, p.Y, p.V));
            }

            //提取计算点xy坐标
            Point3dCollection lagPts = new Point3dCollection();
            foreach (shiwCFDPt p in queryPts)
            {
                lagPts.Add(new Point3d(p.X, p.Y, 0.0));
            }

            //分别插值
            //DateTime t3 = DateTime.Now;

            Point3dCollection interpolateU = get_SurfaceZ(m_db, m_doc, m_civDoc, originSurfaceId, 
                                                            orginU, lagPts, surfaceName, styleName);
            //DateTime t4 = DateTime.Now;
            //m_doc.Editor.WriteMessage("\n曲面内插值U场： " + ", " + t3.ToString() + "    " + t4.ToString() + "     " + (t4 - t3).ToString());

            Point3dCollection interpolateV = get_SurfaceZ(m_db, m_doc, m_civDoc,  originSurfaceId, 
                                                            orginV, lagPts, surfaceName, styleName);
            //DateTime t5 = DateTime.Now;
            //m_doc.Editor.WriteMessage("\n曲面内插值V场： i=" +  ", " + t4.ToString() + "    " + t5.ToString() + "     " + (t5 - t4).ToString());


            //excelHandler.exportXYZ_txt("C:\\Users\\WangFei\\Desktop\\插值测试\\u.txt", interpolateU);
            //excelHandler.exportXYZ_txt("C:\\Users\\WangFei\\Desktop\\插值测试\\v.txt", interpolateV);


            //重新组合
            List<shiwCFDPt> interpolateUV = new List<shiwCFDPt>();
            int np = lagPts.Count;
            for (int i = 0; i < np; i++)
            {
                Point3d ptU = interpolateU[i];
                Point3d ptV = interpolateV[i];

                interpolateUV.Add(new shiwCFDPt(ptU.X, ptU.Y, ptU.Z, ptV.Z, 0, 0));
            }

            //DateTime t6 = DateTime.Now;
            //m_doc.Editor.WriteMessage("\n曲面内插值UV场_合并： i=" + ", " + t5.ToString() + "    " + t6.ToString() + "     " + (t6 - t5).ToString());

            //excelHandler.exportXYZ_txt("C:\\Users\\WangFei\\Desktop\\插值测试\\UV.txt", interpolateUV);

            return interpolateUV;
        }

        //获取曲面内某点的z值（临时新创建曲面，同时在这里取点）
        public static Point3dCollection get_SurfaceZ(Database m_db, Document m_doc, CivilDocument m_civDoc, ObjectId oriSurfId, 
                                                   Point3dCollection allPts, Point3dCollection localPts, string surfaceName, string styleName)
        {
            Point3dCollection interpolate = new Point3dCollection();

            using (Transaction ts = m_db.TransactionManager.StartTransaction())
            {
                try
                {
                    //用户定义的最原始曲面
                    TinSurface orginSurface = commandHandler.GetOpenObject<TinSurface>(m_db, oriSurfId);

                    //查找创建曲面 使用tin文件是不是更快
                    ObjectId tinSurfaceId = cadHandler.delete_gen_surface(m_db, m_civDoc, surfaceName);
                    TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);
                    oSurface.Erase();

                    //清空所有点
                    //oSurface.DeleteVertices(oSurface.Vertices);

                    //增加新的点
                    oSurface.AddVertices(allPts);

                    //刷新曲面
                    if (oSurface.IsOutOfDate)
                        oSurface.Rebuild();

                    //string filepath = Path.GetDirectoryName(m_db.Filename);
                    //string dwgName = Path.GetFileNameWithoutExtension(m_db.Filename);
                    //string fileName = filepath + "\\" + dwgName + "-"  + DateTime.Now.ToString("HHMMss") +".csv"; 
                    //StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写
                    //foreach (TinSurfaceVertex p in oSurface.Vertices)
                    //{
                    //    sw.Write((p.Location.X).ToString() + "," + (p.Location.Y).ToString() + "," + (p.Location.Z).ToString());
                    //    sw.Write(System.Environment.NewLine);
                    //}
                    //sw.Close();

                    //插值
                    foreach (Point3d p in localPts)
                    {
                        double newZ = 0.0;
                        try
                        {
                            orginSurface.FindElevationAtXY(p.X, p.Y);//对着用户的曲面查找，没有z值就finally去了
                            newZ = oSurface.FindElevationAtXY(p.X, p.Y);
                        }
                        catch
                        {
                        }
                        finally
                        {
                            interpolate.Add(new Point3d(p.X, p.Y, newZ));
                        }

                    }
                    oSurface.Erase();
                    //m_ed.WriteMessage("\n成功生成曲面: {0} \n {1}", tinSurfaceId.ToString(), m_db.Filename);
                }
                catch (System.Exception ex)
                {
                    //m_ed.WriteMessage("\n生成失败: {0}", ex.Message);
                }
                ts.Commit();
                ts.Dispose();
            }

            return interpolate;
        }


        //某单元是否在某点周边范围内，用了AutoCAD的几何单元
        public static bool pt_around_has_sth_inside(Database m_db, Document m_doc,
                                                   Point3d pt, double d, List<Point2dCollection> localPts, string aroundType, int colo)
        {
            bool hasSthInside = false;

            //[1]设置点的周边边界
            Curve originEntity = null;
            originEntity = new Circle(pt, new Vector3d(0, 0, 1), d);

            double xMin = pt.X - d;
            double xMax = pt.X + d;
            double yMin = pt.Y - d;
            double yMax = pt.Y + d;

            if (aroundType == "Circle")
            {
                //圆
                originEntity = new Circle(pt, new Vector3d(0, 0, 1), d);
            }
            else if (aroundType == "Square")
            {
                //方
                Point3dCollection pts = new Point3dCollection();
                DoubleCollection dc = new DoubleCollection();
                pts.Add(new Point3d(xMin, yMax, 0.0));
                pts.Add(new Point3d(xMax, yMax, 0.0));
                pts.Add(new Point3d(xMax, yMin, 0.0));
                pts.Add(new Point3d(xMin, yMin, 0.0));
                dc.Add(0.0);
                dc.Add(0.0);
                dc.Add(0.0);
                dc.Add(0.0);

                originEntity = new Polyline2d(Poly2dType.SimplePoly, pts, 0.0, true, 0.0, 0.0, dc);
            }


            //[2]循环所有敌军线，看是否在内部或者有相交
            if (originEntity == null) return hasSthInside = true;
            if (localPts.Count == 0) return hasSthInside = true;

            //using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            //{
            //BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
            //BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);
            //acBlkTblRec.AppendEntity(originEntity);
            //m_trans.AddNewlyCreatedDBObject(originEntity, true);
            using (Line enemyEntity = new Line())
            {
                foreach (Point2dCollection pl0 in localPts)
                {
                    //[1]粗筛，只要有点在[xyMin,xyMax]里，那就是有内部点，立刻返回yes并退出
                    int i = 0;
                    foreach (Point2d pt0 in pl0)
                    {
                        double X = pt0.X;
                        double Y = pt0.Y;

                        if (X <= xMax && X >= xMin && Y <= yMax && Y >= yMin)
                        {
                            //m_trans.Commit();
                            return hasSthInside = true;
                        }

                        //enemyEntity.AddVertexAt(i, new Point2d(X, Y), 0, 0, 0);
                        if (i == 0) enemyEntity.StartPoint = new Point3d(X, Y, 0);
                        if (i == 1) enemyEntity.EndPoint = new Point3d(X, Y, 0);
                        i = i + 1;
                    }

                    //[2]细筛，判断是否只有一部分相交
                    Point3dCollection insctPts0 = new Point3dCollection();
                    enemyEntity.IntersectWith(originEntity, Intersect.OnBothOperands, insctPts0, IntPtr.Zero, IntPtr.Zero);//OnBothOperands，都不延长的做法

                    if (insctPts0.Count != 0)
                    {
                        //m_trans.Commit();
                        return hasSthInside = true;
                    }

                    //enemyEntity.LayerId = commandHandler.create_new_layer(m_db, m_doc.Editor, colo.ToString(), (short)colo);//绿色
                    //acBlkTblRec.AppendEntity(enemyEntity);
                    //m_trans.AddNewlyCreatedDBObject(enemyEntity, true);
                }

            }
            //绘制hasSthInside = false的
            //originEntity.LayerId = commandHandler.create_new_layer(m_db, m_doc.Editor, colo.ToString(), (short)colo);//绿色
            //acBlkTblRec.AppendEntity(originEntity);
            //m_trans.AddNewlyCreatedDBObject(originEntity, true);

            //    m_trans.Commit();
            //    m_trans.Dispose();
            //}

            return hasSthInside;
        }


        //某单元是否在某点周边范围内，纯数学算法
        public static bool pt_around_has_sth_inside(Point3d pt, double d, List<Point2dCollection> localPts)
        {
            bool hasSthInside = false;
            if (localPts.Count == 0) return hasSthInside = true;

            //[1]四周边界
            double xMin = pt.X - d;
            double xMax = pt.X + d;
            double yMin = pt.Y - d;
            double yMax = pt.Y + d;

            Point2dCollection originEntity = new Point2dCollection();
            originEntity.Add(new Point2d(xMin, yMax));
            originEntity.Add(new Point2d(xMax, yMax));
            originEntity.Add(new Point2d(xMax, yMin));
            originEntity.Add(new Point2d(xMin, yMin));
            originEntity.Add(new Point2d(xMin, yMax));

            //[2]循环所有敌军线，看是否在内部或者有相交
            foreach (Point2dCollection pl0 in localPts)
            {
                //[1]粗筛，只要有点在[xyMin,xyMax]里，那就是有内部点，立刻返回yes并退出
                foreach (Point2d pt0 in pl0)
                {
                    double X = pt0.X;
                    double Y = pt0.Y;

                    if (X <= xMax && X >= xMin && Y <= yMax && Y >= yMin)
                    {
                        return hasSthInside = true;
                    }
                }

                //[2]细筛，判断是否只有一部分相交
                Point2dCollection insctPts0 = new Point2dCollection();
                insctPts0 = Calcutae_2PLines_intersectPt(originEntity, pl0);//OnBothOperands，都不延长的做法

                if (insctPts0.Count != 0)
                {
                    //m_trans.Commit();
                    return hasSthInside = true;
                }

            }


            return hasSthInside;
        }
        #endregion


        #region [4]截图算法
        //对AutoCAD的视口进行放大，其中PMin和pMax可以不用写。
        public static void Draw_zoom(Document acDoc, Database acCurDb, Point3d pMin, Point3d pMax)
        {
            //当前窗口
            int nCurVport = System.Convert.ToInt32(Application.GetSystemVariable("CVPORT"));
            Point3d vMin;
            Point3d vMax;

            // Get the extents of the current space when no points or only a center point is provided
            // Model Space-模型模式
            if (acCurDb.TileMode == true)
            {
                vMin = acCurDb.Extmin;
                vMax = acCurDb.Extmax;
            }
            else
            {
                //Paper Space-布局模式
                if (nCurVport == 1)
                {
                    // Get the extents of Paper space 布局模式里大模式
                    vMin = acCurDb.Pextmin;
                    vMax = acCurDb.Pextmax;
                }
                else
                {
                    // Get the extents of Model space 布局模式里双击进入model的模式
                    vMin = acCurDb.Extmin;
                    vMax = acCurDb.Extmax;
                }
            }

            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //Viewport vw = commandHandler.GetOpenObject<Viewport>(db, ed.CurrentViewportObjectId);
                using (ViewTableRecord acView = acDoc.Editor.GetCurrentView())
                {
                    //【1】WCS转DCS matrix
                    Matrix3d matWCS2DCS;
                    matWCS2DCS = Matrix3d.PlaneToWorld(acView.ViewDirection);
                    matWCS2DCS = Matrix3d.Displacement(acView.Target - Point3d.Origin) * matWCS2DCS;
                    matWCS2DCS = Matrix3d.Rotation(-acView.ViewTwist, acView.ViewDirection, acView.Target) * matWCS2DCS;

                    Extents3d eExtents;
                    using (Line acLine = new Line(vMin, vMax))
                    {
                        eExtents = new Extents3d(acLine.Bounds.Value.MinPoint, acLine.Bounds.Value.MaxPoint);
                        //acDoc.Editor.WriteMessage("\neExtents："+ eExtents.ToString());
                    }

                    // Tranform the extents of the view
                    matWCS2DCS = matWCS2DCS.Inverse();
                    eExtents.TransformBy(matWCS2DCS);

                    //【2】确认缩放比例
                    double dWidth;
                    double dHeight;
                    Point2d pNewCentPt;

                    Point3d pCenter = new Point3d(0.5 * (pMin.X + pMax.X), 0.5 * (pMin.Y + pMax.Y), 0);
                    pCenter = pCenter.TransformBy(matWCS2DCS);

                    //if (pCenter.DistanceTo(Point3d.Origin) != 0)
                    //{
                    dWidth = Math.Abs(pMin.X - pMax.X);
                    dHeight = Math.Abs(pMin.Y - pMax.Y);
                    pNewCentPt = new Point2d(pCenter.X, pCenter.Y);
                    //}
                    //else // Working in Window, Extents and Limits mode
                    //{
                    //    dWidth = eExtents.MaxPoint.X - eExtents.MinPoint.X;
                    //    dHeight = eExtents.MaxPoint.Y - eExtents.MinPoint.Y;
                    //    pNewCentPt = new Point2d(((eExtents.MaxPoint.X + eExtents.MinPoint.X) * 0.5),((eExtents.MaxPoint.Y + eExtents.MinPoint.Y) * 0.5));
                    //}

                    // Check to see if the new width fits in current window
                    // Calculate the ratio between the width and height of the current view
                    // Resize and scale the view
                    double ratio = 1.1;
                    acView.Width = dWidth * ratio;
                    acView.Height = dHeight * ratio;
                    acView.CenterPoint = pNewCentPt;

                    acDoc.Editor.SetCurrentView(acView);
                }
                // Commit the changes
                acTrans.Commit();
            }
        }

        //CAD的MDI截图，不包含角标等。
        public static bool captureCurrentMDI(Document doc, string filename)
        {
            uint width = Convert.ToUInt32(doc.Window.DeviceIndependentSize.Width);
            uint height = Convert.ToUInt32(doc.Window.DeviceIndependentSize.Height);

            //Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Bitmap bmp = doc.CapturePreviewImage(width, height))
            {
                if (filename != null && filename != "")
                {
                    bmp.Save(filename, ImageFormat.Jpeg);
                }
                return true;
            }
        }
        #endregion


        //获取平均滩面
        public static List<Point2d> Get_SurfaceSectionPts(Database db, Editor ed, CivilDocument civDdoc,
                                              ObjectId oTargetSurface1Id, ObjectId oCurrentAlignmentId,
                                              double startStation, double endStation,
                                             double leftwarth, double rightwarth)
        {
            List<Point2d> averageSurfacePts = new List<Point2d>();

            Alignment oAlignment = commandHandler.GetWriteObject<Alignment>(db, oCurrentAlignmentId);
            TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(db, oTargetSurface1Id);

            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "平均滩面生成中...");

            for (double jOffset = leftwarth; jOffset < rightwarth; jOffset = jOffset + 1)
            {

                DialogWindowsManager.setWaitingAndProgressFormPercent((int)(Math.Abs(jOffset - leftwarth) * 100 / (rightwarth - leftwarth) / 1));

                List<double> averageZs = new List<double>();

                for (double iStation = startStation; iStation < endStation; iStation = iStation + 1)
                {
                    double ele = 0.0;
                    double x1 = 0.0;
                    double y1 = 0.0;
                    try
                    {
                        oAlignment.PointLocation(iStation, jOffset, ref x1, ref y1);
                        ele = oSurface.FindElevationAtXY(x1, y1);
                        averageZs.Add(ele);
                    }
                    catch (System.Exception ex)
                    {
                        ed.WriteMessage("\n" + ex.ToString() + " 桩号：" + iStation.ToString() + ",偏移：" + jOffset.ToString());
                        continue;
                    }
                }
                if (averageZs.Count > 0)
                    averageSurfacePts.Add(new Point2d(jOffset, averageZs.Average()));
            }

            DialogWindowsManager.CloseWaitingAndProgressForm();

            return averageSurfacePts;
        }//Get_SurfaceSectionPts


    }





}
