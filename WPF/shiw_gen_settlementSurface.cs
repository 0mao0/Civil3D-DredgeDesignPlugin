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

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_settlementSurface : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> surfaceIdsList = new List<ObjectId>();

        TinSurface oSurface;
        Alignment oAlignment;
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_settlementSurface()
        {
            InitializeComponent();
        }// shiw_settlement()

        public shiw_gen_settlementSurface(Database db, Document doc, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_settlement>", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
            m_db = db;
            m_doc = doc;
            m_civDoc = civDoc;
            m_ed = ed;

            cmbox_surface.Items.Clear();
            cmbox_alignment.Items.Clear();
            alignmentIdsList.Clear();
            surfaceIdsList.Clear();
            lbl_filesInfo.ResetText();

            oSurface = null;
            oAlignment = null;
        }//shiw_settlement(Database db, CivilDocument civDoc)

        private void shiw_settlement_Load(object sender, EventArgs e)
        {
            foreach (ObjectId oSurfaceId in m_civDoc.GetSurfaceIds())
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
            {
                cmbox_surface.SelectedIndex = 0;
            }
            foreach (ObjectId oAlignmentId in m_civDoc.GetAlignmentIds())
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignmentId);
                cmbox_alignment.Items.Add(oAlignment.Name);
                alignmentIdsList.Add(oAlignmentId);
                //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("道路数目" + oCorridorCollection.Count.ToString + " " + cmbox_surface.Items.Count.ToString + vbLf)
            }
            if (alignmentIdsList.Count > 0)
            {
                cmbox_alignment.SelectedIndex = 0;
            }
        }//shiw_settlement_Excel_Load

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {
        }//cmbox_surface_SelectedIndexChanged

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
        }//cmbox_baseline_SelectedIndexChanged

        private void csv_path_TextChanged(object sender, EventArgs e)
        {

        }//txt_CPlan_path_TextChanged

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
            dialog.Description = "请选择Qep-csv所在文件夹路径";
            dialog.SelectedPath = Path.GetDirectoryName(m_db.Filename);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                csv_path.Text = dialog.SelectedPath;
            }

            DirectoryInfo root = new DirectoryInfo(csv_path.Text);
            int nFiles = root.GetFiles("*.csv").Length;
            if (nFiles == 0)
            {
                lbl_filesInfo.Text = "无有效csv文件，请重选~";
            }
            else
            {
                lbl_filesInfo.Text = "共"+ nFiles.ToString() + "个csv文件";
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'沉降线曲面'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            List<ObjectId> textIds = new List<ObjectId>();
            if (cmbox_surface.Items.Count > 0 && cmbox_alignment.Items.Count > 0 &&  csv_path.Text != "")
            {
                oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);
                oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
                double interval = Convert.ToDouble(transition_len.Value);

                //1-读取Qep文件夹
                System.Data.DataSet xz_info = IOHandler.NPOI_Csv2DataTable_Qep(csv_path.Text);

                //2-对csv文件循环，读取桩号，根据间距生成新的测点
                
                if (xz_info == null  || xz_info.Tables.Count == 0)
                {
                    DialogResult result = MessageBox.Show("无Qep数据.\n请检查!", "Warning",
                                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                else
                {
                    cadHandler.create_new_layer(m_db, m_ed, "沉降线高程点", 3);//绿色

                    DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "生成沉降曲面中，请耐心等待...");
                    for (int i = 0; i < xz_info.Tables.Count; i++)
                    {
                        System.Data.DataTable dt = xz_info.Tables[i];
                        string[] range = dt.TableName.Split('-');
                        double startStation = double.Parse(range[0]);//起始桩号
                        double endStation = double.Parse(range[1]);//终止桩号

                        List<double> stationList = new List<double>();
                        stationList = getStationList(startStation, endStation, interval);
                        if (stationList == null) continue;

                        for (int j = 1; j < dt.Rows.Count; j++)
                        {
                            for (int k = 0; k < stationList.Count; k++)
                            {
                                ObjectId id = genTxtInside(dt, stationList[k], i, j);
                                if (id != null) textIds.Add(id);
                            }
                        }
                        DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / xz_info.Tables.Count));
                    }
                    
                    //3-生成曲面
                    //using (Transaction ts = m_db.TransactionManager.StartTransaction())
                    //{
                    //    string surfaceName = "ExampleTINSurface";
                    //    // Select a style to use 
                    //    ObjectId surfaceStyleId = doc.Styles.SurfaceStyles[3];

                    //    // Create the surface
                    //    ObjectId surfaceId = TinSurface.Create(surfaceName, surfaceStyleId);

                    //    TinSurface surface = surfaceId.GetObject(OpenMode.ForWrite) as TinSurface;

                    //    // Add some random points
                    //    Point3dCollection points = new Point3dCollection();
                    //    Random generator = new Random();
                    //    for (int i = 0; i < 10; i++)
                    //    {
                    //        double x = generator.NextDouble() * 250;
                    //        double y = generator.NextDouble() * 250;
                    //        double z = generator.NextDouble() * 100;
                    //        points.Add(new Point3d(x, y, z));
                    //    }

                    //    surface.AddVertices(points);

                    //    // commit the create action
                    //    ts.Commit();
                    //}
                    DialogWindowsManager.CloseWaitingAndProgressForm();
                }
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 曲面、路线或Qep结果文件夹\n请重新选择!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            Close();

            string info = "已完成'沉降线曲面'操作，共"+ textIds.Count.ToString()+ "个点。可在断面图中增加沉降线啦";

            m_ed.WriteMessage(info);
            MessageBox.Show(info, "Info",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }//btn_ok_Click

        private ObjectId genTxtInside(System.Data.DataTable dt, double station,int i, int j)
        {
            ObjectId id = ObjectId.Null;
            try
            {
                double x = 0, y = 0, z = 0, sufaceZ = 0;
                double offset = double.Parse(dt.Rows[j][0].ToString());
                double dz = double.Parse(dt.Rows[j][1].ToString());
                oAlignment.PointLocation(station, offset, ref x, ref y);
                sufaceZ = oSurface.FindElevationAtXY(x, y);
                z = sufaceZ - dz / 1000.0;
                Point3d gis = new Point3d(x, y, z);
                id = cadHandler.gen_TextZ(m_db, m_doc, gis, "沉降线高程点", 3);
            }
            catch
            {
                //point out of surface or alignment
            }

            return id;
        }

        private List<double> getStationList(double a, double b, double c)
        {
            List<double> stalist = new List<double>();
            double d = 0;

            if (a >= b) return null;

            a = a + 0.5 * c;
            d = a;
            while (d < (b - 0.5 * c))
            {
                d = d + c;
                stalist.Add(d);
            }
            stalist.Add(b - 0.5 * c);


            return stalist;
        }

    }//class
}//namespace
