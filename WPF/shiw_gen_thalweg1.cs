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
using System.Linq;

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_thalweg1 : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Document m_doc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_thalweg1()
        {
            InitializeComponent();
        }// shiw_gen_spLines()

        public shiw_gen_thalweg1(Database db, Document doc, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_export_thalweg>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_doc = doc;
            m_civDoc = civDoc;
            m_ed = ed;

            cbx_align.Items.Clear();
            cbx_align_Lef.Items.Clear();
            cbx_align_Right.Items.Clear();
            cmbox_surface.Items.Clear();

            alignmentIdsList.Clear();
            surfaceIdsList.Clear();

            label4.ResetText();
            unit_endStation.ResetText();
            unit_startStation.ResetText();

            chk_perpend2side.Checked = true;
            chk_perpend2side.Checked = false;
        }//shiw_gen_spLines(db,dic,ed)

        private void shiw_gen_spLines_Load(object sender, EventArgs e)
        {
            //rdo_half.Visible = false;
            //rdo_perpend.Visible = false;

            ObjectIdCollection oAlignemetIds = m_civDoc.GetAlignmentIds();
            foreach (ObjectId oAlignemetId in oAlignemetIds)
            {
                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, oAlignemetId);
                if (oAlignment == null) continue;

                cbx_align.Items.Add(oAlignment.Name);
                cbx_align_Lef.Items.Add(oAlignment.Name);
                cbx_align_Right.Items.Add(oAlignment.Name);

                alignmentIdsList.Add(oAlignemetId);
            }
            if (oAlignemetIds.Count > 0)
            {
                cbx_align.SelectedIndex = 0;
                cbx_align_Lef.SelectedIndex = 0;
                cbx_align_Right.SelectedIndex = 0;
            }

            SettingsAlignment alignmentSettings = m_civDoc.Settings.GetSettings<SettingsAlignment>();
            if (alignmentSettings.Station.Unit.Value.ToString() == "Meter")
            {
                unit_endStation.Text = "米";
                unit_startStation.Text = "米";
                unit_gap.Text = "米";
                unit_swath.Text = "米";
                unit_extend.Text = "米";
            }
            else
            {
                unit_endStation.Text = "英尺";
                unit_startStation.Text = "英尺";
                unit_gap.Text = "英尺";
                unit_swath.Text = "英尺";
                unit_extend.Text = "英尺";
            }

            //曲面情况
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                Autodesk.Civil.DatabaseServices.Surface oSurface =
                    commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Surface>(m_db, oSurfaceId);
                if (oSurface == null) continue;

                if (oSurface is TinSurface)
                {
                    cmbox_surface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                }
            }
            if (surfaceIdsList.Count > 0)
                cmbox_surface.SelectedIndex = 0;

            //DBDictionary plSettings = commandHandler.GetOpenObject<DBDictionary>(m_db,m_db.PlotSettingsDictionaryId);
            //if (plSettings. == "Meter")
            //{
            //    unit_endStation.Text = "米";
            //    unit_startStation.Text = "米";
            //}
            //else
            //{
            //    unit_endStation.Text = "英尺";
            //    unit_startStation.Text = "英尺";
            //}
        }//shiw_gen_spLines_Load


        //确认
        private void btn_ok_Click(object sender, EventArgs e)
        {
            #region 【1】有效性核查
            double gap = double.Parse(num_gap.Value.ToString()); //测线间隔
            double swath = double.Parse(num_swath.Value.ToString()); //两侧距离
            double startingStation = double.Parse(num_startStation.Value.ToString());// oAlign.StartingStation;
            double endingStation = double.Parse(num_endStation.Value.ToString());//oAlign.EndingStation;
            double extendLength = double.Parse(num_extend.Value.ToString());//oAlign.EndingStation;
            ObjectId Id_surf = surfaceIdsList[cmbox_surface.SelectedIndex];
            TinSurface oSurface = commandHandler.GetOpenObject<TinSurface>(m_db, Id_surf);

            if (cbx_align.Items.Count == 0 )
            {
                MessageBox.Show("缺少必要的 路线\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (startingStation >= endingStation)
            {
                MessageBox.Show("起点大于或等于终点，请修正!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            ObjectId Id_alig = alignmentIdsList[cbx_align.SelectedIndex];
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, Id_alig);

            ObjectId Id_Alig_Left = ObjectId.Null;
            Id_Alig_Left = alignmentIdsList[cbx_align_Lef.SelectedIndex];
            Alignment align_left = commandHandler.GetOpenObject<Alignment>(m_db, Id_Alig_Left);

            ObjectId Id_Alig_Right = ObjectId.Null;
            Id_Alig_Right = alignmentIdsList[cbx_align_Right.SelectedIndex];
            Alignment align_right = commandHandler.GetOpenObject<Alignment>(m_db, Id_Alig_Right);

            if (oAlign == null)
            {
                MessageBox.Show("中轴线不存在\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (align_left == null)
            {
                MessageBox.Show("左边线不存在\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (align_right == null)
            {
                MessageBox.Show("右边线不存在\n请重新选择!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            #endregion

            #region 【2】采样线桩号List
            List<Station> splSations = commandHandler.getSplSations(m_db, Id_alig, gap, chk_containKPt.Checked, 
                                                                    startingStation,endingStation);

            //foreach (Station sr in splSations)
            //{
            //    m_ed.WriteMessage("\n" + sr.RawStation + "," + sr.StationType + "," + sr.GeometryStationType);
            //}
            m_ed.WriteMessage("\n拟生成" + splSations.Count.ToString() + "条采样线。");
            #endregion

            #region 【3】计算每个桩号的采样线CAD点
            List<Point2dCollection> spl_Pts = new List<Point2dCollection>();
            spl_Pts = cadHandler.get_sapLines_Pts(m_doc, m_db, Id_alig, splSations, swath, rdo_half.Checked);
            #endregion

            #region 【4】延长到边线
            foreach (Point2dCollection spl in spl_Pts)
            {
                Point2d extendPt;
                if (spl.Count < 3)
                {
                    continue;
                }

                if (chk_perpend2side.Checked == true && chk_leftAlign.Checked == true)
                {
                    bool leftHasInsct = geomHandler.get_line_align_isct(m_db, spl[1], spl[0], align_left, out extendPt);
                    if (leftHasInsct)
                    {
                        spl.RemoveAt(0);
                        spl.Insert(0, extendPt);
                    }
                }

                if (chk_perpend2side.Checked == true && chk_rightAlign.Checked == true)
                {
                    bool rightHasInsct = geomHandler.get_line_align_isct(m_db, spl[1], spl[2], align_right, out extendPt);
                    if (rightHasInsct)
                    {
                        spl.RemoveAt(2);
                        spl.Add(extendPt);
                    }
                }
            }
            #endregion

            #region 【5】继续延长为垂直交线
            foreach (Point2dCollection spl in spl_Pts)
            {
                Point2d extendPt = new Point2d();
                if (spl.Count < 3)
                {
                    continue;
                }

                if (chk_perpend2side.Checked == true && chk_leftAlign.Checked == true)
                {
                    if(geomHandler.get_perpend_Pt(m_doc, m_db, spl[1], spl[0], Id_Alig_Left, extendLength, rdo_half.Checked, out extendPt))
                        spl.Insert(0, extendPt);
                }

                if (chk_perpend2side.Checked == true && chk_rightAlign.Checked == true)
                {
                    if (geomHandler.get_perpend_Pt(m_doc, m_db, spl[spl.Count-2], spl[spl.Count - 1], Id_Alig_Right, extendLength, rdo_half.Checked, out extendPt))
                        spl.Add(extendPt);
                }
            }
            #endregion

            #region【6】图层样式等基本信息
            //图层、样式等信息
            LayerTable layerTable = commandHandler.GetOpenObject<LayerTable>(m_db, m_db.LayerTableId);
            ObjectId align_layerId = layerTable["0"];
            ObjectId align_styleId = m_civDoc.Styles.AlignmentStyles[0];
            ObjectId align_labelId = m_civDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles[0];

            ObjectId prof_layerId = layerTable["0"];
            ObjectId prof_styleId = m_civDoc.Styles.ProfileStyles[0];
            ObjectId prof_labelId = m_civDoc.Styles.LabelSetStyles.ProfileLabelSetStyles[0];

            ObjectId profview_bandId = m_civDoc.Styles.ProfileViewBandSetStyles[0];//"_No Bands"
            ProfileViewBandSet profview_band = commandHandler.GetOpenObject<ProfileViewBandSet>(m_db, profview_bandId);
            ObjectId profview_styleId = m_civDoc.Styles.ProfileViewStyles[0];//"Profile View"
            ProfileViewStyle profview_style = commandHandler.GetOpenObject<ProfileViewStyle>(m_db, profview_styleId);

            #endregion

            #region 【7】计算深泓线
            Point3dCollection maxPts3D = new Point3dCollection();
            Point2dCollection maxPts2D = new Point2dCollection();
            Point3dCollection minPts3D = new Point3dCollection();
            Point2dCollection minPts2D = new Point2dCollection();

            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "计算深泓线、滩脊线中...");
            int iSPL = 0;
            foreach (Point2dCollection pts in spl_Pts)
            {
                //[1]桩号处建立一条alignment
                ObjectId tempAl_id = cadHandler.createAlignmentedSampleLine(m_civDoc, m_db, pts);
                Alignment tempAlignment = commandHandler.GetOpenObject<Alignment>(m_db, tempAl_id);

                if (tempAl_id == ObjectId.Null) continue;
                if (tempAlignment == null) continue;

                //[2]通过alignment建立profile
                ObjectId proId = Profile.CreateFromSurface(tempAl_id.ToString(), tempAl_id, Id_surf, prof_layerId, prof_styleId, prof_labelId);
                Profile prof = commandHandler.GetWriteObject<Profile>(m_db, proId);

                //[3]获取profile的点集
                List<ProfilePVI> sectionPts = new List<ProfilePVI>();
                foreach (ProfilePVI pvi in prof.PVIs)
                {
                    sectionPts.Add(pvi);
                }

                //[4]计算Max和Min
                try
                {
                    if (sectionPts.Count != 0)
                    {
                        double est = 0.0;
                        double nor = 0.0;
                        double currentStation = 0.0;
                        double currentOff = 0.0;
                        oAlign.StationOffset(pts[1].X, pts[1].Y, ref currentStation, ref currentOff);

                        double minEle = sectionPts.OrderBy(g => g.Elevation).First().Elevation; ;
                        List<ProfilePVI> smallestIndex = sectionPts.Where(g => g.Elevation == minEle).ToList();
                        //int index = commandHandler.IndexOfMin(sectionPts);
                        //double xMin = currentStation;
                        //double yMin = smallestIndex.Station - swath;//起点是0，不是-swath
                        //double zMin = smallestIndex.Elevation;
                        foreach (ProfilePVI p in smallestIndex)
                        {
                            tempAlignment.PointLocation(p.Station, 0.0, ref est, ref nor);
                            maxPts3D.Add(new Point3d(est, nor, p.Elevation));
                            maxPts2D.Add(new Point2d(est, nor));
                        }

                        double maxEle = sectionPts.OrderByDescending(g => g.Elevation).First().Elevation; ;
                        List<ProfilePVI> biggestIndex = sectionPts.Where(g => g.Elevation == maxEle).ToList();
                        //index = commandHandler.IndexOfMax(sectionPts);
                        //double xMax = currentStation;
                        //double yMax = smallestIndex.Station - swath;
                        //double zMax = smallestIndex.Elevation;
                        foreach (ProfilePVI p in biggestIndex)
                        {
                            tempAlignment.PointLocation(p.Station, 0.0, ref est, ref nor);
                            minPts3D.Add(new Point3d(est, nor, p.Elevation));
                            minPts2D.Add(new Point2d(est, nor));
                        }
                    }
                }
                catch
                {
                }


                //[5]删除临时采样线tempAl
                using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
                {
                    Alignment tempAl = commandHandler.GetWriteObject<Alignment>(m_db, tempAl_id);
                    tempAl.Erase();
                    m_trans.Commit();
                    m_trans.Dispose();
                }
                iSPL = iSPL + 1;
                DialogWindowsManager.setWaitingAndProgressFormPercent(iSPL * 100 / spl_Pts.Count);
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();
            #endregion

            #region 【8】绘制范围线、深泓线、滩脊线，及其纵断面
            //Alignment.CreateOffsetAlignment(oAlignment.Name.ToString() + swath.ToString("0.000"), Id_alig, swath, align_styleId);
            //Alignment.CreateOffsetAlignment(oAlignment.Name.ToString() +"-"+ swath.ToString("0.000"), Id_alig, -swath, align_styleId);

            ObjectId aLineId;
            ObjectId bLineId;
            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();

                int kkk = 0;
                Polyline maxLine = new Polyline();
                foreach (Point2d pt in maxPts2D)
                {
                    maxLine.AddVertexAt(kkk, pt, 0, 0, 0);
                    kkk++;
                }

                kkk = 0;
                Polyline minLine = new Polyline();
                foreach (Point2d pt in minPts2D)
                {
                    minLine.AddVertexAt(kkk, pt, 0, 0, 0);
                    kkk++;
                }

                try
                {
                    acBlkTblRec.AppendEntity(maxLine);
                    m_trans.AddNewlyCreatedDBObject(maxLine, true);
                    acBlkTblRec.AppendEntity(minLine);
                    m_trans.AddNewlyCreatedDBObject(minLine, true);
                    //tempLine.Erase() '从数据库中删除，后面Create路线时有删除选项

                    PolylineOptions plops_max = new PolylineOptions();
                    plops_max.AddCurvesBetweenTangents = false;
                    plops_max.EraseExistingEntities = true;
                    plops_max.PlineId = maxLine.ObjectId;

                    PolylineOptions plops_min = new PolylineOptions();
                    plops_min.AddCurvesBetweenTangents = false;
                    plops_min.EraseExistingEntities = true;
                    plops_min.PlineId = minLine.ObjectId;

                    string info = "(间距" + gap.ToString("0m") + "-范围±" + swath.ToString("0.000)");
                    if (rdi_depth.Checked == false)
                    {
                        //深度曲面，maxPt是深泓线，minPt是滩脊线
                        aLineId = Alignment.Create(m_civDoc, plops_max, "深泓线" + info, ObjectId.Null, align_layerId, align_styleId, align_labelId);
                        bLineId = Alignment.Create(m_civDoc, plops_min, "滩脊线" + info, ObjectId.Null, align_layerId, align_styleId, align_labelId);
                        //cadHandler.draw_PolyLine(m_doc, m_db, m_ed, maxPts2D);
                        //cadHandler.draw_PolyLine(m_doc, m_db, m_ed, minPts2D);
                        ObjectId aproId = Profile.CreateFromSurface(aLineId.ToString() + "-surface", aLineId, Id_surf, prof_layerId, prof_styleId, prof_labelId);
                        Profile aprof = commandHandler.GetWriteObject<Profile>(m_db, aproId);
                        ObjectId aLinerPrfoId = ProfileView.Create(aLineId, maxPts3D[0], "深泓线" + info, profview_bandId, profview_styleId);

                        ObjectId bproId = Profile.CreateFromSurface(bLineId.ToString() + "-surface", bLineId, Id_surf, prof_layerId, prof_styleId, prof_labelId);
                        Profile bprof = commandHandler.GetWriteObject<Profile>(m_db, bproId);
                        ObjectId bLinerPrfoId = ProfileView.Create(bLineId, maxPts3D[maxPts3D.Count - 1], "滩脊线" + info, profview_bandId, profview_styleId);
                    }
                    else
                    {
                        //高程曲面，minPt是深泓线，maxPt是滩脊线
                        aLineId = Alignment.Create(m_civDoc, plops_min, "深泓线" + info, ObjectId.Null, align_layerId, align_styleId, align_labelId);
                        bLineId = Alignment.Create(m_civDoc, plops_max, "滩脊线" + info, ObjectId.Null, align_layerId, align_styleId, align_labelId);
                        //cadHandler.draw_PolyLine(m_doc, m_db, m_ed, minPts2D);
                        //cadHandler.draw_PolyLine(m_doc, m_db, m_ed, maxPts2D);
                        ObjectId aproId = Profile.CreateFromSurface(aLineId.ToString() + "-surface", aLineId, Id_surf, prof_layerId, prof_styleId, prof_labelId);
                        Profile aprof = commandHandler.GetWriteObject<Profile>(m_db, aproId);
                        ObjectId aLinerPrfoId = ProfileView.Create(aLineId, maxPts3D[0], "深泓线" + info, profview_bandId, profview_styleId);

                        ObjectId bproId = Profile.CreateFromSurface(bLineId.ToString() + "-surface", bLineId, Id_surf, prof_layerId, prof_styleId, prof_labelId);
                        Profile bprof = commandHandler.GetWriteObject<Profile>(m_db, bproId);
                        ObjectId bLinerPrfoId = ProfileView.Create(bLineId, maxPts3D[maxPts3D.Count - 1], "滩脊线" + info, profview_bandId, profview_styleId);
                    }
                    //tempAlignment = commandHandler.GetOpenObject<Alignment>(m_db, tempAlignmentId);
                }
                catch (System.Exception ex)
                {
                    m_ed.WriteMessage("\nerror during creating alignment: " + ex.Message);
                    if (m_trans == null)
                        m_trans.Abort();
                }
                m_trans.Commit();
                m_trans.Dispose();
            }

            #endregion

            #region 【9】导出dxf，暂无
            //string filePath = Path.GetDirectoryName(m_db.Filename);
            //string filePathName = filePath + "\\" + Path.GetFileNameWithoutExtension(m_db.Filename) + "深泓线(间距" + input_gap.Value.ToString("F2") + " 范围" + input_length.Value.ToString("F2") + ".dxf";

            //if (geomHandler.ExportDXF_single_PLine(thalweg2D, filePathName))
            //{
            //    m_ed.WriteMessage("\n【成功】提取'深泓线'dxf" + filePathName);
            //    Close();
            //    Process.Start(filePath);
            //}
            //else
            //{
            //    Close();
            //}
            #endregion



            m_ed.WriteMessage("\n生成完毕，共生成"+ iSPL.ToString() + "条!");
            Close();
        }//btn_ok_Click





        //按键变化
        private void chk_perpend2side_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_perpend2side.Checked == true)
            {
                lbl_hint1.Visible = true;
                lbl_hint2.Visible = true;
                grp_stations.Visible = true;
                grp_sidelines.Visible = true;
                this.MinimumSize = new System.Drawing.Size(730, 350);
                this.Size = new System.Drawing.Size(730, 350);
                this.Refresh();
            }
                
            else
            {
                lbl_hint1.Visible = false;
                lbl_hint2.Visible = false;
                grp_stations.Visible = false;
                grp_sidelines.Visible = false;
                this.MinimumSize = new System.Drawing.Size(370, 350);
                this.Size = new System.Drawing.Size(370, 350);
                this.Refresh();
            }
                
        }

        private void chk_containKPt_CheckedChanged(object sender, EventArgs e)
        {
            //if (chk_containKPt.Checked == true)
            //{
            //    rdo_half.Visible = true;
            //    rdo_perpend.Visible = true;
            //}
            //else
            //{
            //    rdo_half.Visible = false;
            //    rdo_perpend.Visible = false;
            //}
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'深泓线'操作");
        }

        private void cmbox_alignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(m_db, alignmentIdsList[cbx_align.SelectedIndex]);

            SettingsAlignment alignmentSettings = m_civDoc.Settings.GetSettings<SettingsAlignment>();
            //label4.Text = "总长："+ oAlignment.Length.ToString("0.000") + alignmentSettings.Station.Unit.Value.ToString();

            num_startStation.Minimum = Convert.ToDecimal(oAlignment.StartingStation);
            num_endStation.Minimum = Convert.ToDecimal(oAlignment.StartingStation);
            num_startStation.Maximum = Convert.ToDecimal(oAlignment.EndingStation);
            num_endStation.Maximum = Convert.ToDecimal(oAlignment.EndingStation);
            num_gap.Maximum = Convert.ToDecimal(oAlignment.Length);

            num_startStation.Value = Convert.ToDecimal(oAlignment.StartingStation);
            num_endStation.Value = Convert.ToDecimal(oAlignment.EndingStation);
        }

        private void cbx_align_Lef_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chk_leftAlign_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_leftAlign.Checked == true)
                cbx_align_Lef.Visible = true;
            else
                cbx_align_Lef.Visible = false;
        }

        private void chk_rightAlign_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_rightAlign.Checked == true)
                cbx_align_Right.Visible = true;
            else
                cbx_align_Right.Visible = false;
        }

        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
