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
    public partial class shiw_gen_spLines : Form
    {
        List<ObjectId> alignmentIdsList = new List<ObjectId>();
        CivilDocument m_civDoc;
        Document m_doc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_spLines()
        {
            InitializeComponent();
        }// shiw_gen_spLines()

        public shiw_gen_spLines(Database db, Document doc, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_gen_spLines>", "Warning", 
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

            alignmentIdsList.Clear();

            label4.ResetText();
            unit_endStation.ResetText();
            unit_startStation.ResetText();
        }//shiw_gen_spLines(db,dic,ed)

        private void shiw_gen_spLines_Load(object sender, EventArgs e)
        {
            //rdo_half.Visible = false;
            //rdo_perpend.Visible = false;
            grp_sidelines.Visible = false;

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

            if (chk_perpend2side.Checked == true)
            {
                grp_sidelines.Visible = true;
            }

            else
            {
                grp_sidelines.Visible = false;
            }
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

            #region 【6】转为采样线
            //cadHandler.create_new_layer(m_db, m_ed, "shiw采样线", 3);//绿色
            ObjectId mesureLineGroupId = cadHandler.gen_sapLineGroup(m_db, m_ed, Id_alig, oAlign.Name + "采样线" + DateTime.Now.ToString("yyyyMMddHHmmss"));
            ObjectId mesureLineStyleId = cadHandler.gen_sapLineStyle(m_db, m_civDoc, oAlign.Id, "shiw采样线", 1);//蓝色

            int iSPL = 0;
            foreach (Point2dCollection pts in spl_Pts)
            {
                try
                {
                    ObjectId id = SampleLine.Create(oAlign.Name +"-"+ splSations[iSPL].RawStation.ToString("0.000"), 
                        mesureLineGroupId, pts);

                    //cadHandler.gen_TextZ( m_db, m_doc, new Point3d(pts[0].X, pts[0].Y,0), "0", 3);
                }
                catch 
                {
                    //m_ed.WriteMessage("\n未能生成采样线，坐标：" + pts);
                }
                iSPL = iSPL + 1;
            }
            #endregion
            m_ed.WriteMessage("\n生成完毕，共生成"+ iSPL.ToString() + "条!");
            Close();
        }//btn_ok_Click





        //按键变化
        private void chk_perpend2side_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_perpend2side.Checked == true)
            {
                grp_sidelines.Visible = true;
            }
                
            else
            {
                grp_sidelines.Visible = false;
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
            m_ed.WriteMessage("已退出'自定义采样线编组'操作");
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



    }
}
