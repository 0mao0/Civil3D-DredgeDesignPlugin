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
using System.Linq;

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_install_frame : Form
    {
        List<ObjectId> initial_sctViewIds = new List<ObjectId>();//初始选择的断面

        List<List<Point2d>> secViewPts = new List<List<Point2d>>();

        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;
        double frameWidth = 0.42;
        double frameHeight = 0.21;
        double innerW1 = 0.025;
        double innerH1 = 0.010;
        double innerW2 = 0.010;
        double innerH2 = 0.010;
        double innerW3 = 0.025;
        double innerH3 = 0.066;
        double innerW4 = 0.010;
        double innerH4 = 0.066;
        Point3d frame_corner_Pt = new Point3d();

        public shiw_gen_install_frame()
        {
            InitializeComponent();
        }// shiw_install_frame()

        public shiw_gen_install_frame(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_install_frame>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            label3.ResetText();
            label15.ResetText();

            initial_sctViewIds.Clear();
            secViewPts.Clear();

            
        }//shiw_install_frame(Database db, CivilDocument civDoc)

        private void shiw_install_frame_Load(object sender, EventArgs e)
        {
            cmbox_alignment.Items.Add("A0");
            cmbox_alignment.Items.Add("A1");
            cmbox_alignment.Items.Add("A2");
            cmbox_alignment.Items.Add("A3");

            if (m_civDoc.GetAlignmentIds().Count > 0)
            {
                cmbox_alignment.SelectedIndex = 2;
            }

            rdo_verti.Checked = true;
        }//shiw_install_frame_Load

        //更新图框内外框大小
        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbox_alignment.SelectedIndex == 0)
            {//等待更新A0
                frameWidth = 1.189 ;
                frameHeight = 0.841 ;

                innerW1 = 0.025;
                innerH1 = 0.010;

                innerW2 = 0.010;
                innerH2 = 0.010;

                innerW3 = 0.010;
                innerH3 = 0.066;

                innerW4 = 0.025;
                innerH4 = 0.066;
            }
            else if (cmbox_alignment.SelectedIndex == 1)
            {//A1
                frameWidth = 0.841;
                frameHeight = 0.594 ;

                innerW1 = 0.025;
                innerH1 = 0.010;

                innerW2 = 0.010;
                innerH2 = 0.010;

                innerW3 = 0.010;
                innerH3 = 0.066;

                innerW4 = 0.025;
                innerH4 = 0.066;
            }
            else if (cmbox_alignment.SelectedIndex == 2)
            {//A2
                frameWidth = 0.594 ;
                frameHeight = 0.42 ;

                innerW1 = 0.025;
                innerH1 = 0.010;

                innerW2 = 0.010;
                innerH2 = 0.010;

                innerW3 = 0.010;
                innerH3 = 0.066;

                innerW4 = 0.025;
                innerH4 = 0.066;
            }
            else if (cmbox_alignment.SelectedIndex == 3)
            {//A3
                frameWidth = 0.42 ;
                frameHeight = 0.297 ;

                innerW1 = 0.021;
                innerH1 = 0.010;

                innerW2 = 0.010;
                innerH2 = 0.005;

                innerW3 = 0.010;
                innerH3 = 0.050;

                innerW4 = 0.021;
                innerH4 = 0.050;
            }
            else if (cmbox_alignment.SelectedIndex == 4)
            {//A4
                frameWidth = 0.297 ;
                frameHeight = 0.21 ;

                innerW1 = 0.025;//等待更新
                innerH1 = 0.010;

                innerW2 = 0.010;
                innerH2 = 0.010;

                innerW3 = 0.010;
                innerH3 = 0.066;

                innerW4 = 0.025;
                innerH4 = 0.066;
            }
            initialCase_calculation();//调整图框大小时更新

        }//cmbox_alignment_SelectedIndexChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'批装图框'操作");
        }

        //生成按钮
        private void btn_ok_Click(object sender, EventArgs e)
        {
            #region [1]datacheck 是否有横断面图，有则排序
            if (initial_sctViewIds.Count == 0)
            {
                DialogResult result0 = MessageBox.Show("未选择横断面图，不能继续执行!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            List<shiwSect> sects = new List<shiwSect>();//排序封装后的断面
            sects = sortByStation(initial_sctViewIds);
            #endregion

            #region[2]选择出图起点
            PromptPointOptions userInputDouble = new PromptPointOptions("\n点选出图起点");
            userInputDouble.AllowArbitraryInput = false;
            PromptPointResult userInputDoubleRst = m_ed.GetPoint(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            frame_corner_Pt = userInputDoubleRst.Value;
            //label17.Text = "(" + frame_corner_Pt.X.ToString("0.0") + "," + frame_corner_Pt.X.ToString("0.0") + "）";

            //if (label17.Text == "坐标xy")
            //{
            //    DialogResult result0 = MessageBox.Show("未设置起始点，不能继续执行!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}
            #endregion

            #region[3]核心参数
            double a = double.Parse(numericUpDown1.Value.ToString());//左顶点距离顶部距离，cm
            double b = double.Parse(numericUpDown2.Value.ToString());//左顶点距离左侧距离，cm
            double c = double.Parse(numericUpDown3.Value.ToString());//断面横间距，cm
            double d = double.Parse(numericUpDown4.Value.ToString());//断面纵间距，cm
            double ratio = double.Parse(num_ratio.Value.ToString());
            a = a * ratio / 100.0;
            b = b * ratio / 100.0;
            c = c * ratio / 100.0;
            d = d * ratio / 100.0;
            frameWidth = ratio * frameWidth;
            frameHeight = ratio * frameHeight;
            #endregion

            #region[4] 最终摆放
            Hide();
            cadHandler.create_new_layer(m_db, m_ed, "批装图框", 1);
            int iFrame = -1;
            while(iFrame != -2)
            {
                //[1]绘制轮廓线,返回“内轮廓”的X、Y端值
                iFrame = iFrame + 1;
                double XLeft, XRgt, YUp, YBtm;
                Polyline frameRec = drawFrame(iFrame, ratio, out XLeft, out XRgt, out YUp, out YBtm);

                //[2]摆放断面
                bool lay = true;
                if (rdo_verti.Checked == true)
                    //纵向摆放
                    lay = sectionLayout_verti(sects, a, b, c, d, XLeft, XRgt, YUp, YBtm);
                else
                    //横向摆放
                    lay = sectionLayout_hori(sects, a, b, c, d, XLeft, XRgt, YUp, YBtm);

                if (lay == false)
                {
                    MessageBox.Show("\n 摆放失败，图框太小！", "Information", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    m_ed.WriteMessage("\n 摆放失败，图框太小！");
                    break;
                }
                m_ed.UpdateScreen();

                //[3]跳出准则
                if (sects.Count == 0)
                {
                    break;
                }
            }
            #endregion

            Close();
            m_ed.WriteMessage("\n完成'批装图框'操作");            
        }//btn_ok_Click

        //框选按钮
        private void button1_Click(object sender, EventArgs e)
        {
            PromptSelectionOptions sectionViewsSelection = new PromptSelectionOptions();
            sectionViewsSelection.MessageForAdding = "继续选择横断面图";
            sectionViewsSelection.MessageForRemoval = "从选择集中删除横断面图";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "AECC_GRAPH_SECTION_VIEW")
                 };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult sectionViewsSelectionRst = m_ed.GetSelection(sectionViewsSelection, filterType);
            if (sectionViewsSelectionRst.Status != PromptStatus.OK) return;

            //所有断面图
            int nViews = sectionViewsSelectionRst.Value.GetObjectIds().Count();
            for (int i = 0; i < nViews; i = i + 1)
            {
                ObjectId id = sectionViewsSelectionRst.Value.GetObjectIds()[i];
                initial_sctViewIds.Add(id);
            }
            initialCase_calculation();//用户框选图形后
        }//btn_ok_Click







        //以下均为辅助算法

        //【前期】图框比例的推荐值，每次更新
        private void initialCase_calculation()
        {
            label3.ResetText();
            label15.ResetText();
            secViewPts.Clear();

            if (initial_sctViewIds.Count() == 0) return;

            double recommendRatio = 0.0;
            for (int i = 0; i < initial_sctViewIds.Count(); i = i + 1)
            {
                SectionView iSectionView = commandHandler.GetWriteObject<SectionView>(m_db, initial_sctViewIds[i]);
                double length1 = Math.Abs(iSectionView.Bounds.Value.MaxPoint.X - iSectionView.Bounds.Value.MinPoint.X);
                double height1 = Math.Abs(iSectionView.Bounds.Value.MaxPoint.Y - iSectionView.Bounds.Value.MinPoint.Y);
                if (length1 / frameWidth > recommendRatio) recommendRatio = length1 / frameWidth;

                //List<Point2d> tempSecViewPts = new List<Point2d>();
                //tempSecViewPts.Add(new Point2d(0.0, 0.0));
                //tempSecViewPts.Add(new Point2d(0.0 + length1, 0.0));
                //tempSecViewPts.Add(new Point2d(0.0 + length1, 0.0 - height1));
                //tempSecViewPts.Add(new Point2d(0.0, 0 - height1));
                //secViewPts.Add(tempSecViewPts);
            }
            label3.Text = "共选择" + initial_sctViewIds.Count().ToString() + "个横断面";
            label15.Text = "建议值≥ 1:" + recommendRatio.ToString("0.0");
        }



        //【前期】重新排序,并返回一个组合式的shiwSects
        private List<shiwSect> sortByStation(List<ObjectId> listA)
        {
            List<shiwSect> newlist = new List<shiwSect>();
            List<double> stationList = new List<double>();

            for (int i = 0; i < listA.Count(); i = i + 1)
            {
                //获取断面
                SectionView iSectionView = commandHandler.GetOpenObject<SectionView>(m_db, listA[i]);
                shiwSect iSect = new shiwSect(iSectionView);

                //获取桩号
                SectionOverrideCollection s = iSectionView.GraphOverrides;
                Autodesk.Civil.DatabaseServices.Section sect = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Section>(m_db, s[0].SectionId);

                //桩号赋值
                iSect.station = sect.Station;

                //进行排序
                if (i == 0)
                {
                    newlist.Add(iSect);
                    stationList.Add(sect.Station);
                }
                else if (i == 1)
                {
                    if (sect.Station >= stationList[0])
                    {
                        newlist.Insert(1, iSect);
                        stationList.Insert(1, sect.Station);
                    }
                    else
                    {
                        newlist.Insert(0, iSect);
                        stationList.Insert(0, sect.Station);
                    }
                }
                else
                {
                    bool listChanged = false;
                    for (int j = 0; j < newlist.Count()-1; j = j + 1)
                    {
                        //看是否位于两个值的中间
                        if (sect.Station >= stationList[j] && sect.Station <= stationList[j + 1])
                        {
                            newlist.Insert(j+1, iSect);
                            stationList.Insert(j+1, sect.Station);
                            listChanged = true;
                            break;
                        }
                        listChanged = false;
                    }
                    if (listChanged == false)
                    {
                        //不在中间，那就在两头
                        if (sect.Station <= stationList[0])
                        {
                            newlist.Insert(0, iSect);
                            stationList.Insert(0, sect.Station);
                        }
                        else
                        {
                            newlist.Add(iSect);
                            stationList.Add(sect.Station);
                        }
                    }
                }

            }//for循环

            return newlist;
        }



        //计算当前要绘制的图框，返回外边界Polyline，以及内部绘制范围XY
        private Polyline drawFrame(int iFrame,double ratio, out double XL, out double XR, out double YU, out double YB)
        {
            List<Point2d> frameOuterPoints = new List<Point2d>();
            frameOuterPoints.Add(new Point2d(frame_corner_Pt.X + frameWidth * iFrame, frame_corner_Pt.Y));
            frameOuterPoints.Add(new Point2d(frame_corner_Pt.X + frameWidth * (iFrame + 1), frame_corner_Pt.Y));
            frameOuterPoints.Add(new Point2d(frame_corner_Pt.X + frameWidth * (iFrame + 1), frame_corner_Pt.Y - frameHeight));
            frameOuterPoints.Add(new Point2d(frame_corner_Pt.X + frameWidth * iFrame, frame_corner_Pt.Y - frameHeight));

            List<Point2d> frameInnerPoints = new List<Point2d>();
            frameInnerPoints.Add(new Point2d(frameOuterPoints[0].X + innerW1 * ratio, frameOuterPoints[0].Y - innerH1 * ratio));
            frameInnerPoints.Add(new Point2d(frameOuterPoints[1].X - innerW2 * ratio, frameOuterPoints[1].Y - innerH2 * ratio));
            frameInnerPoints.Add(new Point2d(frameOuterPoints[2].X - innerW3 * ratio, frameOuterPoints[2].Y + innerH3 * ratio));
            frameInnerPoints.Add(new Point2d(frameOuterPoints[3].X + innerW4 * ratio, frameOuterPoints[3].Y + innerH4 * ratio));

            XL = frameInnerPoints[0].X;
            XR = frameInnerPoints[1].X;
            YU = frameInnerPoints[0].Y;
            YB = frameInnerPoints[3].Y;

            Polyline frameRec = new Polyline();
            frameRec.AddVertexAt(0, frameOuterPoints[0], 0, 0, 0);
            frameRec.AddVertexAt(1, frameOuterPoints[1], 0, 0, 0);
            frameRec.AddVertexAt(2, frameOuterPoints[2], 0, 0, 0);
            frameRec.AddVertexAt(3, frameOuterPoints[3], 0, 0, 0);
            frameRec.Closed = true;
            frameRec.Layer = "批装图框";

            Polyline frameRecInner = new Polyline();
            frameRecInner.AddVertexAt(0, frameInnerPoints[0], 0, 0, 0);
            frameRecInner.AddVertexAt(1, frameInnerPoints[1], 0, 0, 0);
            frameRecInner.AddVertexAt(2, frameInnerPoints[2], 0, 0, 0);
            frameRecInner.AddVertexAt(3, frameInnerPoints[3], 0, 0, 0);
            frameRecInner.Closed = true;
            frameRecInner.Layer = "0";

            using (Transaction tr = m_db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = tr.GetObject(m_db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord acBlkTblRec = tr.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                acBlkTblRec.AppendEntity(frameRec);
                tr.AddNewlyCreatedDBObject(frameRec, true);

                acBlkTblRec.AppendEntity(frameRecInner);
                tr.AddNewlyCreatedDBObject(frameRecInner, true);

                tr.Commit();
            }
            m_ed.UpdateScreen();

            return frameRec;
        }




        #region【纵向算法】
        //【纵向】计算并且移动断面图-
        public bool sectionLayout_verti(List<shiwSect> sects,
                                           double offsetX, double offsetY, double secX, double secY,
                                           double XLeft, double XRight, double YUp, double YBtm)
        {
            int nSect = sects.Count;
            if (nSect == 0) return false;

            //00 初始值
            double xLeft = XLeft + offsetX;
            double xRight = xLeft;
            double yUp = YUp;
            double yBtm = yUp - offsetY +secY;
            double xmax = xLeft;
            List<double> yBtms = null;//第一列的底标高集合

            //01先放第一列作为标杆
            int fisrtSects = layFirstColumn(sects, xLeft, xRight, yUp, yBtm, secY, YBtm, XRight, out xmax, out yBtms);
            if (fisrtSects == 0) return false;

            //02摆放剩余列
            while (sects.Count != 0)
            {
                layOtherColumns(sects, secX, yBtms, XRight, ref xmax);//每一次xmax都会变大

                if (xmax > XRight) return true; //超出右侧边界，那必须退出，画下一张图
            }


            return true;
        }

        //【纵向】摆放第一列
        private int layFirstColumn(List<shiwSect> sects, 
                                    double xLeft, double xRight, double yUp, double yBtm, 
                                    double secY, double YBtm, double XRight,
                                    out double xmax, out List<double> yBtms)
        {
            //设定要输出参数的初始值
            xmax = xLeft;
            yBtms = new List<double>();

            int k = 0;//记录一共放了几个
            while (sects.Count != 0)
            {
                //每次都取第一个，因为摆放好的已经被删除了
                shiwSect sect = sects[0];

                //sect的上下左右值
                xLeft = xLeft + 0.0;
                xRight = xLeft + sect.width;
                yUp = yBtm - secY;
                yBtm = yUp - sect.height;
                
                //确定最右的极值，用于下一轮摆放
                if (xRight > xmax)
                    xmax = xRight;

                //超出下界的时候，退出
                if (yBtm < YBtm)
                    break;
                if (xRight > XRight)
                    break;

                //移动横断面
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    SectionView sectView = commandHandler.GetWriteObject<SectionView>(m_db, sect.id);
                    sectView.Location = new Point3d(0.5 * (xLeft + xRight), yBtm, 0);
                    tr.Commit();
                    m_ed.UpdateScreen();
                }

                //成功移动后，从列表中删除自己
                sects.RemoveAt(0);
                yBtms.Add(yBtm);
                k = k + 1;
            }

            return k;
        }

        //【纵向】摆放剩余列
        private bool layOtherColumns(List<shiwSect> sects, double secX, List<double> yBtms, double XRight,
                                    ref double xmax)
        {
            //确定循环多少次
            int nSects = Math.Min(sects.Count, yBtms.Count);

            //开始计算
            double xLeft = xmax + secX;
            for (int i = 0; i< nSects; i =i+1)
            {
                //每次都取第一个，因为摆放好的已经被删除了
                shiwSect sect = sects[0];

                //确定最右的极值，用于下一轮摆放
                double xRight = xLeft + sect.width;
                if (xRight > xmax)
                    xmax = xRight;

                //因为使用了上一组的下界，所有不会有向下超出的问题，但会有向有超出的问题
                if (xRight > XRight)
                    break;

                //移动横断面
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    SectionView sectView = commandHandler.GetWriteObject<SectionView>(m_db, sect.id);
                    sectView.Location = new Point3d(0.5 * (xLeft + xRight), yBtms[i], 0);
                    tr.Commit();
                    m_ed.UpdateScreen();
                }

                //成功移动后，从列表中删除自己
                sects.RemoveAt(0);
            }

            return true;
        }


        #endregion



        #region【横向算法】
        //【横向】计算并且移动断面图-
        public bool sectionLayout_hori(List<shiwSect> sects,
                                           double offsetX, double offsetY, double secX, double secY,
                                           double XLeft, double XRight, double YUp, double YBtm)
        {
            int nSect = sects.Count;
            if (nSect == 0) return false;

            //00 初始值
            double xLeft = XLeft + offsetX;
            double xRight = xLeft;
            double yUp = YUp - offsetY;
            double yBtm = yUp;
            double ymax = yBtm;
            List<double> yCenters = null;//第一列的底标高集合

            //01先放第一行作为标杆
            int fisrtSects = layFirstRow(sects, xLeft, xRight, yUp, yBtm, secY, YBtm, XRight, out ymax, out yCenters);
            if (fisrtSects == 0) return false;

            //02摆放剩余列
            while (sects.Count != 0)
            {
                layOtherRows(sects, secY, yCenters, YBtm, ref ymax);//每一次xmax都会变大

                if (ymax < YBtm) return true; //超出右侧边界，那必须退出，画下一张图
            }


            return true;
        }


        //【横向】摆放第一行
        private int layFirstRow(List<shiwSect> sects,
                                    double xLeft, double xRight, double yUp, double yBtm,
                                    double secX, double YBtm, double XRight,
                                    out double ymax, out List<double> yCenters)
        {
            //设定要输出参数的初始值
            ymax = yBtm;
            yCenters = new List<double>();

            int k = 0;//记录一共放了几个
            while (sects.Count != 0)
            {
                //每次都取第一个，因为摆放好的已经被删除了
                shiwSect sect = sects[0];

                //sect的上下左右值
                xLeft = xRight + secX;
                xRight = xLeft + sect.width;
                yUp = yUp - 0.0;
                yBtm = yUp - sect.height;

                //确定最底部的极值，用于下一轮摆放
                if (yBtm < ymax)
                    ymax = yBtm;

                //超出下界的时候，退出
                if (yBtm < YBtm)
                    break;
                if (xRight > XRight)
                    break;

                //移动横断面
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    SectionView sectView = commandHandler.GetWriteObject<SectionView>(m_db, sect.id);
                    sectView.Location = new Point3d(0.5 * (xLeft + xRight), yBtm, 0);
                    tr.Commit();
                    m_ed.UpdateScreen();
                }

                //成功移动后，从列表中删除自己
                sects.RemoveAt(0);
                yCenters.Add(0.5 * (xLeft + xRight));
                k = k + 1;
            }

            return k;
        }


        //【横向】摆放剩余行
        private bool layOtherRows(List<shiwSect> sects, double secY, List<double> yCenters, double YBtm,
                                    ref double ymax)
        {
            //确定循环多少次
            int nSects = Math.Min(sects.Count, yCenters.Count);

            //开始计算
            double yUp = ymax - secY;
            for (int i = 0; i < nSects; i = i + 1)
            {
                //每次都取第一个，因为摆放好的已经被删除了
                shiwSect sect = sects[0];

                //确定最下的极值，用于下一轮摆放
                double yBtm = yUp - sect.height;
                if (yBtm < ymax)
                    ymax = yBtm;

                //因为使用了上一组的下界，所有不会有向右超出的问题，但会有向下超出的问题
                if (yBtm < YBtm)
                    break;

                //移动横断面
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    SectionView sectView = commandHandler.GetWriteObject<SectionView>(m_db, sect.id);
                    sectView.Location = new Point3d(yCenters[i], yBtm, 0);
                    tr.Commit();
                    m_ed.UpdateScreen();
                }

                //成功移动后，从列表中删除自己
                sects.RemoveAt(0);
            }

            return true;
        }
        #endregion



    }
}
