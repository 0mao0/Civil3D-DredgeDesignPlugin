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

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_rotate_riverMP : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        List<ObjectId> txtListIds = new List<ObjectId>();
        List<ObjectId> lineListIds = new List<ObjectId>();
        Alignment oAlign;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_rotate_riverMP()
        {
            InitializeComponent();
        }// shiw_rotate_riverMP()

        public shiw_gen_rotate_riverMP(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_rotate_riverMP>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
            cmbox_alignment.Items.Clear();
            alignmentIdsList.Clear();
            txtListIds.Clear();
            lineListIds.Clear();
            label4.ResetText();
        }//shiw_rotate_riverMP(Database db, CivilDocument civDoc)

        private void shiw_rotate_riverMP_Load(object sender, EventArgs e)
        {
            foreach (ObjectId oAlignmentId in m_civDoc.GetAlignmentIds())
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignmentId);
                cmbox_alignment.Items.Add(oAlignment.Name);
                alignmentIdsList.Add(oAlignmentId);
                //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("道路数目" + oCorridorCollection.Count.ToString + " " + cmbox_corridor.Items.Count.ToString + vbLf)
            }

            if (m_civDoc.GetAlignmentIds().Count > 0)
            {
                cmbox_alignment.SelectedIndex = 0;
            }
        }//shiw_rotate_riverMP_Load

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {}//cmbox_alignment_SelectedIndexChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'内河疏浚 点旋归正'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            string errorLine = "";
            string repeatedLine = "";

            if (txtListIds.Count == 0 || lineListIds.Count == 0)
            {
                DialogResult result0 = MessageBox.Show("测线或文本的个数为0，不能继续执行!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (cmbox_alignment.Items.Count == 0)
            {
                DialogResult result0 = MessageBox.Show("缺少路线!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cmbox_alignment.SelectedIndex]);
            cadHandler.create_new_layer(m_db, m_ed, "05shiw点旋归正_成功", 3);//绿色
            cadHandler.create_new_layer(m_db, m_ed, "05shiw点旋归正_失败", 5);//红色

            ObjectId mesureLineGroupId = cadHandler.gen_sapLineGroup(m_db, m_ed, oAlign.Id, oAlign.Name + "-测量线（斜）");
            ObjectId rotateLineGroupId = cadHandler.gen_sapLineGroup(m_db, m_ed, oAlign.Id, oAlign.Name + "-采样线（正）");

            ObjectId mesureLineStyleId = cadHandler.gen_sapLineStyle(m_db, m_civDoc, oAlign.Id, "测线样式", 1);//蓝色
            ObjectId rotateLineStyleId = cadHandler.gen_sapLineStyle(m_db, m_civDoc, oAlign.Id, "垂线样式", 5);//红色

            Point2dCollection MP_insctPoint2ds = new Point2dCollection();//测线与路线的交点集合
            List<double> MP_insctStations = new List<double>();
            Plane xyPlane = new Plane(new Point3d(0, 0, 0), new Vector3d(0, 0, 1));
            int suceesItemCount = 0;
            int faliureItemCount = 0;
            int repeatItemCount = 0;
            List<string> faliureLine_outBounds = new List<string>();

            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "点旋归正...请耐心等待运行中");
            for (int i = 0; i < lineListIds.Count; i = i + 1)
            {                
                DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / lineListIds.Count));
                //01-测线检查：是否相交，交点是否合规
                //如果是一条闭合的曲线，则让他不闭合，这样才有首尾点
                //Curve mesureLineOb = commandHandler.GetOpenObject<Curve>(m_db, lineListIds[i]);
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    Object ob = commandHandler.GetOpenObject<Object>(m_db, lineListIds[i]);
                    if (ob.GetType() == typeof(Polyline))
                    {
                        Polyline ply = commandHandler.GetWriteObject<Polyline>(m_db, lineListIds[i]);
                        ply.Closed = false;
                    }

                    Curve lineOb = commandHandler.GetOpenObject<Curve>(m_db, lineListIds[i]);
                    Line mesureLineOb = new Line(new Point3d(lineOb.StartPoint.X, lineOb.StartPoint.Y, 0),
                                           new Point3d(lineOb.EndPoint.X, lineOb.EndPoint.Y, 0));//必须都是高程为0



                Point3dCollection insctPts3D = new Point3dCollection();
                mesureLineOb.IntersectWith(oAlign, Intersect.OnBothOperands, xyPlane, insctPts3D, IntPtr.Zero, IntPtr.Zero);
                double mStation = 0.0;
                double mOffset = 0.0;
                bool goCreateBothLines = false;

                for (int insctPtsNo = 0; insctPtsNo < insctPts3D.Count - 1; insctPtsNo = insctPtsNo + 1)
                {
                    double dist = insctPts3D[insctPtsNo].DistanceTo(insctPts3D[insctPtsNo + 1]);
                    if (dist > Tolerance.Global.EqualPoint)
                    {
                        goCreateBothLines = false;//同一条测线与路线相交两次，如河道急弯，且立即退出循环，进入下一条测线。
                        break;
                    }
                    else
                    {
                        goCreateBothLines = true;//同一条测线与路线折点相交
                    }
                }

                //02-遍历有效测线，开始旋转

                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);

                    if (insctPts3D.Count == 1 || goCreateBothLines == true)
                    {
                        Point2d alignPoint = insctPts3D[0].Convert2d(xyPlane);
                        oAlign.StationOffset(alignPoint.X, alignPoint.Y, 0, ref mStation, ref mOffset);
                        MP_insctPoint2ds.Add(new Point2d(alignPoint.X, alignPoint.Y));
                        MP_insctStations.Add(mStation);
                        //在圆心出画圈圈
                        //Circle stationCircle   = new Circle();
                        //stationCircle.Center = new Point3d(alignPoint.X, alignPoint.Y, 0);
                        //stationCircle.Radius = 5;
                        //acBlkTblRec.AppendEntity(stationCircle);
                        //tr.AddNewlyCreatedDBObject(stationCircle, true);

                        //测线sampleLine化
                        bool isExsited = false;
                        string sampleLineName = oAlign.Name + "-测线-" + mStation.ToString("0.00");
                        Point2dCollection mesureLineVertices = mesureLineVertices = geomHandler.Get_LRlineVetices(oAlign, mesureLineOb);
                        ObjectId mesureLineId = cadHandler.gen_sapLine(m_db, m_ed, mesureLineGroupId, sampleLineName, mesureLineVertices, mesureLineStyleId, "C-ROAD-SAMP", out isExsited);
                        if (isExsited == true)
                        {
                            repeatItemCount = repeatItemCount + 1;
                            if(mesureLineVertices.Count > 0)
                                repeatedLine = repeatedLine +"\n 重线" +repeatItemCount.ToString() + "的起点：" + mesureLineVertices[0];
                            continue;
                        }
                        SampleLine mesureLineSp = commandHandler.GetOpenObject<SampleLine>(m_db, mesureLineId);
                        //测线两侧的长度
                        Line2d leftLine = new Line2d(mesureLineVertices[0], alignPoint);
                        Line2d rightLine = new Line2d(alignPoint, mesureLineVertices[1]);

                        //垂线sampleLine化
                        sampleLineName = oAlign.Name + "-垂线-" + mStation.ToString("0.00");
                        Point2dCollection rotateLineVertices = rotateLineVertices = geomHandler.Get_OffsetPoints(oAlign, mStation, leftLine.GetLength(0, 1), rightLine.GetLength(0, 1));
                        ObjectId rotateLineId = cadHandler.gen_sapLine(m_db, m_ed, rotateLineGroupId, sampleLineName, rotateLineVertices, rotateLineStyleId, "C-ROAD-SAMP", out isExsited);
                        SampleLine rotateLineSp = commandHandler.GetOpenObject<SampleLine>(m_db, rotateLineId);

                        for (int j = 0; j < txtListIds.Count; j = j + 1)
                        {
                            DBText txtOb = commandHandler.GetWriteObject<DBText>(m_db, txtListIds[j]);
                            Point3d txtPosition = new Point3d(txtOb.Position.X, txtOb.Position.Y, 0);

                            //使用cloestpoint法，但是无法extend，需后续研究。如果不在线上，则continue，直接进入下一个。
                            Point3d closestP = mesureLineOb.GetClosestPointTo(txtPosition, true);
                            double distance = (closestP.Convert2d(xyPlane) - txtPosition.Convert2d(xyPlane)).Length;
                            if (distance > Tolerance.Global.EqualPoint) continue;

                            using (Circle txtCircle = new Circle())
                            {
                                txtCircle.Center = new Point3d(txtOb.Position.X, txtOb.Position.Y, 0);
                                txtCircle.Radius = 0.01;
                                //acBlkTblRec.AppendEntity(txtCircle)
                                //tr.AddNewlyCreatedDBObject(txtCircle, True)
                                Point3dCollection insctPts = new Point3dCollection();
                                mesureLineSp.IntersectWith(txtCircle, Intersect.ExtendThis, insctPts, IntPtr.Zero, IntPtr.Zero);
                                if (insctPts.Count == 2)
                                {
                                    double m2rAngle = geomHandler.Get_2Lines_Angle(mesureLineVertices, rotateLineVertices);
                                    CoordinateSystem3d curUCS = m_ed.CurrentUserCoordinateSystem.CoordinateSystem3d;
                                    //if( Math.Abs(m2rAngle) > Math.PI / 4.0 )
                                    //    ed.WriteMessage(sampleLineName + "的旋转角度过大：" + m2rAngle.ToString + "请注意该处文字。")
                                    using (DBText acText = new DBText())
                                    {
                                        acText.Layer = "05shiw点旋归正_成功";
                                        acText.Position = txtOb.Position;
                                        acText.Height = txtOb.Height;
                                        acText.WidthFactor = txtOb.WidthFactor;
                                        acText.TextString = txtOb.TextString;
                                        acText.TextStyleId = txtOb.TextStyleId;
                                        acBlkTblRec.AppendEntity(acText);
                                        tr.AddNewlyCreatedDBObject(acText, true);
                                        acText.TransformBy(Matrix3d.Rotation(m2rAngle, curUCS.Zaxis, insctPts3D[0]));
                                    }
                                    //txtOb.TransformBy(Matrix3d.Rotation(m2rAngle, curUCS.Zaxis, insctPts3D(0)))
                                }//if
                            }//using circle
                        }//for each txt

                        suceesItemCount = suceesItemCount + 1;
                    }// for each line
                    else
                    {
                        faliureItemCount = faliureItemCount + 1;
                        using (Line faliureCurve = new Line())
                        {
                            faliureCurve.Layer = "05shiw点旋归正_失败";
                            faliureCurve.StartPoint = mesureLineOb.StartPoint;
                            faliureCurve.EndPoint = mesureLineOb.EndPoint;
                            acBlkTblRec.AppendEntity(faliureCurve);
                            tr.AddNewlyCreatedDBObject(faliureCurve, true);
                            errorLine = errorLine +"\n 错线" +faliureItemCount.ToString() + "的起点：" + faliureCurve.StartPoint;
                        }
                    }
                    tr.Commit();
                }//using transaction
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();

            string info;
            info = "\n【原测线共】：" +lineListIds.Count.ToString() + "条";
            info = info + "\n【  已重复】：" + repeatItemCount.ToString() + "条";
            if (repeatItemCount != 0)
            {
                info = info + "\n【重复测线】：" + repeatItemCount.ToString() + "条，位于图层：05shiw点旋归正_失败。\n 错线具体信息：";
                info = info + repeatedLine;
            }
            info = info+ "\n【成功旋转】：" +suceesItemCount.ToString() + "条";
            if (faliureItemCount != 0)
            {
                info = info + "\n【失败旋转】：" + faliureItemCount.ToString() + "条，位于图层：05shiw点旋归正_失败。\n 错线具体信息：";
                info = info + errorLine;                   
            }

            DialogResult result = MessageBox.Show(info, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            m_ed.WriteMessage(info);

            Close();
            m_ed.WriteMessage("\n完成'内河疏浚 点旋归正'操作");            
        }//btn_ok_Click

        //框选按钮
        private void button1_Click(object sender, EventArgs e)
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加高程文本点和测线";
            pointEntitySelection.MessageForRemoval = "删除高程文本点或者测线";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<or"),
                    new TypedValue((int)DxfCode.Start, "TEXT"),
                    new TypedValue((int)DxfCode.Start, "LINE"),
                        new TypedValue((int)DxfCode.Operator, "<and"),
                        new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                        //new TypedValue((int)DxfCode.Operator, "="),
                        //new TypedValue(90, 2),// 端点数
                        new TypedValue((int)DxfCode.Operator, "and>"),
                    new TypedValue((int)DxfCode.Operator, "or>")
                };

            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = m_ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            string errorMsg = "";
            int errorI = 0;
            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                txtListIds.Clear();
                lineListIds.Clear();
                foreach (ObjectId EntityId in pointEntityRst.Value.GetObjectIds())
                {
                    Object ob = m_trans.GetObject(EntityId, OpenMode.ForRead);
                    if (ob.GetType() == typeof(DBText))
                        txtListIds.Add(EntityId);
                    //ed.WriteMessage(vbLf + "文本点：" + CType(ob, DBText).TextString + "总量：" + txtListIds.Count.ToString)
                    else
                    {
                        if (ob.GetType() == typeof(Line))
                            lineListIds.Add(EntityId);
                        else if (ob.GetType() == typeof(Polyline))
                        {
                            Polyline pl = m_trans.GetObject(EntityId, OpenMode.ForRead) as Polyline;
                            if (pl.NumberOfVertices == 2)
                                lineListIds.Add(EntityId);
                            else
                            {
                                errorI = errorI + 1;
                                errorMsg = errorMsg + "测线" + errorI +"的节点超过2个，其起点为："+ pl.StartPoint + "\n";
                            }
                        }
                    }

                    //ed.WriteMessage(vbLf + "归一线：" + EntityId.ToString + "总量：" + lineListIds.Count.ToString)
                }
                label4.Text = lineListIds.Count.ToString() + "条测线\n" + txtListIds.Count.ToString() + "个文本点";
                if (!string.IsNullOrWhiteSpace(errorMsg))
                {
                    m_ed.WriteMessage("\n归一线存在以下问题：\n" + errorMsg + "请注意修正！");
                    MessageBox.Show("测线存在以下问题：\n" + errorMsg + "请注意修正！", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                    
            }

        }//btn_ok_Click




    }
}
