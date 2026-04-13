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
using System.Reflection;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_TIN_Info : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_TIN_Info()
        {
            InitializeComponent();
        }// shiw_exportAverageSurface()

        public shiw_export_TIN_Info(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_exportAverageSurface>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();
        }//shiw_exportAverageSurface(db,dic,ed)

        private void shiw_exportTINsuface_Load(object sender, EventArgs e)
        {
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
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
                cmbox_surface.SelectedIndex = 0;

        }//shiw_exportAlignment_Load

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'导出曲面三角网信息'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            //偏移量
            string dxy = moveIncrements.Text;
            string[] dxylist = dxy.Split(',');

            double dx = 0.0;
            double dy = 0.0;
            if (dxylist.Length > 1)
            {
                dx = Convert.ToDouble(dxylist[0]);
                dy = Convert.ToDouble(dxylist[1]);
            }
            else
            {
                DialogResult result = MessageBox.Show("整体偏移量格式有误\n请重新填写!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //放大系数
            double z = Convert.ToDouble(z_amplify.Value);

            //输出
            string filePath = Path.GetDirectoryName(m_db.Filename);
            if ( cmbox_surface.Items.Count > 0)
            {
                try
                {
                    TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);

                    string filepath = Path.GetDirectoryName(m_db.Filename);
                    string dwgName = Path.GetFileNameWithoutExtension(m_db.Filename);
                    string fileName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_三角网点"+"-偏移量(" + dx.ToString() + "," + dy.ToString()+ "," + z.ToString()+ ").csv"; ;
                    string dxfName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_CAD2010" + "-偏移量(" + dx.ToString() + "," + dy.ToString() + "," + z.ToString() + ").dxf";
                    StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写

                    TinSurfaceVertexCollection pSet = oSurface.Vertices;
                    TinSurfaceTriangleCollection tSet = oSurface.Triangles;
                    DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010

                    foreach (TinSurfaceVertex p in pSet)
                    {
                        sw.Write( (p.Location.X-dx).ToString() + "," + (p.Location.Y-dy).ToString() + "," + (z*p.Location.Z).ToString() );
                        dxf.AddEntity(new netDxf.Entities.Text(p.Location.Z.ToString(), 
                                                                new Vector3((p.Location.X - dx), (p.Location.Y - dy), (z * p.Location.Z)), 5));
                        sw.Write(System.Environment.NewLine);
                    }
                    sw.Close();

                    dxf.Save(dxfName);
                    m_ed.WriteMessage("\ncsv导出成功，位于源dwg同文件夹中，文件名：" + fileName);
                    m_ed.WriteMessage("\ndxf导出成功，位于源dwg同文件夹中，文件名：" + dxfName);
                    Process.Start(Path.GetDirectoryName(fileName));
                }
                catch
                {
                    m_ed.WriteMessage("\n导出失败");
                    return;
                }                
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 曲面\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            Close();
            m_ed.WriteMessage("已完成");

        }//btn_ok_Click

        private void btn_ok2_Click_1(object sender, EventArgs e)
        {
            //偏移量
            string dxy = moveIncrements.Text;
            string[] dxylist = dxy.Split(',');

            double dx = 0.0;
            double dy = 0.0;
            if (dxylist.Length > 1)
            {
                dx = Convert.ToDouble(dxylist[0]);
                dy = Convert.ToDouble(dxylist[1]);
            }
            else
            {
                DialogResult result = MessageBox.Show("整体偏移量格式有误\n请重新填写!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //放大系数
            double z = Convert.ToDouble(z_amplify.Value);

            //输出
            string filePath = Path.GetDirectoryName(m_db.Filename);
            if (cmbox_surface.Items.Count > 0)
            {
                try
                {
                    TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);

                    string filepath = Path.GetDirectoryName(m_db.Filename);
                    string dwgName = Path.GetFileNameWithoutExtension(m_db.Filename);
                    string fileName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_三角网点与连线" + "-偏移量(" + dx.ToString() + "," + dy.ToString() + "," + z.ToString() + ").csv"; ;
                    string dxfName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_CAD2010" + "-偏移量(" + dx.ToString() + "," + dy.ToString() + "," + z.ToString() + ").dxf";
                    string trianglesfileName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_三角网" + "-偏移量(" + dx.ToString() + "," + dy.ToString() + "," + z.ToString() + ").csv"; ;
                    StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写

                    TinSurfaceVertexCollection pSet = oSurface.Vertices;
                    TinSurfaceTriangleCollection tSet = oSurface.Triangles;
                    DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010

                    foreach (TinSurfaceVertex p in pSet)
                    {
                        sw.Write(p.GetHashCode().ToString() + "," +
                                     (p.Location.X - dx).ToString() + "," + (p.Location.Y - dy).ToString() + "," + (z * p.Location.Z).ToString() + "," +
                                     p.Vertices.Count.ToString());
                        dxf.AddEntity(new netDxf.Entities.Text(p.Location.Z.ToString(),
                                                                new Vector3((p.Location.X - dx), (p.Location.Y - dy), (z * p.Location.Z)), 5));
                        foreach (TinSurfaceVertex pp in p.Vertices)
                        {
                            sw.Write("," + pp.GetHashCode().ToString());
                        }
                        sw.Write(System.Environment.NewLine);
                    }
                    sw.Close();


                    StreamWriter sw2 = new StreamWriter(trianglesfileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写
                    foreach (TinSurfaceTriangle t in tSet)
                    {
                        sw2.Write((t.Vertex1.Location.X - dx).ToString() + "," + (t.Vertex1.Location.Y - dy).ToString() + "," + (t.Vertex1.Location.Z).ToString() + "," +
                                  (t.Vertex2.Location.X - dx).ToString() + "," + (t.Vertex2.Location.Y - dy).ToString() + "," + (t.Vertex2.Location.Z).ToString() + "," +
                                  (t.Vertex3.Location.X - dx).ToString() + "," + (t.Vertex3.Location.Y - dy).ToString() + "," + (t.Vertex3.Location.Z).ToString() );
                        sw2.Write(System.Environment.NewLine);
                    }

                    dxf.Save(dxfName);
                    m_ed.WriteMessage("\ncsv导出成功，位于源dwg同文件夹中，文件名：" + fileName);
                    m_ed.WriteMessage("\ndxf导出成功，位于源dwg同文件夹中，文件名：" + dxfName);
                    Process.Start(Path.GetDirectoryName(fileName));
                }
                catch
                {
                    m_ed.WriteMessage("\n导出失败");
                    return;
                }
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 曲面\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            Close();
            m_ed.WriteMessage("已完成");
        }

        //生成三角网
        private void btn_ok3_Click(object sender, EventArgs e)
        {
            //偏移量
            string dxy = moveIncrements.Text;
            string[] dxylist = dxy.Split(',');

            double dx = 0.0;
            double dy = 0.0;
            if (dxylist.Length > 1)
            {
                dx = Convert.ToDouble(dxylist[0]);
                dy = Convert.ToDouble(dxylist[1]);
            }
            else
            {
                DialogResult result = MessageBox.Show("整体偏移量格式有误\n请重新填写!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //放大系数
            double z = Convert.ToDouble(z_amplify.Value);

            //输出
            string filePath = Path.GetDirectoryName(m_db.Filename);
            if (cmbox_surface.Items.Count > 0)
            {
                try
                {
                    TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, surfaceIdsList[cmbox_surface.SelectedIndex]);

                    string filepath = Path.GetDirectoryName(m_db.Filename);
                    string dwgName = Path.GetFileNameWithoutExtension(m_db.Filename);
                    string fileName = filepath + "\\" + dwgName + "_" + oSurface.Name + "_三角网点" + "-偏移量(" + dx.ToString() + "," + dy.ToString() + "," + z.ToString() + ").csv"; ;
                    StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写

                    TinSurfaceVertexCollection pSet = oSurface.Vertices;
                    TinSurfaceTriangleCollection tSet = oSurface.Triangles;
                    DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010

                    sw.WriteLine("Triangle No." + "," + "Vertex1" + "," + "Vertex2" + "," + "Vertex3");
                    foreach (TinSurfaceTriangle t in tSet)
                    {
                        int itri = commandHandler.getFaceIndex(t);
                        int iv1 = commandHandler.getVertexIndex(t.Vertex1);
                        int iv2 = commandHandler.getVertexIndex(t.Vertex2);
                        int iv3 = commandHandler.getVertexIndex(t.Vertex3);

                        sw.WriteLine(itri + "," + iv1 + "," + iv2 + "," + iv3);

                        //dxf.AddEntity(new netDxf.Entities.Text(p.Location.Z.ToString(),
                        //                                        new Vector3((p.Location.X - dx), (p.Location.Y - dy), (z * p.Location.Z)), 5));
                        //sw.Write(System.Environment.NewLine);
                    }
                    sw.WriteLine("Vertex No." + "," + "X" + "," + "Y" + "," + "Z");
                    foreach (TinSurfaceVertex pt in pSet)
                    {
                        int iv1 = commandHandler.getVertexIndex(pt);

                        sw.WriteLine(iv1 + "," +
                            (pt.Location.X - dx).ToString() + "," +
                            (pt.Location.Y - dy).ToString() + "," +
                            (z * pt.Location.Z).ToString());
                    }
                    sw.Close();

                    m_ed.WriteMessage("\ncsv导出成功，位于源dwg同文件夹中，文件名：" + fileName);
                    Process.Start(Path.GetDirectoryName(fileName));
                }
                catch
                {
                    m_ed.WriteMessage("\n导出失败");
                    return;
                }
            }
            else
            {
                DialogResult result = MessageBox.Show("缺少必要的 曲面\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            Close();
            m_ed.WriteMessage("已完成");
        }




    }
}
