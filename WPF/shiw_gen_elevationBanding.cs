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
using Autodesk.Civil;
using civSurface = Autodesk.Civil.DatabaseServices.Surface;
using winFrom = System.Windows.Forms;

namespace shiw_C3D.WPF
{
    public partial class shiw_gen_elevationBanding : Form
    {
        List<ObjectId> surfaceIdsList = new List<ObjectId>();
        SurfaceAnalysisElevationData[] initialData = null;
        SurfaceAnalysisElevationData[] currentData = null;

        CivilDocument m_civDoc;
        Document m_doc;
        Database m_db;
        Editor m_ed;

        #region 初始化区
        public shiw_gen_elevationBanding()
        {
            InitializeComponent();
        }// shiw_exportAverageSurface()

        public shiw_gen_elevationBanding(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_elevationBanding>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            lbl_info.ResetText();
            cmbox_surface.Items.Clear();
            surfaceIdsList.Clear();
        }//shiw_exportAverageSurface(db,dic,ed)

        private void shiw_elevation_Load(object sender, EventArgs e)
        {
            ObjectIdCollection oSurfaceIds = m_civDoc.GetSurfaceIds();
            foreach (ObjectId oSurfaceId in oSurfaceIds)
            {
                civSurface oSurface = commandHandler.GetOpenObject<civSurface>(m_db, oSurfaceId);
                //if (oSurface is TinSurface)
                //{
                    cmbox_surface.Items.Add(oSurface.Name);
                    surfaceIdsList.Add(oSurfaceId);
                //}

            }
            if (surfaceIdsList.Count > 0)
            {
                cmbox_surface.SelectedIndex = 0;
            }
            cbx_changeScheme.SelectedIndex = 0;
            cbx_rangeType.SelectedIndex = 0;
        }//shiw_reservoir_Load

        #endregion


        #region 用户定义区→最终都找user-defined-color去修改颜色

        //用户定义--曲面选择变化
        private void cmbox_surface_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_eleOn.ResetText();


            //判断surface的高程是否打开
            if (surfaceIdsList.Count == 0) return;

            ObjectId currentSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            civSurface oSurface = commandHandler.GetOpenObject<civSurface>(m_db, currentSurfaceId);
            SurfaceStyle oStyle = commandHandler.GetOpenObject<SurfaceStyle>(m_db, oSurface.StyleId);
            if (oStyle.GetDisplayStylePlan(SurfaceDisplayStyleType.Elevations).Visible == false)
                lbl_eleOn.Text = "该曲面样式中的“高程”显示未打开";

            //获取曲面的初始颜色，并设置为全局变量
            color_initial();

            //调整期望色带到0，初始值
            cbx_changeScheme.SelectedIndex = 0;
            user_defined_color();

            //regen_UIflp_color(initialData);
        }

        //用户定义--期望色带变化
        private void cbx_changeScheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_changeScheme.SelectedIndex == 0)
            {
                cbx_rangeType.Visible = false;
                label5.Visible = false;
                grp_lvl.Visible = false;
            }
            if (cbx_changeScheme.SelectedIndex == 3)
            {
                cbx_rangeType.Visible = false;
                label5.Visible = false;
                grp_lvl.Visible = true;
            }
            else
            {
                cbx_rangeType.Visible = true;
                label5.Visible = true;
                grp_lvl.Visible = false;
            }


            //触发改色函数
            user_defined_color();
        }

        //用户定义--色带范围变化
        private void cbx_rangeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_rangeType.SelectedIndex == 0)
            {
                num_steps.Visible = false;
                num_invl.Visible = false;
                label3.Visible = false;
                label1.Visible = false;
            }
            else if (cbx_rangeType.SelectedIndex == 1)
            {
                num_steps.Visible = true;
                num_invl.Visible = false;
                label3.Visible = true;
                label1.Visible = false;
            }
            else if (cbx_rangeType.SelectedIndex == 2)
            {
                num_steps.Visible = false;
                num_invl.Visible = true;
                label3.Visible = false;
                label1.Visible = true;
            }

            //触发改色函数
            user_defined_color();
        }
        
        //用户定义--间隔变化
        private void num_gaps_ValueChanged(object sender, EventArgs e)
        {
            user_defined_color();
        }
        
        //用户定义--高程变化
        private void num_invl_ValueChanged(object sender, EventArgs e)
        {
            user_defined_color();
        }

        #endregion


        #region 按钮区

        //退出
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            //【1】检查
            if (cmbox_surface.Items.Count == 0)
            {
                Close();
                return;
            }

            //【2】啥都改变，退回初始颜色
            //ObjectId currentSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            //commandHandler.setSurfaceElevation(m_doc, m_db, currentSurfaceId, initialData);

            //【3】关闭
            Close();
            m_ed.WriteMessage("已退出'曲面高程颜色修改'操作");
        }

        //改色Button
        private void btn_ok_Click(object sender, EventArgs e)
        {
            ////【1】检查
            //if (cmbox_surface.Items.Count == 0)
            //{
            //    DialogResult result = MessageBox.Show("缺少必要的 曲面\n请重新选择!", "Warning",
            //                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    Close();
            //    return;
            //}

            ////【2】设置颜色
            //ObjectId currentSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            //setScheme(m_db, currentSurfaceId, currentData);


            //【3】完成
            //string info = "\n修改完成，请查看曲面~";
            //m_ed.WriteMessage(info);
            //Close();
        }//btn_ok_Click

        //当前颜色取反button
        private void btn_reverse_Click(object sender, EventArgs e)
        {
            //取反
            currentData = color_inverse(currentData);
            
            //改变界面上的颜色
            regen_UIflp_color(currentData);

            //直接改变曲面颜色
            ObjectId currentSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            cadHandler.setSurfaceElevation(m_doc, m_db, currentSurfaceId, currentData);
        }


        //打开lvl文件 button
        private void btn_open_lvl_Click(object sender, EventArgs e)
        {

            var openFileDialog = new Microsoft.Win32.OpenFileDialog()
            {
                Filter = "色谱文件|*.lvl;*.txt"
            };
            var result = openFileDialog.ShowDialog();
            if (result == true)
            {
                lvl_path.Text = openFileDialog.FileName;
            }

            user_defined_color();
        }//btn_open_lvl_Click
        #endregion



        //执行颜色修改--总入口
        private void user_defined_color()
        {
            if (surfaceIdsList.Count == 0)
            {
                return;
            }

            ObjectId currentSurfaceId = surfaceIdsList[cmbox_surface.SelectedIndex];
            civSurface oSurface = commandHandler.GetOpenObject<civSurface>(m_db, currentSurfaceId);
            int nSeg = Convert.ToInt32(num_steps.Value);
            double dEle = Convert.ToDouble(num_invl.Value);


            //【1】计算分段
            List<Point2d> newArrangement = new List<Point2d>();
            if (cbx_rangeType.SelectedIndex == 0)
            {
                newArrangement = reArrange_copy(oSurface);
            }
            else if (cbx_rangeType.SelectedIndex == 1)
            {
                newArrangement = reArrange_by_steps(oSurface, nSeg);
            }
            else if (cbx_rangeType.SelectedIndex == 2)
            {
                newArrangement = reArrange_by_elevations(oSurface, dEle);
            }
            //listView_regen(newArrangement);


            //【2】调整颜色
            if (cbx_changeScheme.SelectedIndex == 0)
            {
                //初始颜色
                currentData = initialData;
            }
            else if (cbx_changeScheme.SelectedIndex == 1)
            {
                //surfer颜色
                currentData = color_surfer_ele(newArrangement);
            }
            else if (cbx_changeScheme.SelectedIndex == 2)
            {
                //渐变 红到蓝
                Color startColor = Color.FromRgb(255, 0, 0);
                Color endColor = Color.FromRgb(0, 0, 255);

                currentData = color_to_arrangement(newArrangement, startColor, endColor);
            }
            else if (cbx_changeScheme.SelectedIndex == 3)
            {
                //lvl自定义
                currentData = IOHandler.read_surfer_lvl(lvl_path.Text);
            }


            //改变界面上的颜色
            regen_UIflp_color(currentData);

            //直接改变曲面颜色
            cadHandler.setSurfaceElevation(m_doc, m_db, currentSurfaceId, currentData);

        }//user_defined_color



        #region 高程分布算法
        //算法-按原始的分段
        public List<Point2d> reArrange_copy(civSurface surface)
        {
            List<Point2d> newlist = new List<Point2d>();

            //计算所有的高程点
            for (int i = 0; i < initialData.Length; i++)
            {
                newlist.Add(new Point2d(initialData[i].MinimumElevation, initialData[i].MaximumElevation));
            }


            return newlist;
        }

        //算法-按步长分段
        public static List<Point2d> reArrange_by_steps(civSurface surface, int steps)
        {
            // 计算增量
            double ele_minEle = surface.GetGeneralProperties().MinimumElevation;
            double ele_maxEle = surface.GetGeneralProperties().MaximumElevation;
            double ele_incr = (ele_maxEle - ele_minEle) / steps;

            List<double> newArr = new List<double>();

            //计算所有的高程点
            for (int i = 0; i < steps; i++)
            {
                newArr.Add(ele_minEle + (ele_incr * i));
            }


            //组合成新的数组
            List<Point2d> newList = new List<Point2d>();
            for (int i = 0; i < newArr.Count - 1; i = i + 1)
            {
                newList.Add(new Point2d(newArr[i], newArr[i + 1]));
            }

            return newList;
        }


        //算法-按高程分段
        public List<Point2d> reArrange_by_elevations(civSurface surface, double dEle)
        {
            // 计算增量
            double ele_minEle = surface.GetGeneralProperties().MinimumElevation;
            double ele_maxEle = surface.GetGeneralProperties().MaximumElevation;

            //计算新的数列
            List<double> newArr = new List<double>();
            double insertEle = ele_minEle;
            while (insertEle < ele_maxEle && Math.Abs(insertEle - ele_maxEle) > 1e-5) //大于最大值时退出
            {
                newArr.Add(insertEle);
                insertEle = insertEle + dEle;
            }
            newArr.Add(ele_maxEle);//添加最大值


            //插入0m高程点
            for (int i = 0; i < newArr.Count - 1; i = i + 1)
            {
                if (newArr[i] * newArr[i + 1] < 0)
                {
                    newArr.Insert(i + 1, 0.0);
                    break;
                }
            }

            //组合成新的数组
            List<Point2d> newList = new List<Point2d>();
            for (int i = 0; i < newArr.Count - 1; i = i + 1)
            {
                newList.Add(new Point2d(newArr[i], newArr[i+1]));
            }

            return newList;
        }

        #endregion



        #region 颜色对应
        //计算颜色分布-获取当前的颜色
        private SurfaceAnalysisElevationData[] color_initial()
        {
            //曲面
            ObjectId id = surfaceIdsList[cmbox_surface.SelectedIndex];
            civSurface oSurface = commandHandler.GetOpenObject<civSurface>(m_db, id);

            //显示极值
            GeneralSurfaceProperties surfaceProper = oSurface.GetGeneralProperties();
            double max = surfaceProper.MaximumElevation;
            double min = surfaceProper.MinimumElevation;
            lbl_max.Text = max.ToString("0.000") + "m";
            lbl_min.Text = min.ToString("0.000") + "m";
            num_invl.Maximum = Convert.ToDecimal(max);
            num_invl.Minimum = Convert.ToDecimal(min);

            //确定样式里的 高程显示样式打开，否则提示
            ObjectId surfId = oSurface.StyleId;
            SurfaceStyle surStyle = commandHandler.GetOpenObject<SurfaceStyle>(m_db, surfId);
            SurfaceElevationStyle ee = surStyle.ElevationStyle;

            //获取颜色scheme
            initialData = oSurface.Analysis.GetElevationData();

            return initialData;
        }

        //计算颜色分布-颜色反转
        private SurfaceAnalysisElevationData[] color_inverse(SurfaceAnalysisElevationData[] analysisData)
        {
            int n = analysisData.Length;
            SurfaceAnalysisElevationData[] newScheme = new SurfaceAnalysisElevationData[n];

            for (int i = 0; i < n; i = i + 1)
            {
                newScheme[i] = new SurfaceAnalysisElevationData(analysisData[i].MinimumElevation,
                                                                analysisData[i].MaximumElevation,
                                                                analysisData[i].Scheme);
                newScheme[i].Scheme = analysisData[n - 1 - i].Scheme;
            }
            return newScheme;
        }

        //计算颜色分布-surf高程颜色
        private SurfaceAnalysisElevationData[] color_surfer_ele(List<Point2d> newArr)
        {
            //新建色带
            int n = newArr.Count;
            SurfaceAnalysisElevationData[] newScheme = new SurfaceAnalysisElevationData[n];

            //分别确定正和负的个数
            int n_postive = 0;
            int n_negative = 0;
            for (int i = 0; i < n; i = i + 1)
            {
                if (newArr[i].X <= 0.0 && newArr[i].Y <= 0.0)
                {
                    n_negative = n_negative + 1;
                }
            }
            n_postive = n - n_negative;


            //色彩投影
            int surferBlue = 0;
            int surferRed0 = 0;
            int surferRed1 = 0;
            int surferRed2 = 0;
            int surferBlue2 = 155;
            int k = 0;

            for (int i = 0; i < n_negative; i = i + 1)
            {
                newScheme[i] = new SurfaceAnalysisElevationData(newArr[k].X, 
                                                                newArr[k].Y,
                                    Autodesk.AutoCAD.Colors.Color.FromRgb((byte)surferBlue, (byte)surferBlue, (byte)surferBlue2));
                try
                {
                    surferBlue = surferBlue + 256 / (n_negative);
                    surferBlue2 = surferBlue2 + 155 / (n_postive);
                }
                catch { }

                if (surferBlue > 255) surferBlue = 255;
                if (surferBlue2 > 255) surferBlue2 = 255;
                k = k + 1;
            }

            surferRed0 = 255;
            surferRed1 = 223;
            surferRed2 = 202;
            for (int i = n_negative; i < n; i = i + 1)
            {
                newScheme[i] = new SurfaceAnalysisElevationData(newArr[k].X,
                                                newArr[k].Y,
                    Autodesk.AutoCAD.Colors.Color.FromRgb((byte)surferRed0, (byte)surferRed1, (byte)surferRed2));
                try
                {
                    surferRed0 = surferRed0 - 50 / (n_negative);
                    surferRed1 = surferRed1 - 223 / (n_postive);
                    surferRed2 = surferRed2 - 202 / (n_postive);
                }
                catch { }

                if (surferRed0 < 0) surferRed0 = 0;
                if (surferRed1 < 0) surferRed1 = 0;
                if (surferRed2 < 0) surferRed2 = 0;
                k = k + 1;
            }

            return newScheme;
        }

        //计算颜色分布-把颜色分布到高程段上
        private SurfaceAnalysisElevationData[] color_to_arrangement(List<Point2d> newArr, Color a, Color b)
        {
            //颜色转rgb
            Color aa, bb;
            if (a.ColorMethod == ColorMethod.ByAci)
                aa = commandHandler.Aci2RGB_CAD(a);
            else
                aa = a;

            if (a.ColorMethod == ColorMethod.ByAci)
                bb = commandHandler.Aci2RGB_CAD(b);
            else
                bb = b;

            //颜色增量
            int nStep = newArr.Count;
            if (nStep == 0) return null;

            int incr_r = (bb.Red - aa.Red) / nStep;
            int incr_g = (bb.Green - aa.Green) / nStep;
            int incr_b = (bb.Blue - aa.Blue) / nStep;

            //计算新的颜色带
            SurfaceAnalysisElevationData[] newData = new SurfaceAnalysisElevationData[nStep];
            for (int i = 0; i < nStep; i++)
            {
                int newR = aa.Red + (i * incr_r);
                int newG = aa.Green + (i * incr_g);
                int newB = aa.Blue + (i * incr_b);

                if (newR < 0) newR = 0;
                if (newR > 255) newR = 255;
                if (newG < 0) newG = 0;
                if (newG > 255) newG = 255;
                if (newB < 0) newB = 0;
                if (newB > 255) newB = 255;

                newData[i] = new SurfaceAnalysisElevationData(newArr[i].X, newArr[i].Y,
                                                              Color.FromRgb(Convert.ToByte(newR), Convert.ToByte(newG), Convert.ToByte(newB)));
            }

            return newData;
        }
        #endregion



        //更新listview
        private void listView_regen(List<Point2d> newArr)
        {
            int i = 0;
            foreach (Point2d seg in newArr)
            {
                i = i + 1;
                ListViewItem lvi = new ListViewItem();
                //lvi.Text = newArr.Count.ToString();

                lvi.SubItems.Add(i.ToString("0"));
                lvi.SubItems.Add(seg.X.ToString("0.000"));
                lvi.SubItems.Add(seg.Y.ToString("0.000"));
            }

        }


        //执行颜色修改-用户界面colorBar
        private void regen_UIflp_color(SurfaceAnalysisElevationData[] data)
        {
            //删除所有的子控件
            flp_color.Controls.Clear();
            flp_color.FlowDirection = winFrom.FlowDirection.LeftToRight;

            //计算新label的数量和宽度
            if (data == null) return;

            int ndata = data.Length;
            if (ndata == 0)
            {
                //groupBox1.Visible = false;
                //lbl_info.Text = "所选曲面未做高程分析，请移步 曲面→高程分析 线完成相关操作!";
                return;
            }
            else
            {
                groupBox1.Visible = true;
                lbl_info.ResetText();
            }
            int lbl_width = Convert.ToInt32(flp_color.Width / ndata);

            //塞入flp，并且给颜色
            foreach (SurfaceAnalysisElevationData d in data)
            {
                //当前颜色转化为windows颜色，以给label赋值
                System.Drawing.Color c = new System.Drawing.Color();
                if (d.Scheme.ColorMethod == ColorMethod.ByAci)
                {
                    c = commandHandler.Aci2RGB_win(d.Scheme);
                }
                else if (d.Scheme.ColorMethod == ColorMethod.ByColor)
                {
                    c = System.Drawing.Color.FromArgb(d.Scheme.Red, d.Scheme.Green, d.Scheme.Blue);
                }

                //生成新的label，并且给与新的属性
                winFrom.Label newlabel = new winFrom.Label();
                newlabel.Padding = new Padding(0, 0, 0, 0);
                newlabel.Margin = new Padding(0, 0, 0, 0);
                newlabel.Width = lbl_width;
                newlabel.Height = flp_color.Height;
                newlabel.BackColor = c;

                //塞入flp
                flp_color.Controls.Add(newlabel);
                //m_ed.WriteMessage("\n" + d.Scheme.ToString());
                //m_ed.WriteMessage("\n" + newlabel.BackColor.ToString() );
            }

        }






    }

}
