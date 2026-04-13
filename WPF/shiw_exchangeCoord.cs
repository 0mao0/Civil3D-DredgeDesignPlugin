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
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using GeoAPI.CoordinateSystems.Transformations;
using GeoAPI.CoordinateSystems;
using ProjNet.Converters.WellKnownText;
using Newtonsoft.Json;

namespace shiw_C3D.WPF
{
    public partial class shiw_exchangeCoord : Form
    {
        List<string> oroginCoordsList = new List<string>();
        List<string> targetCoordsList = new List<string>();
        List<string> oroginProjectionList = new List<string>();
        List<string> targetProjectionList = new List<string>();
        List<string> sourceTypeList = new List<string>();

        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;
        DirectoryInfo root; //读取文件夹


        public shiw_exchangeCoord()
        {
            InitializeComponent();
        }// shiw_settlement()

        public shiw_exchangeCoord(Database db, Document doc, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();

            if (db == null || civDoc == null || ed == null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_exchangeCoord>", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_db = db;
            m_doc = doc;
            m_civDoc = civDoc;
            m_ed = ed;


            oroginCoordsList.Clear();
            targetCoordsList.Clear();
            oroginProjectionList.Clear();
            targetProjectionList.Clear();
            sourceTypeList.Clear();

            cbx_originCoords.Items.Clear();
            cbx_targetCoords.Items.Clear();
            cbx_originProjection.Items.Clear();
            cbx_targetProjection.Items.Clear();
            cbx_sourceType.Items.Clear();
        }//shiw_exchangeCoord(Database db, CivilDocument civDoc)

        private void shiw_exchangeCoord_Load(object sender, EventArgs e)
        {
            //【1】原始坐标系
            for (int i = 1; i < 61; i = i + 1)
            {
                string utm = "UTM-" + i + "N";
                oroginCoordsList.Add(utm);
                cbx_originCoords.Items.Add(utm);
            }
            for (int i = 1; i < 61; i = i + 1)
            {
                string utm = "UTM-" + i + "S";
                oroginCoordsList.Add(utm);
                cbx_originCoords.Items.Add(utm);
            }
            cbx_originCoords.Items.Add("北京1954");//iCount=120

            //【2】原始投影
            //Mercator
            //PseudoMercator
            //TransverseMercator
            //AlbersProjection
            //LambertConformalConic2SP
            //ObliqueStereographicProjection
            //KrovakProjection
            //PolyconicProjection
            //CassiniSoldnerProjection
            //HotineObliqueMercatorProjection
            //ObliqueMercatorProjection

            oroginProjectionList.Add("Mercator");
            oroginProjectionList.Add("WebMercator");
            oroginProjectionList.Add("Transverse_Mercator");
            oroginProjectionList.Add("Albers");
            oroginProjectionList.Add("Lambert_Conformal_Conic");

            for (int i = 0; i < oroginProjectionList.Count; i = i + 1)
            {
                cbx_originProjection.Items.Add(oroginProjectionList[i].ToString());
            }
            

            //【3】目标坐标系
            targetCoordsList.Add("WGS84");
            for (int i = 0; i < targetCoordsList.Count; i = i + 1)
            {
                cbx_targetCoords.Items.Add(targetCoordsList[i].ToString());
            }


            //【4】目标投影
            targetProjectionList.Add("WebMercator（ESPG:3857）");
            //targetProjectionList.Add("Transverse_Mercator");
            //targetProjectionList.Add("Albers");
            //targetProjectionList.Add("Lambert_Conformal_Conic");
            for (int i = 0; i < targetProjectionList.Count; i = i + 1)
            {
                cbx_targetProjection.Items.Add(targetProjectionList[i].ToString());
            }

            //【5】数据源类型
            sourceTypeList.Add("Lagrange-ByPts文件夹");
            //targetProjectionList.Add("欧拉场文件夹");
            //targetProjectionList.Add("txt文件夹");
            for (int i = 0; i < sourceTypeList.Count; i = i + 1)
            {
                cbx_sourceType.Items.Add(sourceTypeList[i].ToString());
            }


            //【6】初始值
            if (oroginCoordsList.Count > 0) cbx_originCoords.SelectedIndex = 0;
            if (oroginProjectionList.Count > 0) cbx_targetCoords.SelectedIndex = 0;
            if (oroginCoordsList.Count > 0) cbx_originProjection.SelectedIndex = 0;
            if (targetProjectionList.Count > 0) cbx_targetProjection.SelectedIndex = 0;
            if (sourceTypeList.Count > 0) cbx_sourceType.SelectedIndex = 0;
        }//shiw_exchangeCoord_Load

        private void btn_open_CPlan_Click(object sender, EventArgs e)
        {
            //var openFileDialog = new Microsoft.Win32.OpenFileDialog()
            //{
            //    Filter = "EXCEL文件|*.xls;*.xlsx"
            //};
            //var result = openFileDialog.ShowDialog();
            //if (result == true)
            //{
            //    csv_path.Text = openFileDialog.FileName;
            //}

            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "支持拉格朗日场Lagrange-byPts、欧拉场Euler、浓度场nongdu数据";
            dialog.SelectedPath = Path.GetDirectoryName(m_db.Filename);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                filepath.Text = dialog.SelectedPath;
                root = new DirectoryInfo(filepath.Text);
            }
            //int nFiles = root.GetFiles("*.txt").Length;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'坐标转换'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            #region 【1】用户输入数据读取

            #endregion

            #region 【2】生成坐标参数
            int iCodeNum = 33; //带号
            double dCenter_Meridian = 123; //中央经线
            string bj1954Lcc = string.Format("PROJCS[\"China_Transverse_Mercator\","
                + "GEOGCS[\"GCS_Beijing_1954\","
                + "DATUM[\"D_Beijing_1954\","
                + "SPHEROID[\"Krasovsky_1940\",6378245.0,298.3]],"
                + "PRIMEM[\"Greenwich\",0.0],UNIT[\"Degree\",0.0174532925199433]],"
                + "PROJECTION[\"Transverse_Mercator\"],"
                + "PARAMETER[\"False_Easting\",500000],"
                + "PARAMETER[\"False_Northing\",0.0],"
                + "PARAMETER[\"Central_Meridian\",{1}],"
                //+"PARAMETER[\"Standard_Parallel_1\",25.0],"
                //+"PARAMETER[\"Standard_Parallel_2\",47.0],"
                + "PARAMETER[\"Latitude_Of_Origin\",0.0],"
                + "UNIT[\"Meter\",1.0]]", iCodeNum, dCenter_Meridian);
            #endregion

            #region 【3】源文件夹数据
            FileInfo[] filelist = root.GetFiles("*.txt");
            int nFiles = filelist.Length;
            if (nFiles == 0)
            {
                DialogResult result = MessageBox.Show("所选文件夹内txt文件\n请重新选择!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            #endregion

            #region 【4】新建文件夹 "xxxx-UTM51N_wgs84Mercator"
            int fromSystem_selectedindex = cbx_originCoords.SelectedIndex;
            bool north = true;
            int zone = 51;
            if (fromSystem_selectedindex >= 0 && fromSystem_selectedindex <= 59)
            {
                north = true;
                zone = fromSystem_selectedindex + 1;
            }
            else if (fromSystem_selectedindex >= 60 && fromSystem_selectedindex <= 119)
            {
                north = false;
                zone = fromSystem_selectedindex + 1 - 60;
            }

            string newFileDir = root.FullName + "_" + cbx_originCoords.SelectedItem + "-" + "WGS84-WebMercator";
            System.IO.Directory.CreateDirectory(newFileDir);
            #endregion

            #region【5】设置转换参数
            IProjectedCoordinateSystem fromCS = ProjectedCoordinateSystem.WGS84_UTM(zone, north);
            IProjectedCoordinateSystem fromCS_BJ54 = CoordinateSystemWktReader.Parse(bj1954Lcc,System.Text.Encoding.ASCII) as IProjectedCoordinateSystem;
            IProjectedCoordinateSystem toCS_Meter = ProjectedCoordinateSystem.WebMercator;
            IGeographicCoordinateSystem toCS_angle = GeographicCoordinateSystem.WGS84;

            //ICoordinateSystem toCS_Meter = GeographicCoordinateSystem.WGS84;
            int SRID_fromCS = Convert.ToInt32(fromCS.AuthorityCode);    //WGS84 SRID
            int SRID_toCS = Convert.ToInt32(toCS_Meter.AuthorityCode); //Mercatore SRID
            CoordinateTransformationFactory ctfac = new CoordinateTransformationFactory();


            ICoordinateTransformation trans;
            ICoordinateTransformation trans2;

            if (fromSystem_selectedindex !=120)
            {
                trans = ctfac.CreateFromCoordinateSystems(fromCS, toCS_Meter);
                trans2 = ctfac.CreateFromCoordinateSystems(fromCS, toCS_angle);
            }
            else
            {
                trans = ctfac.CreateFromCoordinateSystems(fromCS_BJ54, toCS_Meter);
                trans2 = ctfac.CreateFromCoordinateSystems(fromCS_BJ54, toCS_angle);
            }
            #endregion

            #region【6】转换
            List<pointFeature> pt_features = new List<pointFeature>();
            foreach (FileInfo file in filelist)
            {
                int startTime = 1564184363;
                //[1]读取txt文件
                List<string[]> pts = IOHandler.read_ASCII22List(file.FullName, new char[1] { ' ' });

                //[2]新建文件
                FileStream fs = new FileStream(newFileDir + "\\" + file.Name, FileMode.Create, FileAccess.Write, FileShare.None);
                StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);

                //[3]转化为list<double>
                //List<pointInfo> ptis = new List<pointInfo>();
                List<List<double>> ptis = new List<List<double>>();
                List<double> ptUs = new List<double>();
                List<double> ptVs = new List<double>();
                foreach (string[] str in pts)
                {
                    IList<double[]> results = new List<double[]>();
                    double[] pt = new double[2];
                    pt[0] = Convert.ToDouble(str[0]);
                    pt[1] = Convert.ToDouble(str[1]);

                    double[] rst = trans.MathTransform.Transform(pt);
                    sw.WriteLine(rst[0] + " " + rst[1] + " " + str[2] + " " + str[3] + " " + str[4]);

                    double[] rst2 = trans2.MathTransform.Transform(pt);
                    //pointInfo pti = new pointInfo(rst2[0], rst2[1],0, startTime);
                    List<double> pti = new List<double>() { rst2[0], rst2[1], 0, startTime };
                    ptis.Add(pti);
                    ptUs.Add(Convert.ToDouble(str[2]));
                    ptVs.Add(Convert.ToDouble(str[3]));
                    startTime = startTime + 1;//时间间隔暂时设定为1秒
                }
                pointGeometry pt_geom = new pointGeometry(ptis);
                //pointProperties pt_prop = new pointProperties("id_Name",ptUs, ptVs);//包含了UV速率
                pointProperties pt_prop = new pointProperties("id_Name");//删除了UV速率
                pt_features.Add(new pointFeature(pt_prop, pt_geom));

                sw.Flush();
                sw.Close();
            }

            ParticleInfo ptinfos = new ParticleInfo();
            ptinfos.features = pt_features;
            ptinfos.type = "FeatureCollection";

            string json = JsonConvert.SerializeObject(ptinfos);
            FileStream fs2 = new FileStream(root.Parent.FullName + "\\" + root.Name + "_data.json", FileMode.Create, FileAccess.Write, FileShare.None);
            StreamWriter sw2 = new StreamWriter(fs2, System.Text.Encoding.Default);
            sw2.WriteLine(json);
            sw2.Flush();
            sw2.Close();
            #endregion

            //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "转换中...");
            //for (int i = 0; i < xz_info.Tables.Count; i++)
            //{
            //    exchangeCoords.LatLngUTMConverter.LatLng ll = excc.convertUtmToLatLng(0,0,51,"N");
            //    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / xz_info.Tables.Count));
            //}
            //DialogWindowsManager.CloseWaitingAndProgressForm();

            Close();
            string info = "已完成'坐标转换'操作！";
            m_ed.WriteMessage(info);
            MessageBox.Show(info, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }//btn_ok_Click

        //批量坐标转换
        private void geoPts_transfer(ICoordinateSystem fromCS, ICoordinateSystem toCS, List<double[]> pts, out IList<double[]> results)
        {
            CoordinateTransformationFactory ctfac = new CoordinateTransformationFactory();
            ICoordinateTransformation trans = ctfac.CreateFromCoordinateSystems(fromCS, toCS);
            results = trans.MathTransform.TransformList(pts);
            //results = trans.MathTransform.Transform(pts);
        }

    }//class


    public class ParticleInfo
    {
        public string type { set; get; }
        public List<pointFeature> features { set; get; }    //每个点的信息 
    }
    public struct pointFeature
    {
        public string type { set; get; }
        public pointProperties properties { set; get; }
        public pointGeometry geometry { set; get; }

        public pointFeature(pointProperties m_pointProperty, pointGeometry m_pointInfo)
        {
            this.type = "Feature"; //类型
            this.properties = m_pointProperty;//属性
            this.geometry = m_pointInfo; //点-时间 
        }
    }
    public struct pointProperties
    {
        public string vendor { set; get; }
        //public List<double> U { set; get; }
        //public List<double> V { set; get; }

        //public pointProperties(string m_id, List<double> u, List<double> v) 考虑清楚，是否要包含UV，似乎没有必要
        public pointProperties(string m_id)
        {
            this.vendor = m_id;
            //this.U = u;
            //this.V = v;
        }
    }
    public struct pointGeometry
    {
        public string type { set; get; }
        public List<List<double>> coordinates { set; get; }

        public pointGeometry(List<List<double>> rrr)
        {
            this.type = "LineString"; //类型
            this.coordinates = rrr; //点-时间 
        }
    }
    public struct pointInfo
    {
        public double X { set; get; }
        public double Y { set; get; }
        public double Z { set; get; }
        public int T { set; get; }

        public pointInfo(double x, double y, double z, int t)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
            this.T = t;
        }
    }

    //1.大地坐标转经纬度坐标：以WGS84为例：
    //XYZ转BLH:
    //ProjCoordinate projCoordinateXYZConvertBLH = new ProjCoordinate(X, Y, Z);
    //GeocentricConverter geocentricConverter = new GeocentricConverter(WGS84);
    //geocentricConverter.convertGeocentricToGeodetic(projCoordinateXYZConvertBLH);
    //        double b = projCoordinateXYZConvertBLH.x, l = projCoordinateXYZConvertBLH.y, h = projCoordinateXYZConvertBLH.z;
    ////将弧度转经纬度
    //System.out.println(Math.toDegrees(b), Math.toDegrees(l), h);

    //2.经纬度坐标转大地坐标：以WGS84为例：
    //BLH转XYZ：
    //ProjCoordinate projCoordinateBLHtoXYZ = new ProjCoordinate(b, l, h);
    //GeocentricConverter geocentricConverterBLHtoXYZ = new GeocentricConverter(WGS84);
    //geocentricConverterBLHtoXYZ.convertGeodeticToGeocentric(projCoordinateBLHtoXYZ);
    //        double x = projCoordinateXYZConvertBLH.x, y = projCoordinateXYZConvertBLH.y, z = projCoordinateXYZConvertBLH.z;
    //System.out.println(x, y, z)

    namespace exchangeCoords
    {
        //Port from javascript to c#
        //Javascript source: 
        //https://github.com/shahid28/utm-latlng/blob/master/UTMLatLng.js
        public class LatLngUTMConverter
        {
            public class LatLng
            {
                public double Lat { get; set; }
                public double Lng { get; set; }
            }

            public class UTMResult
            {
                public double Easting { get; set; }
                public double UTMEasting { get; set; }
                public double Northing { get; set; }
                public double UTMNorthing { get; set; }
                public int ZoneNumber { get; set; }
                public String ZoneLetter { get; set; }
                public String Zona
                {
                    get
                    {
                        return ZoneNumber + ZoneLetter;
                    }
                }

                public override string ToString()
                {
                    return "" + ZoneNumber + ZoneLetter + " " + Easting + "" + Northing;
                }
            }

            private double a;
            private double eccSquared;
            private bool status;
            private string datumName = "WGS 84";

            public LatLngUTMConverter(String datumNameIn)
            {
                if (!String.IsNullOrEmpty(datumNameIn))
                {
                    datumName = datumNameIn;
                }

                this.setEllipsoid(datumName);
            }

            private double toRadians(double grad)
            {
                return grad * Math.PI / 180;
            }

            private String getUtmLetterDesignator(double latitude)
            {
                if ((84 >= latitude) && (latitude >= 72))
                    return "X";
                else if ((72 > latitude) && (latitude >= 64))
                    return "W";
                else if ((64 > latitude) && (latitude >= 56))
                    return "V";
                else if ((56 > latitude) && (latitude >= 48))
                    return "U";
                else if ((48 > latitude) && (latitude >= 40))
                    return "T";
                else if ((40 > latitude) && (latitude >= 32))
                    return "S";
                else if ((32 > latitude) && (latitude >= 24))
                    return "R";
                else if ((24 > latitude) && (latitude >= 16))
                    return "Q";
                else if ((16 > latitude) && (latitude >= 8))
                    return "P";
                else if ((8 > latitude) && (latitude >= 0))
                    return "N";
                else if ((0 > latitude) && (latitude >= -8))
                    return "M";
                else if ((-8 > latitude) && (latitude >= -16))
                    return "L";
                else if ((-16 > latitude) && (latitude >= -24))
                    return "K";
                else if ((-24 > latitude) && (latitude >= -32))
                    return "J";
                else if ((-32 > latitude) && (latitude >= -40))
                    return "H";
                else if ((-40 > latitude) && (latitude >= -48))
                    return "G";
                else if ((-48 > latitude) && (latitude >= -56))
                    return "F";
                else if ((-56 > latitude) && (latitude >= -64))
                    return "E";
                else if ((-64 > latitude) && (latitude >= -72))
                    return "D";
                else if ((-72 > latitude) && (latitude >= -80))
                    return "C";
                else
                    return "Z";
            }

            //wgs84转换为UTM
            public UTMResult convertLatLngToUtm(double latitude, double longitude)
            {
                if (status)
                {
                    //throw new Exception("No ecclipsoid data associated with unknown datum: " + datumName);
                }

                int ZoneNumber;

                var LongTemp = longitude;
                var LatRad = toRadians(latitude);
                var LongRad = toRadians(LongTemp);

                if (LongTemp >= 8 && LongTemp <= 13 && latitude > 54.5 && latitude < 58)
                {
                    ZoneNumber = 32;
                }
                else if (latitude >= 56.0 && latitude < 64.0 && LongTemp >= 3.0 && LongTemp < 12.0)
                {
                    ZoneNumber = 32;
                }
                else
                {
                    ZoneNumber = (int)((LongTemp + 180) / 6) + 1;

                    if (latitude >= 72.0 && latitude < 84.0)
                    {
                        if (LongTemp >= 0.0 && LongTemp < 9.0)
                        {
                            ZoneNumber = 31;
                        }
                        else if (LongTemp >= 9.0 && LongTemp < 21.0)
                        {
                            ZoneNumber = 33;
                        }
                        else if (LongTemp >= 21.0 && LongTemp < 33.0)
                        {
                            ZoneNumber = 35;
                        }
                        else if (LongTemp >= 33.0 && LongTemp < 42.0)
                        {
                            ZoneNumber = 37;
                        }
                    }
                }

                var LongOrigin = (ZoneNumber - 1) * 6 - 180 + 3;  //+3 puts origin in middle of zone
                var LongOriginRad = toRadians(LongOrigin);

                var UTMZone = getUtmLetterDesignator(latitude);

                var eccPrimeSquared = (eccSquared) / (1 - eccSquared);

                var N = a / Math.Sqrt(1 - eccSquared * Math.Sin(LatRad) * Math.Sin(LatRad));
                var T = Math.Tan(LatRad) * Math.Tan(LatRad);
                var C = eccPrimeSquared * Math.Cos(LatRad) * Math.Cos(LatRad);
                var A = Math.Cos(LatRad) * (LongRad - LongOriginRad);

                var M = a * ((1 - eccSquared / 4 - 3 * eccSquared * eccSquared / 64 - 5 * eccSquared * eccSquared * eccSquared / 256) * LatRad
                        - (3 * eccSquared / 8 + 3 * eccSquared * eccSquared / 32 + 45 * eccSquared * eccSquared * eccSquared / 1024) * Math.Sin(2 * LatRad)
                        + (15 * eccSquared * eccSquared / 256 + 45 * eccSquared * eccSquared * eccSquared / 1024) * Math.Sin(4 * LatRad)
                        - (35 * eccSquared * eccSquared * eccSquared / 3072) * Math.Sin(6 * LatRad));

                var UTMEasting = 0.9996 * N * (A + (1 - T + C) * A * A * A / 6
                        + (5 - 18 * T + T * T + 72 * C - 58 * eccPrimeSquared) * A * A * A * A * A / 120)
                        + 500000.0;

                var UTMNorthing = 0.9996 * (M + N * Math.Tan(LatRad) * (A * A / 2 + (5 - T + 9 * C + 4 * C * C) * A * A * A * A / 24
                        + (61 - 58 * T + T * T + 600 * C - 330 * eccPrimeSquared) * A * A * A * A * A * A / 720));

                if (latitude < 0)
                    UTMNorthing += 10000000.0;

                return new UTMResult { Easting = UTMEasting, Northing = UTMNorthing, ZoneNumber = ZoneNumber, ZoneLetter = UTMZone };
            }

            private void setEllipsoid(String name)
            {
                switch (name)
                {
                    case "Airy":
                        a = 6377563;
                        eccSquared = 0.00667054;
                        break;
                    case "Australian National":
                        a = 6378160;
                        eccSquared = 0.006694542;
                        break;
                    case "Bessel 1841":
                        a = 6377397;
                        eccSquared = 0.006674372;
                        break;
                    case "Bessel 1841 Nambia":
                        a = 6377484;
                        eccSquared = 0.006674372;
                        break;
                    case "Clarke 1866":
                        a = 6378206;
                        eccSquared = 0.006768658;
                        break;
                    case "Clarke 1880":
                        a = 6378249;
                        eccSquared = 0.006803511;
                        break;
                    case "Everest":
                        a = 6377276;
                        eccSquared = 0.006637847;
                        break;
                    case "Fischer 1960 Mercury":
                        a = 6378166;
                        eccSquared = 0.006693422;
                        break;
                    case "Fischer 1968":
                        a = 6378150;
                        eccSquared = 0.006693422;
                        break;
                    case "GRS 1967":
                        a = 6378160;
                        eccSquared = 0.006694605;
                        break;
                    case "GRS 1980":
                        a = 6378137;
                        eccSquared = 0.00669438;
                        break;
                    case "Helmert 1906":
                        a = 6378200;
                        eccSquared = 0.006693422;
                        break;
                    case "Hough":
                        a = 6378270;
                        eccSquared = 0.00672267;
                        break;
                    case "International":
                        a = 6378388;
                        eccSquared = 0.00672267;
                        break;
                    case "Krassovsky":
                        a = 6378245;
                        eccSquared = 0.006693422;
                        break;
                    case "Modified Airy":
                        a = 6377340;
                        eccSquared = 0.00667054;
                        break;
                    case "Modified Everest":
                        a = 6377304;
                        eccSquared = 0.006637847;
                        break;
                    case "Modified Fischer 1960":
                        a = 6378155;
                        eccSquared = 0.006693422;
                        break;
                    case "South American 1969":
                        a = 6378160;
                        eccSquared = 0.006694542;
                        break;
                    case "WGS 60":
                        a = 6378165;
                        eccSquared = 0.006693422;
                        break;
                    case "WGS 66":
                        a = 6378145;
                        eccSquared = 0.006694542;
                        break;
                    case "WGS 72":
                        a = 6378135;
                        eccSquared = 0.006694318;
                        break;
                    case "ED50":
                        a = 6378388;
                        eccSquared = 0.00672267;
                        break; // International Ellipsoid
                    case "WGS 84":
                    case "EUREF89": // Max deviation from WGS 84 is 40 cm/km see http://ocq.dk/euref89 (in danish)
                    case "ETRS89": // Same as EUREF89 
                        a = 6378137;
                        eccSquared = 0.00669438;
                        break;
                    default:
                        status = true;
                        break;
                }
            }

            //UTM转换为wgs84
            public LatLng convertUtmToLatLng(double UTMEasting, double UTMNorthing, int UTMZoneNumber, String UTMZoneLetter)
            {
                var e1 = (1 - Math.Sqrt(1 - this.eccSquared)) / (1 + Math.Sqrt(1 - this.eccSquared));
                var x = UTMEasting - 500000.0; //remove 500,000 meter offset for longitude
                var y = UTMNorthing;
                var ZoneNumber = UTMZoneNumber;
                var ZoneLetter = UTMZoneLetter;
                int NorthernHemisphere;  //默认北半球

                if ("N" == ZoneLetter)
                {
                    NorthernHemisphere = 1;
                }
                else
                {
                    NorthernHemisphere = 0;
                    y -= 10000000.0;
                }

                var LongOrigin = (ZoneNumber - 1) * 6 - 180 + 3;

                var eccPrimeSquared = (this.eccSquared) / (1 - this.eccSquared);

                double M = y / 0.9996;
                var mu = M / (this.a * (1 - this.eccSquared / 4 - 3 * this.eccSquared * this.eccSquared / 64 - 5 * this.eccSquared * this.eccSquared * this.eccSquared / 256));

                var phi1Rad = mu + (3 * e1 / 2 - 27 * e1 * e1 * e1 / 32) * Math.Sin(2 * mu)
                        + (21 * e1 * e1 / 16 - 55 * e1 * e1 * e1 * e1 / 32) * Math.Sin(4 * mu)
                        + (151 * e1 * e1 * e1 / 96) * Math.Sin(6 * mu);
                var phi1 = this.toDegrees(phi1Rad);

                var N1 = this.a / Math.Sqrt(1 - this.eccSquared * Math.Sin(phi1Rad) * Math.Sin(phi1Rad));
                var T1 = Math.Tan(phi1Rad) * Math.Tan(phi1Rad);
                var C1 = eccPrimeSquared * Math.Cos(phi1Rad) * Math.Cos(phi1Rad);
                var R1 = this.a * (1 - this.eccSquared) / Math.Pow(1 - this.eccSquared * Math.Sin(phi1Rad) * Math.Sin(phi1Rad), 1.5);
                var D = x / (N1 * 0.9996);

                var Lat = phi1Rad - (N1 * Math.Tan(phi1Rad) / R1) * (D * D / 2 - (5 + 3 * T1 + 10 * C1 - 4 * C1 * C1 - 9 * eccPrimeSquared) * D * D * D * D / 24
                        + (61 + 90 * T1 + 298 * C1 + 45 * T1 * T1 - 252 * eccPrimeSquared - 3 * C1 * C1) * D * D * D * D * D * D / 720);
                Lat = this.toDegrees(Lat);

                var Long = (D - (1 + 2 * T1 + C1) * D * D * D / 6 + (5 - 2 * C1 + 28 * T1 - 3 * C1 * C1 + 8 * eccPrimeSquared + 24 * T1 * T1)
                        * D * D * D * D * D / 120) / Math.Cos(phi1Rad);
                Long = LongOrigin + this.toDegrees(Long);
                return new LatLng { Lat = Lat, Lng = Long };
            }

            private double toDegrees(double rad)
            {
                return rad / Math.PI * 180;
            }
        }
    }
}
