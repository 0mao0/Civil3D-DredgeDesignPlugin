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
using System.Drawing.Imaging;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_SectionView_JPG : Form
    {
        //List<ObjectId> alignmentIdsList = new List<ObjectId>();
        //List<ObjectId> sapGroupIdsList = new List<ObjectId>();
        //List<QTOMaterialList> QTOmatsList = new List<QTOMaterialList>();
        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_export_SectionView_JPG()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_export_SectionView_JPG(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_BIMsection>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed; 
            //cmbox_alignment.Items.Clear();
            //cmbox_saplineGroup.Items.Clear();
            //cmbox_matLists.Items.Clear();
            //alignmentIdsList.Clear();
            //sapGroupIdsList.Clear();
            //QTOmatsList.Clear();
        }//shiw_add_matList(Database db, CivilDocument civDoc)

        private void shiw_export_SectionView_JPG_Load(object sender, EventArgs e)
        {
            //ObjectIdCollection oAlignemetIds = m_civDoc.GetAlignmentIds();

            //foreach (ObjectId oAlignemetId in oAlignemetIds)
            //{
            //    Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignemetId);
            //    cmbox_alignment.Items.Add(oAlignment.Name);
            //    alignmentIdsList.Add(oAlignemetId);
            //}
            //if (oAlignemetIds.Count > 0)
            //    cmbox_alignment.SelectedIndex = 0;

        }//shiw_read_cPlan_Excel_Load

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbox_saplineGroup.Items.Clear();
            //cmbox_matLists.Items.Clear();
            //sapGroupIdsList.Clear();
            //QTOmatsList.Clear();

            //Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);

            //foreach (ObjectId oSapLineGroupId in oAlignment.GetSampleLineGroupIds())
            //{
            //    SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, oSapLineGroupId);
            //    cmbox_saplineGroup.Items.Add(oSapLineGroup.Name);
            //    sapGroupIdsList.Add(oSapLineGroupId);
            //}
            //if (sapGroupIdsList.Count > 0)
            //    cmbox_saplineGroup.SelectedIndex = 0;
        }

        private void cmbox_saplineGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbox_matLists.Items.Clear();
            //QTOmatsList.Clear();

            //SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, sapGroupIdsList[cmbox_saplineGroup.SelectedIndex]);
            //foreach (QTOMaterialList oMatlist in oSapLineGroup.MaterialLists)
            //{
            //    cmbox_matLists.Items.Add(oMatlist.Name);
            //    QTOmatsList.Add(oMatlist);
            //}
            //if (cmbox_matLists.Items.Count > 0)
            //    cmbox_matLists.SelectedIndex = 0;
        }


        private void listView_saplineGroups_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'批量导出断面图片'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            //https://through-the-interface.typepad.com/through_the_interface/2009/09/taking-screenshots-of-autocads-main-and-drawing-windows-using-net.html
            //https://through-the-interface.typepad.com/through_the_interface/2009/09/taking-a-screenshot-of-a-user-selected-portion-of-a-drawing-using-net.html
            //https://through-the-interface.typepad.com/through_the_interface/2016/02/capturing-an-image-of-the-current-autocad-document-using-net.html

            // 确认输出名称
            string sectionJPGPath = Path.GetDirectoryName(m_db.Filename) + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) + "-断面图片";
            System.IO.Directory.CreateDirectory(sectionJPGPath);

            var pofo = new PromptSaveFileOptions("\nSelect image location");

            pofo.Filter =
              "Bitmap (*.bmp)|*.bmp|GIF (*.gif)|*.gif|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|TIFF (*.tif)|*.tif";
            // Set the default save location to be that of the current drawing
            string fn = m_db.Filename;

            if (fn.Contains("."))
            {
                int extIdx = fn.LastIndexOf(".");
                if (fn.Substring(extIdx + 1) != "dwt" && fn.Contains("\\"))
                {
                    pofo.InitialDirectory = Path.GetDirectoryName(m_db.Filename);
                }
            }

            var pfnr = m_ed.GetFileNameForSave(pofo);
            if (pfnr.Status != PromptStatus.OK)
                return;
            string outFile = pfnr.StringResult;

            // Get the size of the document and capture the preview at that size
            var size = m_doc.Window.DeviceIndependentSize;
            using (var bmp = m_doc.CapturePreviewImage(Convert.ToUInt32(size.Width), Convert.ToUInt32(size.Height)))
            {
                // Save the file with the format derived from the filename
                bmp.Save(outFile, GetFormat(outFile));
            }

            //if (cmbox_alignment.Items.Count > 0 && cmbox_saplineGroup.Items.Count > 0 && cmbox_matLists.Items.Count > 0)
            //{
            //    //Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
            //    //SampleLineGroup oSapLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(m_db, sapGroupIdsList[cmbox_saplineGroup.SelectedIndex]);
            //    //QTOMaterialList oMatlist = QTOmatsList[cmbox_matLists.SelectedIndex];

            //    string BIMSectionPath = Path.GetDirectoryName(m_db.Filename) + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) + "-BIM_C3D数据";
            //    System.IO.Directory.CreateDirectory(BIMSectionPath);

            //    //double startStation;
            //    //double endStation;

            //    //if (rdo_section.Checked == true)
            //    //{
            //    //    //断面文件
            //    //    commandHandler.extract_QTO_mats(m_db, m_ed, oSapLineGroup, oAlignment, oMatlist, BIMSectionPath);
            //    //    //材质文件
            //    //    excelHandler.export_Materials_CSV(BIMSectionPath, oMatlist);
            //    //    //轴线文件
            //    //    string fileName = BIMSectionPath+"\\" + "轴线.csv";
            //    //    commandHandler.get_sapGroup_Min_Max(m_db, oSapLineGroup, out startStation, out endStation);
            //    //    excelHandler.export_AlignmentInfo_Type_CSV(oAlignment, oAlignment.StartingStation, oAlignment.EndingStation, fileName);
            //    //    ebimHandler.createzip(BIMSectionPath,false);
            //    //}
            //    //else
            //    //{
            //    //    commandHandler.extract_QTOItems_mats(m_db, m_ed, oSapLineGroup, oAlignment,oMatlist, BIMSectionPath);
            //    //}

            //    //Process.Start(Path.GetDirectoryName(m_db.Filename));
            //    Close();
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("缺少必要的 路线、采样线或材质编组\n请重新选择!", "Warning",
            //                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}

            Close();
            m_ed.WriteMessage("已完成'批量导出断面图JPG'操作");
        }//btn_ok_Click

        public ImageFormat GetFormat(string filename)

        {
            // 默认为 PNG
            var imf = ImageFormat.Png;
            if (filename.Contains("."))
            {
                // Get the filename's extension (what follows the last ".")
                string ext = filename.Substring(filename.LastIndexOf(".") + 1);

                // Get the first three characters of the extension
                if (ext.Length > 3)
                    ext = ext.Substring(0, 3);
                // Choose the format based on the extension (in lowercase)
                switch (ext.ToLower())
                {
                    case "bmp":
                        imf = ImageFormat.Bmp;
                        break;
                    case "gif":
                        imf = ImageFormat.Gif;
                        break;
                    case "jpg":
                        imf = ImageFormat.Jpeg;
                        break;
                    case "tif":
                        imf = ImageFormat.Tiff;
                        break;
                    case "wmf":
                        imf = ImageFormat.Wmf;
                        break;
                    default:
                        imf = ImageFormat.Png;
                        break;
                }
            }
            return imf;
        }//GetFormat




        // Command to capture a user-selected portion of a drawing
        [CommandMethod("WSS")]
        static public void WindowScreenShot()
        {
            //acApp.Document doc =
            //  acApp.Application.DocumentManager.MdiActiveDocument;
            //Editor ed = doc.Editor;



            //// Ask the user for the screen window to capture
            //PromptPointResult ppr =
            //  ed.GetPoint("\nSelect first point of capture window: ");

            //if (ppr.Status != PromptStatus.OK)
            //    return;

            //Point3d first = ppr.Value;
            //ppr = ed.GetCorner("\nSelect second point of capture window: ", first);
            //if (ppr.Status != PromptStatus.OK)
            //    return;
            //Point3d second = ppr.Value;
            //// Generate screen coordinate points based on the
            //// drawing points selected
            //Point pt1, pt2;
            //// First we get the viewport number
            //short vp = (short)acApp.Application.GetSystemVariable("CVPORT");
            //// Get the current UCS matrix (would be indentify if in WCS)
            //Matrix3d ucsMat =  ed.CurrentUserCoordinateSystem;
            //// And then the handle to the current drawing window
            //IntPtr hWnd = doc.Window.Handle;
            //// Now calculate the selected corners in screen coordinates
            //pt1 = ScreenFromDrawingPoint(ucsMat, hWnd, first, vp);
            //pt2 = ScreenFromDrawingPoint(ucsMat, hWnd, second, vp);
            //// Now save this portion of our screen as a raster image
            //ScreenShotToFile(pt1, pt2, null, true);
        }

        // Perform our three tranformations to get from UCS (or WCS) to screen coordinates
        //private static Point ScreenFromDrawingPoint(Matrix3d ucsMat, IntPtr hWnd, Point3d ucsPt, short vpNum)
        //{
        //    Point res;
        //    //Point3d wcsPt = ucsPt.TransformBy(ucsMat);
        //    //acedCoordFromWorldToPixel(vpNum, wcsPt.ToArray(), out res);
        //    //ClientToScreen(hWnd, ref res);
        //    return res;
        //}

        //// 保存AutoCAD屏幕
        //private static void ScreenShotToFile(Autodesk.AutoCAD.Windows.Window wd,
        //  int top, int bottom, int left, int right,
        //  string filename,
        //  bool clipboard)
        //{
        //    Point pt = wd.Location;
        //    Size sz = wd.Size;
        //    pt.X += left;
        //    pt.Y += top;
        //    sz.Height -= top + bottom;
        //    sz.Width -= left + right;
        //    SaveScreenPortion(pt, sz, filename, clipboard);
        //}



        //// 保存全屏
        //private static void ScreenShotToFile(
        //  Point pt1,
        //  Point pt2,
        //  string filename,
        //  bool clipboard)
        //{
        //    // Create the top left corner from the two corners
        //    // provided (by taking the min of both X and Y values)
        //    Point pt =  new Point(Math.Min(pt1.X, pt2.X), Math.Min(pt1.Y, pt2.Y));
        //    // Determine the size by subtracting X & Y values and
        //    // taking the absolute value of each
        //    Size sz = new Size(Math.Abs(pt1.X - pt2.X), Math.Abs(pt1.Y - pt2.Y));
        //    SaveScreenPortion(pt, sz, filename, clipboard);
        //}


        //// 保存一部分图片
        //private static void SaveScreenPortion(Point pt, Size sz, string filename, bool clipboard)
        //{
        //    // Set the bitmap object to the size of the window
        //    Bitmap bmp = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppArgb);
        //    using (bmp)
        //    {
        //        // Create a graphics object from the bitmap
        //        using (Graphics gfx = Graphics.FromImage(bmp))
        //        {
        //            // Take a screenshot of our window
        //            gfx.CopyFromScreen(pt.X, pt.Y, 0, 0, sz, CopyPixelOperation.SourceCopy);
        //            // Save the screenshot to the specified location
        //            if (filename != null && filename != "")
        //                bmp.Save(filename, ImageFormat.Png);
        //            // Copy it to the clipboard
        //            if (clipboard)
        //                System.Windows.Forms.Clipboard.SetImage(bmp);
        //        }
        //    }
        //}



    }
}
