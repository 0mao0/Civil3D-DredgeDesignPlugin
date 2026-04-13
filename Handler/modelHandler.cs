using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil;
using Autodesk.Civil.DatabaseServices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shiw_C3D.Handler
{
    class modelHandler
    {

    }

    //港航所的欧拉场单个质点的格式
    public class shiwCFDPt
    {
        public shiwCFDPt(double x, double y, double u, double v, int i, int j)
        {
            X = x;
            Y = y;
            U = u;
            V = v;
            I = i;
            J = j;
        }

        public int I { set; get; }
        public int J { set; get; }
        public double X { set; get; }
        public double Y { set; get; }
        public double U { set; get; }
        public double V { set; get; }
    }



    //Civil3D中的Sectionview的联合属性：上下左右中长宽
    public class shiwSect
    {
        public shiwSect(SectionView sct)
        {
            xL = sct.Bounds.Value.MaxPoint.X;
            xR = sct.Bounds.Value.MinPoint.X;
            yU = sct.Bounds.Value.MaxPoint.Y;
            yB = sct.Bounds.Value.MinPoint.Y;
            xM = 0.5 * (xL + xR);
            yM = 0.5 * (yU + yB);
            width = xL - xR;
            height = yU - yB;
            id = sct.ObjectId;
            view = sct;
        }

        public double xL { set; get; }
        public double xR { set; get; }
        public double yU { set; get; }
        public double yB { set; get; }
        public double xM { set; get; }
        public double yM { set; get; }
        public double width { set; get; }
        public double height { set; get; }
        public double station { set; get; }
        public ObjectId id { get; }
        public SectionView view { get; }
    }


    //三角网
    public class shiwTriangle
    {
        public shiwTriangle(TinSurfaceTriangle tri)
        {
            No = commandHandler.getFaceIndex(tri);
            //il1 = commandHandler.getEdgeIndex(tri.Edge1);
            //il2 = commandHandler.getEdgeIndex(tri.Edge2);
            //il3 = commandHandler.getEdgeIndex(tri.Edge3);

            ip1 = commandHandler.getVertexIndex(tri.Vertex1);
            ip2 = commandHandler.getVertexIndex(tri.Vertex2);
            ip3 = commandHandler.getVertexIndex(tri.Vertex3);

            isExsited = false;
        }

        public shiwTriangle(int a,int b,int c)
        {
            ip1 = a;
            ip2 = b;
            ip3 = c;

            No = 0;
            isExsited = false;
        }
        
        //三角形的C3D内部序号，注意，每次都会变
        public int No { set; get; }
        
        //面积
        public double area { set; get; }

        //三根线的序号
        public int il1 { set; get; }
        public int il2 { set; get; }
        public int il3 { set; get; }
        
        //三个点的序号
        public int ip1 { set; get; }
        public int ip2 { set; get; }
        public int ip3 { set; get; }

        //附近的三角形序号
        public List<int> nebTris = new List<int>();

        //是否存在
        public bool isExsited { set; get; }

    }

    public class shiwPoint
    {
        public shiwPoint(TinSurfaceVertex vertex)
        {
            No = commandHandler.getVertexIndex(vertex);
            Location = vertex.Location;

            visited = false; //默认都没有访问过，下次可访问
            isMultiBounded = false;
            //X = Location.X;
            //Y = Location.Y;
            //Z = Location.Z;
        }
        public shiwPoint(int no, Point3d pt)
        {
            No = no;
            Location = pt;

            visited = false; //默认都没有访问过，下次可访问
            isMultiBounded = false;
            //X = pt.X;
            //Y = pt.Y;
            //Z = pt.Z;
        }

        //点的C3D内部序号，注意，每次都会变
        public int No { set; get; }
        //点
        public Point3d Location { set; get; }
        //XYZ
        //public double X { set; get; }
        //public double Y { set; get; }
        //public double Z { set; get; }
        //点数
        public int numOfPts { set; get; }
        public List<int> neighbourPts = new List<int>();
        //边数
        public int numOfEdges { set; get; }
        public  List<int> neighbourEdges = new List<int>();
        //面数
        public int numOfFaces { set; get; }
        public List<int> neighbourFaces = new List<int>();
        //是否被使用
        public bool visited { set; get; }
        //是否为多源点（即多边界共用点）
        public bool isMultiBounded { set; get; }
    }

    public class shiwEdge
    {
        public shiwEdge(int a, int startP, int endP)
        {
            No = a;
            ipa = startP;
            ipb = endP;

            isExisted = false; //是否存在
            isVisited = false; //默认访问过
            isBoundary = false;//是否为边界
        }


        //点的C3D内部序号，注意，每次都会变
        public int No { set; get; }
        //点号
        public int ipa { set; get; }
        public int ipb { set; get; }

        //面号
        public int ita { set; get; }
        public int itb { set; get; }
        
        //邻面
        public List<int> Triangles = new List<int>();
        //是否被使用
        public bool isVisited { set; get; }
        //是否被使用
        public bool isExisted { set; get; }
        //是否为边界
        public bool isBoundary { set; get; }
    }

    public class shiwBoundary
    {
        public shiwBoundary(List<int> ipts, shiwPoint[] allPts)
        {
            //点号集赋值
            numbers = ipts;
            
            //坐标值
            foreach (int ip in ipts)
            {
                shiwPoint eachPt = allPts[ip];
                pt3ds.Add(eachPt.Location);
                pt2ds.Add(new Point2d(eachPt.Location.X, eachPt.Location.Y));
            }

            //极值计算
            calMaxMin();

            Type = SurfaceBoundaryType.Hide;//hide,默认隐藏
        }

        public shiwBoundary(Point3dCollection allPts, SurfaceBoundaryType type)
        {
            //坐标值
            foreach (Point3d ip in allPts)
            {
                pt3ds.Add(ip);
                pt2ds.Add(new Point2d(ip.X, ip.Y));
            }

            //极值计算
            calMaxMin();

            Type = type; // SurfaceBoundaryType.Hide
        }

        //点的C3D内部序号，注意，每次都会变
        public SurfaceBoundaryType Type  { set; get; } //Show = 1,Hide = 2,Outer = 4,DataClip = 8

        //极值
        public double xMax;
        public double xMin;
        public double yMax;
        public double yMin;

        public void calMaxMin()
        {
            List<double> xList = new List<double>();
            List<double> yList = new List<double>();

            foreach (Point2d pt in pt2ds)
            {
                xList.Add(pt.X);
                yList.Add(pt.Y);
            }

            xMax = xList.Max();
            xMin = xList.Min();
            yMax = yList.Max();
            yMin = yList.Min();

            Area = Math.Abs(geomHandler.Calculate_SignedPolygonArea(pt3ds));
            return;
        }

        //xyz点集
        public Point3dCollection pt3ds = new Point3dCollection();
        public Point2dCollection pt2ds = new Point2dCollection();

        public double Area;//面积

        //点号集合
        public List<int> numbers = new List<int>();
        
        //是否被使用
        public bool visited { set; get; }
    }

}
