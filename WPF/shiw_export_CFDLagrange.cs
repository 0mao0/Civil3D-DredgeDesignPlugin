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
using System.Linq;
using System.Text.RegularExpressions;

namespace shiw_C3D.WPF
{
    public partial class shiw_export_CFDLagrange : Form
    {

        Document m_doc;
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        Polyline userPl;
        int FPS = 30; //C4D刷新频率，即每秒多少帧
        string surfaceName = "TerrainSurface"; // 利用C3D生成曲面的名称，固定
        string cfdSurfaceName = "cfdSurface"; // 利用C3D生成曲面的名称，固定

        public shiw_export_CFDLagrange()
        {
            InitializeComponent();
        }// shiw_add_matList()

        public shiw_export_CFDLagrange(Document doc, Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_AddMatList>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_doc = doc;
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;

            userPl = null;
            UIprecision.Maximum = 8;
            UIprecision.Value = 2;
            cbx_layer.SelectedItem = 0;

            //判断曲面是否存在
            if (!cadHandler.surfaceExisted(m_db, m_civDoc, surfaceName))
            {
                //不存在，需要新建曲面
                btn_createSurface.Visible = true;
                groupBox1.Enabled = false;
                groupBox1.Visible = false;
                //this.Size.Height = 154;
                //this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            }
            else
            {//存在，界面
                btn_createSurface.Visible = false;
                btn_open_CPlan.Visible = false;
                groupBox1.Enabled = true;
                //this.Size = new System.Drawing.Size(826, 480);
                //this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;

                ObjectId tinSurfaceId = cadHandler.gen_surface(m_db, m_civDoc, surfaceName);
                TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);
                csv_path.Text = oSurface.Description;
            }


        }//shiw_add_matList(Database db, CivilDocument civDoc)





        //选择文件夹按钮
        private void btn_open_CPlan_Click(object sender, EventArgs e)
        {
            //打开文件夹
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择 欧拉场txt 所在文件夹路径";
            dialog.SelectedPath = Path.GetDirectoryName(m_db.Filename);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                csv_path.Text = dialog.SelectedPath;
            }
            else
                return;

            if (!string.IsNullOrEmpty(csv_path.Text))  getInfo_from_Files(csv_path.Text);         
        }
        
        //文件名变化参数，用于手动修改或者非click改变
        private void csv_path_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(csv_path.Text)) getInfo_from_Files(csv_path.Text);
        }

        //读取文件夹里的相关信息
        private bool getInfo_from_Files(string path)
        {
            //判断文件夹内的dat个数、层数
            DirectoryInfo root = new DirectoryInfo(path);

            var allfiles = commandHandler.GetFilesToProcess(csv_path.Text, new[] { ".dat" });
            int nFiles = allfiles.Count();
            if (nFiles <= 1)
            {
                DialogResult result0 = MessageBox.Show("文件夹内dat数量小于1个，无法插值转换，请检查!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            List<int> timeList = new List<int>();
            List<int> layerList = new List<int>();
            foreach (FileInfo f in root.GetFiles("*.dat"))
            {
                string[] namelist = f.Name.Split(new char[2] { 'A', '.' });
                int iTime = Convert.ToInt32(namelist[1]);
                timeList.Add(iTime);
                int iLayer = Convert.ToInt32(namelist[2]);
                layerList.Add(iLayer);
            }



            label11.Text = "总文件数："+ nFiles.ToString() + "个";
            label11.ForeColor = System.Drawing.Color.Blue;//蓝色


            cbx_layer.Items.Clear();
            HashSet<int> cLayerList = new HashSet<int>(layerList);
            foreach (int a in cLayerList)
            {
                cbx_layer.Items.Add(a);
            }

            if (cbx_layer.Items.Count > 0)
                cbx_layer.SelectedIndex = 0;

            return true;
        }

        //层数变化的时候，给出原始文件的统计时间
        private void cbx_layer_SelectedIndexChanged(object sender, EventArgs e)
        {
            getUserFiles(csv_path.Text, Convert.ToInt32(cbx_layer.Text));
        }



        //生成曲面按钮
        private void btn_createSurface_Click(object sender, EventArgs e)
        {
            DateTime t0_cal = DateTime.Now;
            //csv_path.Text = "E:\\shiw_CFD\\errorData-ntsd-current-1h";

            //【1】有效路径
            if (!Directory.Exists(csv_path.Text))
            {
                DialogResult result = MessageBox.Show("请重新选择有效路径!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //【2】有效文件数量
            //DirectoryInfo root = new DirectoryInfo(csv_path.Text);

            var allfiles = commandHandler.GetFilesToProcess(csv_path.Text, new[] { ".dat"});
            int nFiles = allfiles.Count();
            if (nFiles <= 0)
            {
                DialogResult result = MessageBox.Show("文件夹内无有效的dat文件!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //【3】文件排序，得到文件列表fileList<string>，取第一个文件绘制
            //FileInfo f0 = root.GetFiles()[0];


            //【4】读取数据
            Point3dCollection xyz_info = IOHandler.read_CFD_XYZData(allfiles.ElementAt(0));

            List<shiwCFDPt> staCFDrst = new List<shiwCFDPt>();
            staCFDrst = IOHandler.read_CFD_Euler_Data(allfiles.ElementAt(0));

            //【5】绘图
            TinSurface oSurface = null;
            using (Transaction ts = m_db.TransactionManager.StartTransaction())
            {
                try
                {
                    //创建曲面
                    ObjectId tinSurfaceId = TinSurface.Create(m_db, surfaceName);

                    //增加点
                    oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);
                    oSurface.AddVertices(xyz_info);

                    //曲面样式
                    oSurface.StyleId = m_civDoc.Styles.SurfaceStyles["Contours and Triangles"];

                    m_ed.WriteMessage("\n成功生成曲面: {0} \n {1}\n", tinSurfaceId.ToString(), m_db.Filename);
                }
                catch (System.Exception ex)
                {
                    m_ed.WriteMessage("生成失败: {0}\n", ex.Message);
                }
                ts.Commit();
                ts.Dispose();
            }

            //缩放
            if(oSurface != null)
            {
                geomHandler.Draw_zoom(m_doc, m_db, oSurface.Bounds.Value.MinPoint, oSurface.Bounds.Value.MaxPoint);
                oSurface.Description = csv_path.Text;//附着路径，用于下一次读取
            }


            DateTime t5_cal = DateTime.Now;
            m_ed.WriteMessage("曲面耗时：" + (t5_cal - t0_cal).ToString() +"秒\n");
            Close();
            Dispose();
        }




        //框选按钮
        private void button1_Click(object sender, EventArgs e)
        {
            frame_stats.ResetText();

            PromptSelectionOptions frameSelection = new PromptSelectionOptions();
            frameSelection.AllowDuplicates = false;
            frameSelection.AllowSubSelections = false;
            frameSelection.MessageForAdding = "选择外轮廓";
            frameSelection.MessageForRemoval = "删除外轮廓";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<and"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    new TypedValue((int)DxfCode.Operator, "and>")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult frameSelectionRst = m_ed.GetSelection(frameSelection, filterType);
            if (frameSelectionRst.Status != PromptStatus.OK) return;

            //所有断面图view的边框情况
            int nFrames = frameSelectionRst.Value.GetObjectIds().Count();
            if (nFrames > 0)
            {
                userPl = commandHandler.GetOpenObject<Polyline>(m_db, frameSelectionRst.Value.GetObjectIds()[0]);

                Point3d max = userPl.Bounds.Value.MaxPoint;
                Point3d min = userPl.Bounds.Value.MinPoint;
                frame_stats.Text = "宽度：" + Math.Abs(max.X - min.X).ToString("0.0") + ";高度：" + Math.Abs(max.Y - min.Y).ToString("0.0"); 
            }
        }//btn_ok_Click


        //打点测试
        private void btn_test_Click(object sender, EventArgs e)
        {
            cadHandler.delete_layer_withAllObjects(m_db, m_ed, "拉格朗日质子");
            this.Hide();

            #region [1]设定范围
            if (userPl == null)
            {
                MessageBox.Show("缺少必要的边框\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            //[1-1]获取曲面，用于判断点是否在曲面内
            ObjectId tinSurfaceId = cadHandler.gen_surface(m_db, m_civDoc, surfaceName);
            TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);

            //[1-2]根据用户提供的边框和间距，计算所有的点
            List<shiwCFDPt> lagrangePts_test = new List<shiwCFDPt>();

            Point3d minP = userPl.Bounds.Value.MinPoint;
            Point3d maxP = userPl.Bounds.Value.MaxPoint;
            double H = Math.Abs(maxP.Y - minP.Y);
            double L = Math.Abs(maxP.X - minP.X);
            double intvl = Convert.ToDouble(transition_len.Value);

            double nH = Math.Ceiling(H / intvl);
            double nL = Math.Ceiling(L / intvl);
            double p2d_x = 0.0;
            double p2d_y = 0.0;

            cadHandler.create_new_layer(m_db, m_ed, "拉格朗日质子", 3);
            int lagPtsOnC3d = 0;
            for (int j = 0; j < nH; j = j + 1)
            {
                for (int k = 0; k < nL; k = k + 1)
                {
                    p2d_x = minP.X + intvl * k;
                    p2d_y = minP.Y + intvl * j;
                    try
                    {
                        //判断是否在曲面内
                        double ptInsideTheSurface = oSurface.FindElevationAtXY(p2d_x, p2d_y);
                        //lagrangePts.Add(new Point3d(p2d_x, p2d_y,0.0));

                        //添加到质子集
                        lagrangePts_test.Add(new shiwCFDPt(p2d_x, p2d_y, 0.0, 0.0, j, k));

                        //绘制到C3D中
                        cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, 0.0), "拉格朗日质子", 3, lagPtsOnC3d.ToString());

                        //有效点级数
                        lagPtsOnC3d++;
                    }
                    catch
                    {
                    }
                }
            }
            if (lagrangePts_test.Count == 0)
            {
                MessageBox.Show("框选处无有效点，退出\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            #endregion
            m_ed.WriteMessage("\n 测试完毕：框选范围有效点数目：" + lagrangePts_test.Count.ToString() + "\n");

            this.Show();

        }


        //最终计算
        private void btn_ok_Click(object sender, EventArgs e)
        {
            
            this.Hide();
            DateTime t0 = DateTime.Now;

            #region[0]文件路径有效性确定
            //【2-1】有效路径
            if (!Directory.Exists(csv_path.Text))
            {
                DialogResult result0 = MessageBox.Show("无效文件夹路径，请重新选择!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            DirectoryInfo root = new DirectoryInfo(csv_path.Text);
            DirectoryInfo projectDir = root.Parent; //上一级目录
            if (projectDir.Parent == null)
            {
                MessageBox.Show("少一层文件夹，欧拉场文件夹 应位于 项目文件夹下，请修改!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }
            #endregion

            //先清空Temp文件夹里多余的tmp文件 pnt dat tri*.tmp
            commandHandler.deleteCivil3DtmpFile();

            #region [1]原始文件有效性、排序、定位
            var allfiles = commandHandler.GetFilesToProcess(csv_path.Text, new[] { ".dat" });
            int nFiles = allfiles.Count();// root.GetFiles("*.dat").Count();
            if (nFiles <= 1)
            {
                DialogResult result0 = MessageBox.Show("文件夹内dat数量小于1个，无法插值转换，请检查!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            int user_Layer = Convert.ToInt32(cbx_layer.Text);//用户层数
            List<string> userFileList = new List<string>();//文件列表
            userFileList = getUserFiles(csv_path.Text, user_Layer);

            if (userFileList.Count <= 1)
            {
                DialogResult result0 = MessageBox.Show("对应层数的欧拉dat数量小于1个，无法插值转换，请检查!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }


            foreach (string file in userFileList)
            {
                m_ed.WriteMessage("\n" + file);
            }

            #endregion
            m_ed.WriteMessage("\n（1/6）完成 指定原始文件筛选排序工作！\n");
            System.Windows.Forms.Application.DoEvents();

            #region [2]设定范围
            cadHandler.delete_layer_withAllObjects(m_db, m_ed, "拉格朗日质子");
            if (userPl == null)
            {
                MessageBox.Show("缺少必要的边框\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            //[1-1]获取曲面，用于判断点是否在曲面内
            ObjectId tinSurfaceId = cadHandler.gen_surface(m_db, m_civDoc, surfaceName);
            TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(m_db, tinSurfaceId);

            //[1-2]根据用户提供的边框和间距，计算所有的点
            List<shiwCFDPt> lagrangePts = new List<shiwCFDPt>();
            //Point3dCollection lagrangePts = new Point3dCollection();

            Point3d minP = userPl.Bounds.Value.MinPoint;
            Point3d maxP = userPl.Bounds.Value.MaxPoint;
            double H = Math.Abs(maxP.Y - minP.Y);
            double L = Math.Abs(maxP.X - minP.X);
            double intvl = Convert.ToDouble(transition_len.Value);

            double nH = Math.Ceiling(H / intvl);
            double nL = Math.Ceiling(L / intvl);
            double p2d_x = 0.0;
            double p2d_y = 0.0;

            cadHandler.create_new_layer(m_db, m_ed, "拉格朗日质子", 3);
            int lagPtsOnC3d = 0;
            for (int j = 0; j < nH; j = j + 1)
            {
                for (int k = 0; k < nL; k = k + 1)
                {
                    p2d_x = minP.X + intvl * k;
                    p2d_y = minP.Y + intvl * j;
                    try
                    {
                        //判断是否在曲面内
                        double ptInsideTheSurface = oSurface.FindElevationAtXY(p2d_x, p2d_y);
                        //lagrangePts.Add(new Point3d(p2d_x, p2d_y,0.0));

                        //添加到质子集
                        lagrangePts.Add(new shiwCFDPt(p2d_x, p2d_y, 0.0, 0.0, j, k));

                        //绘制到C3D中
                        cadHandler.gen_Text(m_db, m_doc, new Point3d(p2d_x, p2d_y, 0.0), "拉格朗日质子", 3, lagPtsOnC3d.ToString());

                        //有效点级数
                        lagPtsOnC3d++;
                    }
                    catch
                    {
                    }
                }
            }
            if(lagrangePts.Count == 0)
            {
                MessageBox.Show("框选处无有效点，退出\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }
            
            #endregion
            m_ed.WriteMessage("\n（2/6）完成 指定质子工作，框选范围有效点数目："+ lagrangePts.Count.ToString()+"\n");
   


            #region【核心参数】：时间缩放，确认每两个文件之间的插值次数nt
            int nlayerFiles = userFileList.Count;//文件数  

            double files_intverval = Convert.ToDouble(UIfileGapTime.Value) * 60.0; //原始文件的时间间距，n分钟 = n*60s
            int expt_time = Convert.ToInt32(UIexpt_time.Value); //输出时长，界面取值


            int nFrame = FPS * expt_time; //总帧数 = 总输出文件数, 如900帧
            int file_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1)); //每两个文件之间的帧数量
            //if(file_interval < 10) UIfileGapTime.Minimum = file_interval;
            

            int precision = Convert.ToInt32(UIprecision.Value);//中间分为两段，即加（2-1=1）个点

            double frame_interval = (nFrame / (nlayerFiles - 1)/precision); //每两个点之间的帧数量
            if (frame_interval < 1)
            {
                MessageBox.Show("经计算，帧间距过小\n请增大动画时间，或减小插值精度!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            if (Math.Abs(frame_interval-1)<1e-3) frame_interval = 1;


            m_ed.WriteMessage("欧拉关键帧间隔(帧)：" + file_interval + "; 插值精度(关键帧分段)：" + precision.ToString()+"\n");
            m_ed.WriteMessage("有效源文件(个)：" + userFileList.Count + "; 有效时长(小时)：" + (userFileList.Count*files_intverval/3600.0).ToString()+"\n");
            #endregion



            #region [3]关键帧 ，即把已知文件放到期望帧上
            //[3-1]创建结果文件夹，清理上次计算
            string rstPath = projectDir.FullName + "\\Lagrange";
            if (Directory.Exists(rstPath))
                Directory.Delete(rstPath, true);

            DirectoryInfo dir_lagRst = Directory.CreateDirectory(rstPath);
            Directory.CreateDirectory(rstPath);//疑似会失效，要两遍才能创建

            //[3-2]基本数据
            int nP = lagrangePts.Count; //质子数量
            int frame = 0;  //帧位
            List<shiwCFDPt> framePts = new List<shiwCFDPt>(); //每一帧的流场值 IJXYUV

            //[3-3]开始计算，初始坐标XY值，并且用它插值出初始UV值
            foreach (shiwCFDPt pt in lagrangePts)
                framePts.Add(new shiwCFDPt(pt.X,pt.Y,pt.U,pt.V,0,0));

            framePts = geomHandler.get_interopl_UV(m_db, m_doc, m_civDoc, tinSurfaceId, 
                                IOHandler.read_CFD_Euler_Data(userFileList[0]), framePts, cfdSurfaceName, "Border Only");

            string framepath = rstPath + "\\" + frame.ToString().PadLeft(5, '0') + ".txt";
            IOHandler.exportXYZ_txt(framepath, framePts, false,0);


            DateTime t00 = DateTime.Now;

            //[3-4] 遍历所有文件，每两个之间循环
            //创建一个追踪质点长度的数组
            List<double> lagrangeLength = new List<double>();
            foreach (shiwCFDPt pt in lagrangePts) lagrangeLength.Add(0.0);

            for (int j = 0; j < nlayerFiles-1; j = j + 1)//按文件
            {
                int first_fileFrame = frame;
                int last_fileFrame = first_fileFrame + file_interval;

                int calFrame = first_fileFrame;

                DateTime t3 = DateTime.Now;
                for (int k = 0; k < precision; k = k + 1)//文件里插值
                {
                    //[3-4-1]当前帧数 and 输出路径
                    //frame = frame + file_intverval; 
                    calFrame = Convert.ToInt32(calFrame + frame_interval);
                    

                    if (k == precision - 1) calFrame = last_fileFrame;
                    framepath = rstPath + "\\" + calFrame.ToString().PadLeft(5, '0') + ".txt";
                    

                    //[3-4-2]根据lastFrame计算这一帧的坐标XY，同时储存有效轨迹集trails()对对对
                    int ipt = 0;
                    List<Point2dCollection> trails = new List<Point2dCollection>();
                    foreach (var pt in framePts)
                    {
                        //位移dXdY
                        double dx = files_intverval / precision * framePts[ipt].U;
                        double dy = files_intverval / precision * framePts[ipt].V;

                        //底稿点的位移
                        if(ipt < lagrangeLength.Count)
                            lagrangeLength[ipt] = lagrangeLength[ipt] + Math.Sqrt(dx * dx + dy * dy);

                        //初始轨迹
                        Point2dCollection pt2d = new Point2dCollection();
                        pt2d.Add(new Point2d(framePts[ipt].X,framePts[ipt].Y));

                        //增量后的位置XY，也是下一个keyFrame的位置分布
                        framePts[ipt].X = framePts[ipt].X + dx;
                        framePts[ipt].Y = framePts[ipt].Y + dy;

                        //有效轨迹集，轨迹大于1cm的才有资格说自己是轨迹
                        if (Math.Sqrt(dx * dx + dy * dy) > -1e-2)
                        {
                            //改成-1e-2，考虑活点死了后的情形，通过内部线来让其判断内部有东西，因此不用补点了
                            pt2d.Add(new Point2d(framePts[ipt].X, framePts[ipt].Y));
                            trails.Add(pt2d);
                        }

                        ipt++;
                    }


                    //这里要判断是否应该增加pts了
                                      
                    //【1】所有轨迹trails


                    //【2】找到活点,连续轨迹的长度>1cm
                    List<shiwCFDPt> alivePts = new List<shiwCFDPt>();
                    for (int iLag = 0; iLag<lagrangeLength.Count; iLag = iLag+1)
                    {
                        if (lagrangeLength[iLag] > 1e-2)
                        {
                            alivePts.Add(lagrangePts[iLag]);
                        }
                    }

                    //【3】找出需要增补的点得
                    List<shiwCFDPt> driftingPts = new List<shiwCFDPt>();
                    int kkk = 0;

                    //if (lagrangePts.Count < 10)
                    //{
                    //    foreach (shiwCFDPt alv_pt in alivePts)
                    //    {
                    //        Point3d center = new Point3d(alv_pt.X, alv_pt.Y, 0);
                    //        if (!geomHandler.pt_around_has_sth_inside(m_db, m_doc, center, intvl / 2.0, trails, "Square", calFrame))
                    //        {
                    //            kkk = kkk + 1;
                    //            driftingPts.Add(new shiwCFDPt(alv_pt.X, alv_pt.Y, 0, 0, 0, 0));
                    //        }
                    //    }
                    //}
                    //else
                    //{
                        foreach (shiwCFDPt alv_pt in alivePts)
                        {
                            Point3d center = new Point3d(alv_pt.X, alv_pt.Y, 0);
                            if (!geomHandler.pt_around_has_sth_inside(center, intvl / 2.0, trails))
                            {
                                kkk = kkk + 1;
                                driftingPts.Add(new shiwCFDPt(alv_pt.X, alv_pt.Y, 0, 0, 0, 0));
                            }
                        }
                    //}

                    m_ed.WriteMessage("    第"+ (k+1).ToString() + "次插值, 帧位：" + calFrame.ToString()+"。 共" + kkk + "个点附近没有轨迹，需要补位\n");

                    //【4】把点补上，计算和文本都要补充
                    framePts = framePts.Union(driftingPts).ToList();//增补点

                    m_ed.UpdateScreen();
                    //m_ed.Regen();

                    //[3-4-3]读取第前后两个文件的欧拉场，XYUV值
                    List<shiwCFDPt> staCFDrst = IOHandler.read_CFD_Euler_Data(userFileList[j]);
                    List<shiwCFDPt> endCFDrst = IOHandler.read_CFD_Euler_Data(userFileList[j + 1]);
                    if (staCFDrst.Count != endCFDrst.Count)
                    {
                        DialogResult result0 = MessageBox.Show("以下两个文件的欧拉点数量不一致，请核查：\n"
                                                                + userFileList[j].ToString() + "\n" + userFileList[j + 1].ToString() + "\n",
                                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    List<shiwCFDPt> midCFDrst = new List<shiwCFDPt>();
                    midCFDrst = getMidCFDrst(staCFDrst, endCFDrst, first_fileFrame, last_fileFrame, calFrame);

                    //[3-4-4]根据这一帧的坐标XY，插值出对应的UV，用于下一次计算
                    framePts = geomHandler.get_interopl_UV(m_db, m_doc, m_civDoc, tinSurfaceId,
                                                           midCFDrst, framePts, cfdSurfaceName, "Border Only");
                    //excelHandler.exportXYZ_txt("E:\\shiw_CFD\\staCFD" + j.ToString() + ".txt", staCFDrst);
                    //excelHandler.exportXYZ_txt("E:\\shiw_CFD\\endCFD"+j.ToString()+".txt", endCFDrst);
                    //excelHandler.exportXYZ_txt("E:\\shiw_CFD\\midCFD"+j.ToString()+".txt", midCFDrst);

                    //[3-4-5]本帧输出
                    IOHandler.exportXYZ_txt(framepath, framePts, false, 0);//新建

                    //[3-4-6]前n帧补点
                    if (driftingPts.Count != 0)
                    {
                        foreach (FileInfo f in dir_lagRst.GetFiles("*.txt"))
                        {
                            if (f.FullName != framepath)
                                IOHandler.exportXYZ_txt(f.FullName, driftingPts, true, framePts.Count - driftingPts.Count);//补充
                        }
                    }

                    //m_ed.WriteMessage("        第"+ k.ToString() + "次插值，计算步长（真实时长）：" + (files_intverval / precision/60).ToString()+"分钟\n");
                }

                DateTime t6 = DateTime.Now;
                double cal_elapsed_tiem = (t6 - t3).TotalSeconds;
                m_ed.WriteMessage("总帧数：" + nFrame.ToString() + "; 当前帧位：" + calFrame.ToString() + "; 耗时："
                                    + cal_elapsed_tiem.ToString() + "秒，预计剩余：" + (cal_elapsed_tiem * (nlayerFiles-j)/60.0 * precision).ToString("0.0") + "分钟完成。\n");
                //m_ed.WriteMessage("\n总帧数：" + nFrame.ToString() + "; 当前帧位：" + calFrame.ToString() + "; 耗时："+ (t6 - t3).TotalSeconds.ToString() + "秒." );

                frame = last_fileFrame;
            }

            DateTime t98 = DateTime.Now;

            #endregion
            m_ed.WriteMessage("（3/6）完成 关键帧计算，耗时：" + (t98 - t00).ToString()+"\n");



            #region [4]关键帧之间插值，纯文件之间的插值行为
            var keyFramefiles = commandHandler.GetFilesToProcess(rstPath, new[] { ".txt" });
            int nKeyFiles = keyFramefiles.Count();// root.GetFiles("*.dat").Count();
            for (int i = 0; i < nKeyFiles - 1; i = i + 1)
            {
                FileInfo staFile = new FileInfo(keyFramefiles.ElementAt(i));
                FileInfo endFile = new FileInfo(keyFramefiles.ElementAt(i+1));

                int staFrame = Convert.ToInt32(staFile.Name.Split('.')[0]);
                int endFrame = Convert.ToInt32(endFile.Name.Split('.')[0]);

                List<shiwCFDPt> staCFDrst = IOHandler.read_CFD_Lagrange_Data(staFile.FullName);
                List<shiwCFDPt> endCFDrst = IOHandler.read_CFD_Lagrange_Data(endFile.FullName);

                for (int k = staFrame + 1; k < endFrame; k = k + 1)
                {
                    framePts.Clear();
                    framepath = rstPath + "\\" + k.ToString().PadLeft(5, '0') + ".txt";

                    int pts = 0;//点索引
                    foreach (var cfdpt in staCFDrst)
                    {
                        //TextWriter writer = File.CreateText(saveFilePath + fileName + "_" + n.ToString() + extension);
                        shiwCFDPt sta0 = staCFDrst[pts];
                        shiwCFDPt end0 = endCFDrst[pts];
                        double new_x = (end0.X - sta0.X) / (endFrame - staFrame) * (k - staFrame) + sta0.X;
                        double new_y = (end0.Y - sta0.Y) / (endFrame - staFrame) * (k - staFrame) + sta0.Y;
                        double new_u = (end0.U - sta0.U) / (endFrame - staFrame) * (k - staFrame) + sta0.U;
                        double new_v = (end0.V - sta0.V) / (endFrame - staFrame) * (k - staFrame) + sta0.V;
                        framePts.Add(new shiwCFDPt(new_x, new_y, new_u, new_v, sta0.I, sta0.J));
                        pts++;
                    }
                    //直接输出当前文档
                    IOHandler.exportXYZ_txt(framepath, framePts, false, 0);
                }
            }
            DateTime t99 = DateTime.Now;
            #endregion
            m_ed.WriteMessage("（4/6）完成 指定辅助帧作，耗时："+ (t99 - t98).ToString()+"\n");


            #region [6]显示到C3D中
            if (chk_exprotTrails.Checked == true)
            {
                #region [6-1]导出质子文件
                string rstPath_pt = rstPath + "-byPts";
                if (Directory.Exists(rstPath_pt))
                    Directory.Delete(rstPath_pt, true);

                Directory.CreateDirectory(rstPath_pt);

                if (exportLagrangePtsFiles(rstPath, rstPath_pt))
                    m_ed.WriteMessage("（5/6）完成 导出质子轨迹文件！\n");
                #endregion

                var allfiles1 = commandHandler.GetFilesToProcess(rstPath_pt, new[] { ".txt", ".csv" });
                int nfile = allfiles1.Count();

                //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, info + "\n共" + nfile.ToString() + "个文件");
                int ipts = 0;

                foreach (string ff in allfiles1)
                {
                    try
                    {
                        Point2dCollection pts = IOHandler.NPOI_Csv2Polyline(ff);
                        cadHandler.draw_PolyLine(m_doc, m_db, m_ed, pts,false);
                    }
                    catch
                    {
                    }

                    //if (ipts * 100 / nfile % 5 == 0)
                    //    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(ipts * 100 / nfile));
                    ipts++;
                }
                //DialogWindowsManager.CloseWaitingAndProgressForm();
                m_ed.WriteMessage("（6/6）完成 指定C3D绘制质子轨迹！\n");
            }
            #endregion
            


            #region[7]导出GIS底图
            bool exportBackgournd = exportCADEarth_Map(projectDir.FullName);
            #endregion
            m_ed.WriteMessage("（6/6）完成 底图导出！\n");

            if (exportBackgournd)
            {
                MessageBox.Show("成功导出流场文件夹Lagrange和底图文件夹Background!", "Information", MessageBoxButtons.OK, MessageBoxIcon.None);
                return;
            }


            Close();
            Dispose();
            m_ed.WriteMessage("完成 欧拉转拉格朗日操作，总耗时："+ (t99 - t0).ToString()+"\n");
        }//btn_ok_Click


        //【按键-CAD绘制质子流线】在C3D上绘制质子的流线
        private void btn_dratLags_Click(object sender, EventArgs e)
        {
            this.Hide();

            #region [1]导出质子文件
            DirectoryInfo root = new DirectoryInfo(csv_path.Text);
            DirectoryInfo projectDir = root.Parent; //上一级目录
            if (projectDir.Parent == null)
            {
                MessageBox.Show("少一层文件夹，欧拉场文件夹 应位于 项目文件夹下，请修改!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            string rstPath = projectDir.FullName + "\\Lagrange";
            string rstPath_pt = rstPath + "-byPts";
            if (Directory.Exists(rstPath_pt))
                Directory.Delete(rstPath_pt, true);

            Directory.CreateDirectory(rstPath_pt);

            if (exportLagrangePtsFiles(rstPath, rstPath_pt))
                m_ed.WriteMessage("完成 导出质子轨迹文件！\n");
            #endregion

            #region [2]绘制质子
            var allfiles1 = commandHandler.GetFilesToProcess(rstPath_pt, new[] { ".txt", ".csv" });
            int nfile = allfiles1.Count();

            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "共" + nfile.ToString() + "个质子");
            int ipts = 0;

            foreach (string ff in allfiles1)
            {
                try
                {
                    Point2dCollection pts = IOHandler.NPOI_Csv2Polyline(ff);
                    cadHandler.draw_PolyLine(m_doc, m_db, m_ed, pts ,false);
                }
                catch
                {
                }

                if (ipts * 100 / nfile % 5 == 0)
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(ipts * 100 / nfile));
                ipts++;
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();
            #endregion

            m_ed.WriteMessage("完成 指定C3D绘制质子轨迹！\n");
        }


        //【按键-导出底图】把CAD-Earth的底图结果导出
        private bool exportCADEarth_Map(string rstPath)
        {
            //[1]源文件为有效路径
            if (!Directory.Exists(rstPath))
            {
                DialogResult result0 = MessageBox.Show("路径无效，请重新选择有效路径!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            //[2]存储路径为有效路径
            string picPath = rstPath + "\\Background";
            if (Directory.Exists(picPath))
                Directory.Delete(picPath, true);
            Directory.CreateDirectory(picPath);

            //[3]边框信息
            if (userPl == null)
            {
                MessageBox.Show("缺少必要的边框\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            List<Point2d> polygon0 = new List<Point2d>();
            for (int i = 0; i < userPl.NumberOfVertices; i = i + 1) polygon0.Add(userPl.GetPoint2dAt(i));

            Point3d minP = userPl.Bounds.Value.MinPoint;
            Point3d maxP = userPl.Bounds.Value.MaxPoint;
            double H = Math.Abs(maxP.Y - minP.Y);
            double W = Math.Abs(maxP.X - minP.X);



            //[4]搜索所有底图
            List<RasterImage> allImages = cadHandler.findAllImages(m_doc, m_db);
            if (allImages.Count == 0) return false;


            //[5]选取符合要求的图片，并取第一张
            List<RasterImage> effectiveImages = new List<RasterImage>();
            foreach (RasterImage img in allImages)
            {
                Point3dCollection pts = img.GetVertices();
                double centerx = 0.0;
                double centery = 0.0;
                for (int i = 0; i < pts.Count - 1; i = i + 1)
                {
                    centerx = centerx + pts[i].X;
                    centery = centery + pts[i].Y;
                }

                if (pts.Count - 1 == 0)
                    return false;
                else
                {
                    centerx = centerx / (pts.Count - 1);
                    centery = centery / (pts.Count - 1);
                }


                if (geomHandler.Check_PointInsidePolygon(polygon0, new Point2d(centerx, centery)))
                {
                    effectiveImages.Add(img);
                }

            }

            if (effectiveImages.Count == 0) return false;

            RasterImage image = effectiveImages[0];


            //[6]提取关键信息
            if (image.Path == "") return false;

            double imageH = image.Height;//长宽斜
            double imageW = image.Width;
            double imageL = Math.Sqrt(imageH * imageH + imageW * imageW);

            double selfAngel = Math.Atan(imageH / imageW);//自身角度
            double RotAngel = image.Rotation - 2 * Math.PI; //旋转角度
            double calAngel = selfAngel + RotAngel; //计算角度

            double x2 = image.Position.X;//右上角
            double y2 = image.Position.Y;

            double x0 = x2 - imageL * Math.Cos(calAngel);//左下角
            double y0 = y2 - imageL * Math.Sin(calAngel);

            //double x1 = (x0 + x2) / 2.0;
            //double y1 = (y0 + y2) / 2.0;

            double x1 = (x0 + x2) / 2.0;
            double y1 = (y0 + y2) / 2.0;

            //m_ed.WriteMessage("路径：" + image.Path + "\n");

            //m_ed.WriteMessage("图片高度：" + imageH + "\n");
            //m_ed.WriteMessage("图片宽度：" + imageW + "\n");
            //m_ed.WriteMessage("图片斜长：" + imageL + "\n");
            //m_ed.WriteMessage("图片角度：" + RotAngel + "\n");

            //m_ed.WriteMessage("右上点：" + x2 + "," + y2 + "\n");
            //m_ed.WriteMessage("左下点：" + x0 + "," + y0 + "\n");
            //m_ed.WriteMessage("中心点：" + x1 + "," + y1 + "\n");


            //m_ed.WriteMessage("引用：" + image.ImageDefId + "\n");
            //m_ed.WriteMessage("缩放：" + image.Scale + "\n");


            StreamWriter sw = new StreamWriter(picPath + "\\baseMap.dat", false, System.Text.Encoding.Default); //false是覆盖，true是续写

            FileInfo imageInfo = new FileInfo(image.Path);
            string newPicPath = picPath + "\\" + imageInfo.Name;
            sw.WriteLine(newPicPath);//路径
            File.Copy(image.Path, newPicPath, true);

            sw.WriteLine(imageH);//实际高度
            sw.WriteLine(imageW);//实际宽度

            sw.WriteLine(x1);//中心坐标
            sw.WriteLine(y1);

            sw.WriteLine(RotAngel);//旋转角度

            sw.Flush();
            sw.Close();
            return true;

        }//btn_lagPts_Click


        //【按键-导出底图】把CAD-Earth的底图结果导出
        private void btn_exportCADEarth_Map_Click(object sender, EventArgs e)
        {
            if (userPl == null)
            {
                MessageBox.Show("缺少必要的边框\n请重新选择!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }

            
            DirectoryInfo root = new DirectoryInfo(csv_path.Text);
            DirectoryInfo projectDir = root.Parent; //上一级目录
            if (projectDir.Parent.FullName == null)
            {
                MessageBox.Show("少一层文件夹，欧拉场文件夹 应位于 项目文件夹下，请修改!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Show();
                return;
            }


            if (exportCADEarth_Map(projectDir.FullName))
            {
                MessageBox.Show("成功导出底图!", "Information",MessageBoxButtons.OK, MessageBoxIcon.None);
                this.Show();
                return;
            }
            else
            {
                MessageBox.Show("底图导出失败!", "Information",MessageBoxButtons.OK, MessageBoxIcon.None);
                this.Show();
                return;
            }
        }//btn_lagPts_Click

        //【按键-转换坐标】把流场或者浓度场的坐标转换为wgs84
        private void btn_tranCoords_Click(object sender, EventArgs e)
        {

        }

        //打点计算，返回质子列表


        //获取指定【1】位置【2】层数 的文件列表
        private List<string> getUserFiles(string dirPath, int ilayer)
        {
            List<string> userFileList = new List<string>();//文件列表

            DirectoryInfo root = new DirectoryInfo(dirPath);
            if (!Directory.Exists(dirPath)) return userFileList;


            foreach (FileInfo f in root.GetFiles("*.dat"))
            {
                string[] namelist = f.Name.Split(new char[2] { 'A', '.' });

                int iTime = Convert.ToInt32(namelist[1]);

                int iLayer = Convert.ToInt32(namelist[2]);
                if (Convert.ToInt32(namelist[2]) == ilayer)
                {
                    userFileList.Add(f.FullName);
                }
            }

            label11.Text = "有效文件：" + userFileList.Count.ToString() + "个； 总时长："
               + ((userFileList.Count-1) * Convert.ToInt32(UIfileGapTime.Value) / 60.0).ToString() + "小时";
            label11.ForeColor = System.Drawing.Color.Blue;//蓝色

            return userFileList;
        }

        //中间欧拉场插值
        private List<shiwCFDPt> getMidCFDrst(List<shiwCFDPt> sta, List<shiwCFDPt> end, int t0, int t2, int t1)
        {
            List<shiwCFDPt> mid = new List<shiwCFDPt>();

            int pts = 0;//点索引
            foreach (var pt in sta)
            {
                shiwCFDPt sta0 = sta[pts];
                shiwCFDPt end0 = end[pts];
                double new_x = (end0.X - sta0.X) / (t2 - t0) * (t1 - t0) + sta0.X;
                double new_y = (end0.Y - sta0.Y) / (t2 - t0) * (t1 - t0) + sta0.Y;
                double new_u = (end0.U - sta0.U) / (t2 - t0) * (t1 - t0) + sta0.U;
                double new_v = (end0.V - sta0.V) / (t2 - t0) * (t1 - t0) + sta0.V;
                mid.Add(new shiwCFDPt(new_x, new_y, new_u, new_v, sta0.I, sta0.J));
                pts++;
            }
            return mid;

        }

        //提取两个点集距离大于threshold的点
        private List<shiwCFDPt> filter_large_distancePts(List<shiwCFDPt> sta, List<shiwCFDPt> end, double threshold)
        {
            List<shiwCFDPt> largePts = new List<shiwCFDPt>();

            for (int i = 0; i < sta.Count; i = i+1)
            {
                double disX = sta[i].X - end[i].X;
                double disY = sta[i].Y - end[i].Y;
                double dis = Math.Sqrt(disX * disX + disY * disY);

                if (dis > threshold)
                    largePts.Add(sta[i]);
            }

            return largePts;
        }

        //取消计算
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            //Hide();
            //OpenTextStyleDialogBox();
            //Show();
            Close();
            Dispose();
            m_ed.WriteMessage("已退出'欧拉转拉格朗日'操作");
        }

        //导出每个质子的运动文件
        private bool exportLagrangePtsFiles(string path, string rstPath_pt)
        {

            //【1】有效文件数量
            DirectoryInfo root2 = new DirectoryInfo(path);
            int nFiles = root2.GetFiles("*.txt").Count();
            if (nFiles <= 0)
                return false;


            //【2】读取数据
            FileInfo[] files = root2.GetFiles("*.txt");

            //根据第一个文件确定有多少个点，n
            List<shiwCFDPt> lagPts0 = new List<shiwCFDPt>();
            lagPts0 = IOHandler.read_CFD_Lagrange_Data(files[0].FullName);

            //建立n维数组，每个文件都是单质点轨迹
            List<List<shiwCFDPt>> lagPts = new List<List<shiwCFDPt>>();
            for (int i = 0; i < lagPts0.Count(); i++) lagPts.Add(new List<shiwCFDPt>());

            //重新读取数据，每次把n个节点分别填入各个数组（未来的文件）中去
            int iFile = 0;
            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "读取各质子轨迹场...\n共" + nFiles.ToString() + "个文件");

            foreach (var file in files)
            {
                DateTime t0 = DateTime.Now;

                List<shiwCFDPt> temp = new List<shiwCFDPt>();

                temp = IOHandler.read_CFD_Lagrange_Data(file.FullName);
                string frame_string = file.Name.Split('.')[0];
                int frame = Convert.ToInt32(frame_string);

                int tempi = 0;
                foreach (shiwCFDPt pt in temp)
                {
                    lagPts[tempi].Add(new shiwCFDPt(pt.X,pt.Y,pt.U,pt.V,frame,frame));
                    tempi++;
                }

                iFile++;
                if (iFile * 100 / nFiles % 5 == 0)
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(iFile * 100 / nFiles));
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();

            //【3】输出数据
            Directory.CreateDirectory(rstPath_pt);

            int npts = lagPts.Count();
            int k = 0;
            DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "输出各质子轨迹...\n共" + npts.ToString() + "个文件");
            foreach (List<shiwCFDPt> pts in lagPts)
            {
                string filename = rstPath_pt + "\\" + k.ToString() + ".txt";
                IOHandler.exportXYZ_Lagrange_txt(filename, pts);

                k = k + 1;
                if (k * 100 / npts == 1 || k * 100 / npts % 10 == 0)
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(k * 100 / npts));

            }
            DialogWindowsManager.CloseWaitingAndProgressForm();

            return true;
        }

        struct exprotType
        {
            public double X { set; get; }
            public double Y { set; get; }
            public double U { set; get; }
            public double V { set; get; }
            public int I { set; get; }

            public exprotType(double x, double y, double u, double v, int i)
            {
                this.X = x;
                this.Y = y;
                this.U = u;
                this.V = v;
                this.I = i;
            }
        }







        //用户改时间，影响插值精度。简单的讲，不能太密了，比如你1秒内是放不下400个文件的
        private void UIexpt_time_ValueChanged(object sender, EventArgs e)
        {
            int user_Layer = Convert.ToInt32(cbx_layer.Text);

            List<string> userFileList = new List<string>();//文件列表
            userFileList = getUserFiles(csv_path.Text,user_Layer);

            int nlayerFiles = userFileList.Count;//文件数  
            int expt_time = Convert.ToInt32(UIexpt_time.Value); //输出时长，界面取值

            int nFrame = FPS * expt_time; //总帧数 = 总输出文件数, 如900帧
            int file_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1)); //每两个文件之间的帧数量
            int precision = Convert.ToInt32(UIprecision.Value);//中间分为两段，即加（2-1=1）个点

            int frame_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1) / precision); //每两个点之间的帧数量
            label8.Text = "计算文件关键帧间距 = " + frame_interval;
            if (frame_interval < 1)
            {
                MessageBox.Show("关键帧间距过小\n请增大动画时间，或减小插值精度!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                label8.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (Math.Abs(frame_interval - 1) < 1e-3) frame_interval = 1;
        }

        private void UIfileGapTime_ValueChanged(object sender, EventArgs e)
        {
            int user_Layer = Convert.ToInt32(cbx_layer.Text);

            List<string> userFileList = new List<string>();//文件列表
            userFileList = getUserFiles(csv_path.Text, user_Layer);

            label11.Text = "有效文件：" + userFileList.Count.ToString() + "个； 总时长："
                        + ((userFileList.Count-1) * Convert.ToInt32(UIfileGapTime.Value) / 60.0).ToString() + "小时";


            int nlayerFiles = userFileList.Count;//文件数  
            int expt_time = Convert.ToInt32(UIexpt_time.Value); //输出时长，界面取值

            int nFrame = FPS * expt_time; //总帧数 = 总输出文件数, 如900帧
            int file_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1)); //每两个文件之间的帧数量

            int precision = Convert.ToInt32(UIprecision.Value);//中间分为两段，即加（2-1=1）个点

            int frame_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1) / precision); //每两个点之间的帧数量
            label8.Text = "计算文件关键帧间距 = " + frame_interval;
            if (frame_interval < 1)
            {
                MessageBox.Show("关键帧间距过小\n请增大动画时间，或减小插值精度!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                label8.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (Math.Abs(frame_interval - 1) < 1e-3) frame_interval = 1;
        }

        private void shiw_exportCFDLagrange_Load(object sender, EventArgs e)
        {

        }

        private void UIprecision_ValueChanged(object sender, EventArgs e)
        {
            int user_Layer = Convert.ToInt32(cbx_layer.Text);

            List<string> userFileList = new List<string>();//文件列表
            userFileList = getUserFiles(csv_path.Text, user_Layer);

            label11.Text = "有效文件：" + userFileList.Count.ToString() + "个； 总时长："
                        + ((userFileList.Count-1) * Convert.ToInt32(UIfileGapTime.Value) / 60.0).ToString() + "小时";


            int nlayerFiles = userFileList.Count;//文件数  
            int expt_time = Convert.ToInt32(UIexpt_time.Value); //输出时长，界面取值

            int nFrame = FPS * expt_time; //总帧数 = 总输出文件数, 如900帧
            int file_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1)); //每两个文件之间的帧数量

            int precision = Convert.ToInt32(UIprecision.Value);//中间分为两段，即加（2-1=1）个点

            int frame_interval = Convert.ToInt32(nFrame / (nlayerFiles - 1) / precision); //每两个点之间的帧数量
            label8.Text = "计算文件关键帧间距 = " + frame_interval;
            if (frame_interval < 1)
            {
                MessageBox.Show("关键帧间距过小\n请增大动画时间，或减小插值精度!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                label8.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (Math.Abs(frame_interval - 1) < 1e-3) frame_interval = 1;

        }


    }
    




}
