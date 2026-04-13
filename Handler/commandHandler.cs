using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.DatabaseServices.Styles;
using Autodesk.Windows;
using Ionic.Zip;
using netDxf;
using Shiw.Widget.ProgressBar;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace shiw_C3D.Handler
{
    class commandHandler 
    {
        #region 【0】GetObject类
        //获取可写的Object，好像没啥意义，必须再放到using transaction里，奇怪
        public static T GetWriteObject<T>(Database db, ObjectId id) where T : class
        {
            T myObject = null;
            if (id.IsNull == true) return myObject;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                myObject = tr.GetObject(id, OpenMode.ForWrite) as T;
                tr.Commit();
            }
            return myObject;
        }

        //获取可读的Object
        public static T GetOpenObject<T>(Database db, ObjectId id) where T : class
        {
            T myObject = null;
            if (id.IsNull == true) return myObject;

            //Database db = HostApplicationServices.WorkingDatabase;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                myObject = tr.GetObject(id, OpenMode.ForRead) as T;
                tr.Commit();
            }
            return myObject;
        }
        #endregion


        #region 【1】排序算法
        //最小值的序号
        public static int IndexOfMin(IList<double> self)
        {
            if (self == null)
            {
                throw new ArgumentNullException("self");
            }

            if (self.Count == 0)
            {
                throw new ArgumentException("List is empty.", "self");
            }

            double min = self[0];
            int minIndex = 0;

            for (int i = 1; i < self.Count; ++i)
            {
                if (self[i] < min)
                {
                    min = self[i];
                    minIndex = i;
                }
            }

            return minIndex;
        }

        //最大值的序号
        public static int IndexOfMax(IList<double> self)
        {
            if (self == null)
            {
                throw new ArgumentNullException("self");
            }

            if (self.Count == 0)
            {
                throw new ArgumentException("List is empty.", "self");
            }

            double max = self[0];
            int maxIndex = 0;

            for (int i = 1; i < self.Count; ++i)
            {
                if (self[i] > max)
                {
                    max = self[i];
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        //路线的采样线编组排序
        public static List<Station> getSplSations(Database m_db, ObjectId Id_alig, 
                                                   double gap, bool hasKPts, 
                                                   double minSta, double maxSta)
        {
            List<Station> finnalStations = new List<Station>();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, Id_alig);
            if (oAlign == null) return finnalStations;
            double totalLength = oAlign.Length;

            //采样线编组
            int nLines0 = Convert.ToInt32(totalLength / gap) + 1; //采样线数
            #endregion

            #region 【2】考虑所有桩号，包含起点终点
            Point3dCollection KPts = new Point3dCollection();
            Station[] majStations = oAlign.GetStationSet(StationTypes.Major, gap);//分段点
            Station[] geoStations = oAlign.GetStationSet(StationTypes.GeometryPoint);//折点

            //先融合
            Station[] stations = majStations;
            if (hasKPts == true)
            {
                stations = majStations.Concat(geoStations).ToArray();
            }
            //再排序
            Station[] sortStations = stations.OrderBy(g => g.RawStation).ToArray();
            finnalStations = sortStations.ToList();
            #endregion

            #region 【3】复核确认：对于major要查出哪些是曲线点，对于合成数组则要删除非曲线点的点
            if (hasKPts == false)
            {
                //常规数组，没有选择折点
                foreach (Station majSta in sortStations)
                {
                    foreach (Station geoSta in geoStations)
                    {
                        if (Math.Abs(majSta.RawStation - geoSta.RawStation) < 1e-3)
                        {
                            //Tolerance.Global.EqualPoint
                            majSta.StationType = geoSta.StationType;
                            majSta.GeometryStationType = geoSta.GeometryStationType;
                        }
                    }
                }
            }
            else
            {
                //合成数组，选了折点
                List<int> removeList = new List<int>();
                for (int i = 0; i < sortStations.Length - 1; i = i + 1)
                {
                    Station a = sortStations[i];
                    Station b = sortStations[i + 1];
                    if (Math.Abs(a.RawStation - b.RawStation) < 1e-3)
                    {
                        if (a.StationType != StationTypes.GeometryPoint)
                        {
                            removeList.Add(i);
                        }
                        else
                        {
                            removeList.Add(i + 1);
                        }
                    }
                }

                //从major中删除折点
                for (int i = removeList.Count - 1; i >= 0; i = i - 1)
                {
                    finnalStations.RemoveAt(removeList.ElementAt(i));
                }
            }
            #endregion

            #region 【4】删除边界外的点
            List<int> removeList2 = new List<int>();
            for (int i = finnalStations.Count - 1; i >= 0; i = i - 1)
            {
                Station a = finnalStations[i];
                if (a.RawStation < minSta && Math.Abs(a.RawStation - minSta) > 1e-3)
                {
                    finnalStations.RemoveAt(i);
                }
                if (a.RawStation > maxSta && Math.Abs(a.RawStation - maxSta) > 1e-3)
                {
                    finnalStations.RemoveAt(i);
                }
            }
            #endregion

            #region【5】补充起终点
            //首先确认是否已经在大数组里了，不在（=0）才加进去，在就不要加了，避免重复
            if (finnalStations.Select(q => q.RawStation).Where(p => Math.Abs(p - minSta) < 1e-3).Count() == 0)
            {
                Station addSta = new Station();
                addSta.GeometryStationType = AlignmentGeometryPointStationType.BegOfAlign;
                addSta.RawStation = minSta;

                //其次确认是否为几何点
                if (geoStations.Select(q => q.RawStation).Where(p => Math.Abs(p - minSta) < 1e-3).Count() != 0)
                {
                    addSta.StationType = StationTypes.GeometryPoint;
                }
                else
                {
                    addSta.StationType = StationTypes.Major;
                }
                finnalStations.Insert(0, addSta);
            }

            if (finnalStations.Select(q => q.RawStation).Where(p => Math.Abs(p - maxSta) < 1e-3).Count() == 0)
            {
                Station addSta = new Station();
                addSta.GeometryStationType = AlignmentGeometryPointStationType.BegOfAlign;
                addSta.RawStation = maxSta;

                //其次确认是否为几何点
                if (geoStations.Select(q => q.RawStation).Where(p => Math.Abs(p - maxSta) < 1e-3).Count() != 0)
                {
                    addSta.StationType = StationTypes.GeometryPoint;
                }
                else
                {
                    addSta.StationType = StationTypes.Major;
                }
                finnalStations.Add(addSta);
            }

            #endregion


            return finnalStations;
        }

        #endregion


        #region 【2】文件类
        //创建种子文件.brf
        public static void createzip(string path, bool deleteExsited)
        {
            //List<string> files = new List<string>();
            //files.Add(".\\断面");
            //files.Add(".\\轴线.csv");
            //files.Add(".\\材质.csv");

            if (string.IsNullOrEmpty(path) == true)
                return;


            string zipfilename = path + ".brf";

            System.IO.FileInfo file = new System.IO.FileInfo(zipfilename);
            if (file.Exists == true && deleteExsited == true) file.Delete();

            ZipFile zip = new ZipFile(zipfilename, System.Text.Encoding.Default);
            zip.UpdateDirectory(path);
            //zip.UpdateFiles(files);
            zip.Save();

            deleteDir(path);
        }

        //清空指定的文件夹，但不删除文件夹
        public static void deleteDir(string path)
        {
            System.IO.DirectoryInfo directory = new System.IO.DirectoryInfo(path);
            foreach (System.IO.FileInfo file in directory.GetFiles()) file.Delete();
            foreach (System.IO.DirectoryInfo subDirectory in directory.GetDirectories()) subDirectory.Delete(true);
            directory.Delete();
        }

        //获取指定后缀的文档列表
        public static IEnumerable<string> GetFilesToProcess(string path, IEnumerable<string> extensions)
        {
            if (!Directory.Exists(path)) return new List<string>();

            return Directory.GetFiles(path, "*.*")
             .Where(f => extensions.Contains(Path.GetExtension(f).ToLower()));
        }

        #endregion



        #region【3】Reflection
        //面号
        public static int getFaceIndex(TinSurfaceTriangle tri)
        {
            PropertyInfo[] arrayPropertyInfo = tri.GetType().GetProperties(BindingFlags.NonPublic | BindingFlags.Instance);//
            int index = -1;
            foreach (PropertyInfo prop in arrayPropertyInfo)
            {
                if (prop.Name.Equals("Index"))
                    index = (int)prop.GetValue(tri);
                //return prop;
            }

            return index;
        }
        //线号
        public static int getEdgeIndex(TinSurfaceEdge edge)
        {
            PropertyInfo[] arrayPropertyInfo = edge.GetType().GetProperties(BindingFlags.NonPublic | BindingFlags.Instance);//
            int index = -1;
            foreach (PropertyInfo prop in arrayPropertyInfo)
            {
                if (prop.Name.Equals("Index"))
                {
                    index = (int)prop.GetValue(edge);
                }
                //return prop;
            }

            return index;
        }
        //点号
        public static int getVertexIndex(TinSurfaceVertex vertex)
        {
            PropertyInfo[] arrayPropertyInfo = vertex.GetType().GetProperties(BindingFlags.NonPublic | BindingFlags.Instance);//
            int index = -1;
            foreach (PropertyInfo prop in arrayPropertyInfo)
            {
                if (prop.Name.Equals("Index"))
                {
                    index = (int)prop.GetValue(vertex);
                }  
                //return prop;
            }

            return index;
        }
        #endregion

        #region 【4】高级算法
        //改进的并查集DIsjointDataSet https://blog.csdn.net/wind_cp/article/details/82943930
        //https://www.jianshu.com/p/fc17847b0a31
        public class DIsjointSet
        {
            public int[] father;//父节点
            public int[] rank;//秩
            public int[] exsit;//是否存在，0不存在，1存在
            public int Count;

            //初始化
            public DIsjointSet()
            {

            }

            //初始化
            public DIsjointSet(int num)
            {
                Count = num;
                this.father = new int[num];
                this.rank = new int[num];
                this.exsit = new int[num];

                for (int i = 0; i < num; i++)
                {
                    father[i] = i;//父节点
                    rank[i] = 0; //秩
                    exsit[i] = 0; //不存在
                }
            }//DIsjointSet

            //查找，路径优化
            public int find(int x)
            {
                return x == father[x] ? x : (father[x] = find(father[x]));//父节点为根节点
            }

            //合并，按rank优化
            public void union(int root1, int root2)
            {
                if (exsit[root1] == 0 || exsit[root2] == 0) return; //不存在，直接退出

                int f1 = find(root1);
                int f2 = find(root2);

                if (f1 == f2) return;
                if (rank[f1] > rank[f2])
                    father[f2] = f1;
                else
                {
                    father[f1] = f2;
                    if (rank[f1] == rank[f2])
                        rank[f2] += 1;//最重要的是修改祖先的rank，所以只需要修改祖先的rank，子孙的rank不用管
                }

                //exsit[root1] = exsit[root2] = 1;//都设置为存在
            }//union

            //求集合
            public List<List<int>> groups()
            {
                List<List<int>> blocks = new List<List<int>>();//结果
                List<int> heads = new List<int>();//根节点集合

                for (int i = 0; i < father.Count(); i = i + 1)
                {
                    if (exsit[i] == 0) continue;
                    int iGroup = find(i);

                    //加到iGroup为首的那一组
                    if (heads.Contains(iGroup))
                    {
                        foreach (List<int> tempBlock in blocks)
                        {
                            //以增加进来的block一定是有一个初始值的，所以block[0]没问题
                            if (tempBlock[0] == iGroup)
                            {
                                tempBlock.Add(i);
                            }
                        }
                    }
                    else
                    {
                        heads.Add(iGroup);
                        blocks.Add(new List<int> { iGroup, i });
                    }
                }

                //删除第一个序号，他是根节点
                foreach (List<int> tempBlock in blocks)
                {
                    //以增加进来的block一定是有一个初始值的，所以block[0]没问题
                    if (tempBlock.Count != 1)
                    {
                        tempBlock.RemoveAt(0);
                    }
                }

                return blocks;
            }//groups

        }

        //深度优先搜索

        #endregion

        #region 【5】颜色类

        //将ACI转化为RGB——Windows中的RGB
        public static System.Drawing.Color Aci2RGB_win(Color color)
        {
            byte aci = Convert.ToByte(color.ColorIndex);
            int aRGB = EntityColor.LookUpRgb(aci);
            byte[] ch = BitConverter.GetBytes(aRGB);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(ch);
            }

            int r = ch[2];
            int g = ch[1];
            int b = ch[0];

            return System.Drawing.Color.FromArgb(r, g, b);
        }

        //将ACI转化为RGB——CAD中的RGB
        public static Color Aci2RGB_CAD(Color color)
        {
            byte aci = Convert.ToByte(color.ColorIndex);
            int aRGB = EntityColor.LookUpRgb(aci);
            byte[] ch = BitConverter.GetBytes(aRGB);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(ch);
            }

            byte r = Convert.ToByte(ch[2]);
            byte g = Convert.ToByte(ch[1]);
            byte b = Convert.ToByte(ch[0]);

            return Color.FromRgb(r, g, b);
        }
        #endregion



        //清空Civil3D的临时文件，释放空间
        public static void deleteCivil3DtmpFile()
        {
            //"%TEMP%"文件夹
            string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            System.IO.DirectoryInfo directory = new System.IO.DirectoryInfo(path + "\\Temp");
            FileInfo[] files = directory.GetFiles("*.tmp");

            int i = 0;
            int j = 0;
            foreach (System.IO.FileInfo file in files)
            {
                try
                {
                    file.Delete();
                    i = i + 1;
                }
                catch
                {
                    j = j + 1;
                    continue;
                }
                finally
                {

                }
            }
            Console.WriteLine("\n清理临时文件夹文件：成功" + i.ToString() + "个；" + "失败" + j.ToString() + "个。");

        }


    }//commandHandlder
}//namespace

