using System.Windows;
using Autodesk.Windows;
using Autodesk.AutoCAD;
using shiw_C3D.Handler;
using shiw_C3D.Properties;
using System.Windows.Media.Imaging;
using System.IO;
using SHIWAuthorization.Cryptography;

namespace shiw_C3D.Ribbon
{
    public class shiwRibbon
    {
        static string MY_TAB_ID = "shiwC3D_TAB_ID";
        //static bool shiwRibbonAdded = false;


        public static void createShiwRibbon()
        {
            //如果Ribbon没有打开，直接操作命令行打开
            if (Autodesk.Windows.ComponentManager.Ribbon.IsPanelEnabled == false)
            {
                Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.SendStringToExecute("_.ribbon\r", true, false, false);
            }

            //看本plugin是否存在
            Autodesk.Windows.RibbonControl ribCntrl = Autodesk.AutoCAD.Ribbon.RibbonServices.RibbonPaletteSet.RibbonControl;
            RibbonTab ribTab = new RibbonTab();
            foreach (RibbonTab rb in ribCntrl.Tabs)
            {
                if (rb.Id == "CIVIL.ID_TABCLOUD")
                {//Autodesk360
                    rb.IsVisible = false;
                }
                else if (rb.Id == "CIVIL.ID_Civil3DAddins")
                {//附加模块
                    rb.IsVisible = true;
                }
                else if (rb.Id == "CIVIL.RBN_08112144")
                {//帮助
                    rb.IsVisible = false;
                }
                else if (rb.Id == MY_TAB_ID)
                {//帮助
                    rb.IsVisible = true;
                }
            }

            //if (shiwRibbonAdded == true)
            //{
            //    Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nshiw插件已加载，无需重复加载！");
            //    return;
            //}

            ribTab.Title = "shiwBIM工具集";
            ribTab.Id = MY_TAB_ID;
            ribCntrl.Tabs.Add(ribTab);

            addPanel0(ribTab);
            addPanel1(ribTab);
            addPanel2(ribTab);
            addPanel3(ribTab);
            addPanel4(ribTab);
            addPanel5(ribTab);

            addPanel7(ribTab);
            addPanel8(ribTab);
            addPanel10(ribTab);
            addPanel6(ribTab);
            addPanel9(ribTab);
            ribTab.IsActive = true;
            ribTab.IsVisible = true;
            //shiwRibbonAdded = true;
        }//CreateShiwRibbon

        static RibbonButton authorization_btn;
        public static void refreshLogin()
        {
            if (authorization_btn != null)
            {
                AuthManger auth = AuthManger.getInstance("shiw_C3D");
                if (auth.GetName() != "")
                {
                    authorization_btn.Text = auth.GetName() + "\n";
                    authorization_btn.LargeImage = LoadImage(Resources.verified_ok32);
                    authorization_btn.Image = LoadImage(Resources.verified_ok16);
                }
                else
                {
                    authorization_btn.Text = "未授权\n";
                    authorization_btn.LargeImage = LoadImage(Resources.verified_not_ok32);
                    authorization_btn.Image = LoadImage(Resources.verified_not_ok16);
                }
            }
        }
        #region pannel0：登录
        private static void addPanel0(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "认证";
            ribPanelSource.Id = "shiwBIM_authorization";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);
            

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Id = "shiw_authorization_btn";
            authorization_btn = btn1;
            refreshLogin();

            btn1.ShowText = true;
            btn1.ToolTip = "获取正版使用许可，并据此获得后续更新。";
            btn1.Size = RibbonItemSize.Large;
            btn1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn1.ShowText = true;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-user ";
            btn1.CommandHandler = new adskCommandHandlder();

            ribPanelSource.Items.Add(btn1);
        }//addPanel0
        #endregion

        #region pannel1：高程
        private static void addPanel1(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "高程点";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "万点归一\n";
            btn1.ShowText = true;
            btn1.ToolTip = "将文本高程值，垂直吸附到用户指定容差范围内的直线上";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.TextPointAlign2Line32);
            btn1.Image = LoadImage(Resources.TextPointAlign2Line16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowText = true;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-align-TextPoint2Line ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button2
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "块转文本\n";
            btn2.ShowText = true;
            btn2.ToolTip = "将高程块参照转化为文本，文本的表面值可根据块的表面值或属性Z值设定";
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.block2Text32);
            btn2.Image = LoadImage(Resources.block2Text16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowText = true;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-transfer-Block2Text ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create button3
            RibbonButton btn3_1 = new RibbonButton();
            btn3_1.Text = "文本取反\n";
            btn3_1.ShowText = true;
            btn3_1.ToolTip = "将文本的表面值取反，如10转换为-10。插入点的XYZ值保持不变";
            btn3_1.Size = RibbonItemSize.Large;
            btn3_1.LargeImage = LoadImage(Resources.reverseElevation32);
            btn3_1.Image = LoadImage(Resources.reverseElevation16);
            btn3_1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn3_1.ShowText = true;
            btn3_1.ShowImage = true;
            btn3_1.CommandParameter = "shiw-reverse-textPointElevation ";
            btn3_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn3_2 = new RibbonButton();
            btn3_2.Text = "文本加减\n";
            btn3_2.ShowText = true;
            btn3_2.ToolTip = "将文本的表面值进行上下移位，如抬高2m（2）或降低1m（-1）。插入点的XYZ值保持不变";
            btn3_2.Size = RibbonItemSize.Standard;
            btn3_2.LargeImage = LoadImage(Resources.upDown32);
            btn3_2.Image = LoadImage(Resources.upDown16);
            btn3_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3_2.ShowText = true;
            btn3_2.ShowImage = true;
            btn3_2.CommandParameter = "shiw-change-textPointElevation ";
            btn3_2.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn3 = new RibbonSplitButton();
            btn3.Text = "面值修改\n";
            btn3.ShowText = true;
            btn3.ShowImage = true;
            btn3.IsSplit = true;
            btn3.Size = RibbonItemSize.Standard;
            btn3.IsSynchronizedWithCurrentItem = true;
            btn3.ShowText = true;
            btn3.Items.Add(btn3_1);
            btn3.Items.Add(btn3_2);

            //create button4
            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "Z值归位\n";
            btn4.ShowText = true;
            btn4.ToolTip = "将文本的属性Z值调整为文本表面值，插入点XY值保持不变";
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.risePointElevation32);
            btn4.Image = LoadImage(Resources.risePointElevation16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowText = true;
            btn4.ShowImage = true;
            btn4.CommandParameter = "shiw-equal-textPoint-zValue2Real ";
            btn4.CommandHandler = new adskCommandHandlder();

            //create button5
            RibbonButton btn5 = new RibbonButton();
            btn5.Text = "点线旋正";
            btn5.ShowText = true;
            btn5.ToolTip = "将内河疏浚测线旋转，并将对应的测量点旋转投影到该垂线上。【前提是 文本Point 都在测线上，故请先使用“万点归一”，再用本功能】";
            btn5.Size = RibbonItemSize.Standard;
            btn5.LargeImage = LoadImage(Resources.shiwRotateMP32);
            btn5.Image = LoadImage(Resources.shiwRotateMP16);
            btn5.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn5.ShowText = true;
            btn5.ShowImage = true;
            btn5.CommandParameter = "shiw-rotate-riverMP ";
            btn5.CommandHandler = new adskCommandHandlder();

            //create button6
            RibbonButton btn6 = new RibbonButton();
            btn6.Text = "导出csv";
            btn6.ShowText = true;
            btn6.ToolTip = "将文本点的xyz值输出到csv文件中";
            btn6.Size = RibbonItemSize.Standard;
            btn6.LargeImage = LoadImage(Resources.TINpoints32);
            btn6.Image = LoadImage(Resources.TINpoints16);
            btn6.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn6.ShowText = true;
            btn6.ShowImage = true;
            btn6.CommandParameter = "shiw-csv-textPoint ";
            btn6.CommandHandler = new adskCommandHandlder();

            //create RibbonRowPanel1
            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn3_2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn4);
            row1.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel2
            RibbonRowPanel row2 = new RibbonRowPanel();
            row2.Items.Add(btn6);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn1);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn5);
            row2.Items.Add(new RibbonRowBreak());

            //create ribPanelSource
            ribPanelSource.Items.Add(btn3_1);
            ribPanelSource.Items.Add(row1);
            ribPanelSource.Items.Add(row2);

        }//addPanel
        #endregion

        #region pannel2：曲面
        private static void addPanel2(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "曲面";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button0
            RibbonButton btn0_1 = new RibbonButton();
            btn0_1.Text = "创建\n曲面";
            btn0_1.ShowText = true;
            btn0_1.ToolTip = "直接创建一个空曲面";
            btn0_1.Size = RibbonItemSize.Large;
            btn0_1.LargeImage = LoadImage(Resources.SURFACE_CREATE32);
            btn0_1.Image = LoadImage(Resources.SURFACE_CREATE16);
            btn0_1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn0_1.ShowImage = true;
            btn0_1.CommandParameter = "_AeccCreateSurface ";
            btn0_1.CommandHandler = new adskCommandHandlder();

            //create button4
            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "导出csv";
            btn4.ShowText = true;
            btn4.ToolTip = "提取某个曲面的点信息（来源于三角网）到dxf与csv文件";
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.TINpoints32);
            btn4.Image = LoadImage(Resources.TINpoints16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowImage = true;
            btn4.CommandParameter = "shiw-get-TIN-Information ";
            btn4.CommandHandler = new adskCommandHandlder();

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "高程颜色\n";
            btn1.ShowText = true;
            btn1.ToolTip = "将高程分析的颜色进行转换";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.reverseColor32);
            btn1.Image = LoadImage(Resources.reverseColor16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-reverse-surfaceColor-Elevation ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button2
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "等高线\n";
            btn2.ShowText = true;
            btn2.ToolTip = "创建用户指定的等高线";
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.usercontour32);
            btn2.Image = LoadImage(Resources.usercontour16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-create-Usercontour ";
            btn2.CommandHandler = new adskCommandHandlder();


            //create button8 开挖范围
            RibbonButton btn8 = new RibbonButton();
            btn8.Text = "三维超挖";
            btn8.ShowText = true;
            btn8.ToolTip = "计算三维疏浚的开挖量和超挖量";
            btn8.Size = RibbonItemSize.Standard;
            btn8.LargeImage = LoadImage(Resources.hatch32);
            btn8.Image = LoadImage(Resources.hatch16);
            btn8.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn8.ShowImage = true;
            btn8.CommandParameter = "shiw-gen-3Ddrege ";
            btn8.CommandHandler = new adskCommandHandlder();

            //create btn14
            RibbonButton btn14 = new RibbonButton();
            btn14.Text = "体积面板";
            btn14.ShowText = true;
            btn14.ToolTip = "C3D自带的两个曲面计算工具";
            btn14.Size = RibbonItemSize.Standard;
            btn14.LargeImage = LoadImage(Resources.VOLUMES_DASHBOARD16);
            btn14.Image = LoadImage(Resources.VOLUMES_DASHBOARD16);
            btn14.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn14.ShowImage = true;
            btn14.CommandParameter = "_AeccVolumesDashboard ";
            btn14.CommandHandler = new adskCommandHandlder();


            //create button0
            RibbonButton btn0 = new RibbonButton();
            btn0.Text = "平均滩面";
            btn0.ShowText = true;
            btn0.ToolTip = "计算三维曲面某范围的平均高程或深度值";
            btn0.Size = RibbonItemSize.Standard;
            btn0.LargeImage = LoadImage(Resources.average32);
            btn0.Image = LoadImage(Resources.average16);
            btn0.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn0.ShowImage = true;
            btn0.CommandParameter = "shiw-gen-3Dmean ";
            btn0.CommandHandler = new adskCommandHandlder();

            //create button6 生成包络面点
            RibbonButton btn6_1 = new RibbonButton();
            btn6_1.Text = "包络面";
            btn6_1.ShowText = true;
            btn6_1.ToolTip = "提取多个曲面中的包络面 \n 输出高程点文件.dxf";
            btn6_1.Size = RibbonItemSize.Standard;
            btn6_1.LargeImage = LoadImage(Resources.envelope32);
            btn6_1.Image = LoadImage(Resources.envelope16);
            btn6_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn6_1.ShowText = true;
            btn6_1.ShowImage = true;
            btn6_1.CommandParameter = "shiw-envelopePoints ";
            btn6_1.CommandHandler = new adskCommandHandlder();

            //create button9 计算库容曲线
            RibbonButton btn6_2 = new RibbonButton();
            btn6_2.Text = "库容曲线";
            btn6_2.ShowText = true;
            btn6_2.ToolTip = "计算水库库容曲线";
            btn6_2.Size = RibbonItemSize.Standard;
            btn6_2.LargeImage = LoadImage(Resources.reservoir32);
            btn6_2.Image = LoadImage(Resources.reservoir16);
            btn6_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn6_2.ShowImage = true;
            btn6_2.CommandParameter = "shiw-reservoir ";
            btn6_2.CommandHandler = new adskCommandHandlder();

            //create button5 生成沉降曲面
            RibbonButton btn6_3 = new RibbonButton();
            btn6_3.Text = "沉降曲面";
            btn6_3.ShowText = true;
            btn6_3.ToolTip = "根据Qep的结果csv文件生成曲面 \n csv命名方式为起止桩号，如：10-100.csv";
            btn6_3.Size = RibbonItemSize.Standard;
            btn6_3.LargeImage = LoadImage(Resources.settlement32);
            btn6_3.Image = LoadImage(Resources.settlement16);
            btn6_3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn6_3.ShowText = true;
            btn6_3.ShowImage = true;
            btn6_3.CommandParameter = "shiw-gen-settlement-TIN ";
            btn6_3.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn6 = new RibbonSplitButton();
            btn6.Text = "合成曲面";
            btn6.ShowText = true;
            btn6.ShowImage = true;
            btn6.IsSplit = true;
            btn6.Size = RibbonItemSize.Standard;
            btn6.IsSynchronizedWithCurrentItem = true;
            btn6.Items.Add(btn6_1);
            btn6.Items.Add(btn6_2);
            btn6.Items.Add(btn6_3);

            //create button3
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "疏化曲面";
            btn3.ShowText = true;
            btn3.ToolTip = "对指定的曲面进行网格疏化";
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.thining32);
            btn3.Image = LoadImage(Resources.thining16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw_genThinSurface ";
            btn3.CommandHandler = new adskCommandHandlder();


            //create button3
            RibbonButton btn15 = new RibbonButton();
            btn15.Text = "采样线布点";
            btn15.ShowText = true;
            btn15.ToolTip = "对指定的采样线编组，按指用户定间距布置所在曲面的高程点";
            btn15.Size = RibbonItemSize.Standard;
            btn15.LargeImage = LoadImage(Resources.generateSampleLinePoint32);
            btn15.Image = LoadImage(Resources.generateSampleLinePoint16);
            btn15.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn15.ShowImage = true;
            btn15.CommandParameter = "shiw-generate-SampleLine-ElevationPoint ";
            btn15.CommandHandler = new adskCommandHandlder();

            //create button12
            RibbonButton btn12 = new RibbonButton();
            btn12.Text = "土方网格";
            btn12.ShowText = true;
            btn12.ToolTip = "利用C3D自带的，需要安装SP1";
            btn12.Size = RibbonItemSize.Standard;
            btn12.LargeImage = LoadImage(Resources.sourceC3D32);
            btn12.Image = LoadImage(Resources.sourceC3D16);
            btn12.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn12.ShowImage = true;
            btn12.CommandParameter = "_AeccVolumesDashboard ";
            btn12.CommandHandler = new adskCommandHandlder();



            //create button12
            RibbonButton btn00 = new RibbonButton();
            btn00.Text = "";
            btn00.ShowText = true;
            btn00.ToolTip = "新的用户需求1";
            btn00.Size = RibbonItemSize.Standard;
            //btn00.LargeImage = LoadImage(Resources.sourceC3D32);
            //btn00.Image = LoadImage(Resources.sourceC3D16);
            btn00.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn00.ShowImage = true;
            btn00.CommandParameter = " ";
            btn00.CommandHandler = new adskCommandHandlder();

            //create RibbonRowPanel1
            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn4);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel2
            RibbonRowPanel row2 = new RibbonRowPanel();
            row2.Items.Add(btn8);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn14);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn0);
            row2.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel3
            RibbonRowPanel row3 = new RibbonRowPanel();
            row3.Items.Add(btn3);
            row3.Items.Add(new RibbonRowBreak());
            row3.Items.Add(btn6);
            row3.Items.Add(new RibbonRowBreak());
            row3.Items.Add(btn00);
            row3.Items.Add(new RibbonRowBreak());

            //create ribPanelSource
            ribPanelSource.Items.Add(btn0_1);
            ribPanelSource.Items.Add(row1);
            ribPanelSource.Items.Add(row2);
            ribPanelSource.Items.Add(row3);
        }//addPanel2
        #endregion

        #region pannel3：路线\纵断面
        private static void addPanel3(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "路线\\纵断面";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);


            #region 引用创建路线命令
            RibbonButton btn11_1 = new RibbonButton();
            btn11_1.Text = "对象\n路线";
            btn11_1.ShowText = true;
            btn11_1.ToolTip = "将CAD的线转化为C3D路线";
            btn11_1.Size = RibbonItemSize.Large;
            btn11_1.LargeImage = LoadImage(Resources.alignment32);
            btn11_1.Image = LoadImage(Resources.alignment16);
            btn11_1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn11_1.ShowImage = true;
            btn11_1.CommandParameter = "_AeccCreateAlignmentEntities ";
            btn11_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn11_2 = new RibbonButton();
            btn11_2.Text = "自创\n路线";
            btn11_2.ShowText = true;
            btn11_2.ToolTip = "用户自己创建路线";
            btn11_2.Size = RibbonItemSize.Large;
            btn11_2.LargeImage = LoadImage(Resources.alignment32);
            btn11_2.Image = LoadImage(Resources.alignment16);
            btn11_2.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn11_2.ShowImage = true;
            btn11_2.CommandParameter = "_AeccCreateAlignmentLayout ";
            btn11_2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn11_3 = new RibbonButton();
            btn11_3.Text = "偏移\n路线";
            btn11_3.ShowText = true;
            btn11_3.ToolTip = "根据已知路线创建偏移路线";
            btn11_3.Size = RibbonItemSize.Large;
            btn11_3.LargeImage = LoadImage(Resources.alignment32);
            btn11_3.Image = LoadImage(Resources.alignment16);
            btn11_3.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn11_3.ShowImage = true;
            btn11_3.CommandParameter = "_AeccCreateOffsetAlignment ";
            btn11_3.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn11 = new RibbonSplitButton();
            btn11.Text = "路线";
            btn11.ShowText = true;
            btn11.ShowImage = true;
            btn11.IsSplit = true;
            btn11.Size = RibbonItemSize.Large;
            btn11.IsSynchronizedWithCurrentItem = true;
            btn11.Items.Add(btn11_1);
            btn11.Items.Add(btn11_2);
            btn11.Items.Add(btn11_3);
            #endregion

            #region 引用要素线的命令
            RibbonButton btn12_1 = new RibbonButton();
            btn12_1.Text = "对象要素线";
            btn12_1.ShowText = true;
            btn12_1.ToolTip = "将CAD的线转化为C3D要素线";
            btn12_1.Size = RibbonItemSize.Standard;
            btn12_1.LargeImage = LoadImage(Resources.sourceC3D32);
            btn12_1.Image = LoadImage(Resources.sourceC3D16);
            btn12_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn12_1.ShowImage = true;
            btn12_1.CommandParameter = "_AeccCreateFeatureLines ";
            btn12_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn12_2 = new RibbonButton();
            btn12_2.Text = "自创要素线";
            btn12_2.ShowText = true;
            btn12_2.ToolTip = "用户自己创建要素线";
            btn12_2.Size = RibbonItemSize.Standard;
            btn12_2.LargeImage = LoadImage(Resources.sourceC3D32);
            btn12_2.Image = LoadImage(Resources.sourceC3D16);
            btn12_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn12_2.ShowImage = true;
            btn12_2.CommandParameter = "_AeccDrawFeatureLine ";
            btn12_2.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn12 = new RibbonSplitButton();
            btn12.Text = "要素线";
            btn12.ShowText = true;
            btn12.ShowImage = true;
            btn12.IsSplit = true;
            btn12.Size = RibbonItemSize.Standard;
            btn12.IsSynchronizedWithCurrentItem = true;
            btn12.Items.Add(btn12_1);
            btn12.Items.Add(btn12_2);
            #endregion

            #region 引用纵断面的命令
            RibbonButton btn13_1 = new RibbonButton();
            btn13_1.Text = "曲面纵断面";
            btn13_1.ShowText = true;
            btn13_1.ToolTip = "将CAD的线转化为C3D要素线";
            btn13_1.Size = RibbonItemSize.Standard;
            btn13_1.LargeImage = LoadImage(Resources.sourceC3D32);
            btn13_1.Image = LoadImage(Resources.sourceC3D16);
            btn13_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn13_1.ShowImage = true;
            btn13_1.CommandParameter = "_AeccCreateProfileFromSurface ";
            btn13_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn13_2 = new RibbonButton();
            btn13_2.Text = "自创纵断面";
            btn13_2.ShowText = true;
            btn13_2.ToolTip = "用户自己创建纵断面，如疏浚底高程、堤顶高程";
            btn13_2.Size = RibbonItemSize.Standard;
            btn13_2.LargeImage = LoadImage(Resources.sourceC3D32);
            btn13_2.Image = LoadImage(Resources.sourceC3D16);
            btn13_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn13_2.ShowImage = true;
            btn13_2.CommandParameter = "_AeccCreateProfileLayout ";
            btn13_2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn13_3 = new RibbonButton();
            btn13_3.Text = "纵断面图";
            btn13_3.ShowText = true;
            btn13_3.ToolTip = "创建摆放纵断面【线】的纵断面图";
            btn13_3.Size = RibbonItemSize.Standard;
            btn13_3.LargeImage = LoadImage(Resources.sourceC3D32);
            btn13_3.Image = LoadImage(Resources.sourceC3D16);
            btn13_3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn13_3.ShowImage = true;
            btn13_3.CommandParameter = "_AeccCreateProfileView ";
            btn13_3.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn13 = new RibbonSplitButton();
            btn13.Text = "纵断面";
            btn13.ShowText = true;
            btn13.ShowImage = true;
            btn13.IsSplit = true;
            btn13.Size = RibbonItemSize.Standard;
            btn13.IsSynchronizedWithCurrentItem = true;
            btn13.Items.Add(btn13_1);
            btn13.Items.Add(btn13_2);
            btn13.Items.Add(btn13_3);
            #endregion


            #region 路线button1
            RibbonButton btn1_0 = new RibbonButton();
            btn1_0.Text = "路线CAD";
            btn1_0.ShowText = true;
            btn1_0.ToolTip = "提取路线的原始CAD线";
            btn1_0.Size = RibbonItemSize.Standard;
            btn1_0.LargeImage = LoadImage(Resources.cad32);
            btn1_0.Image = LoadImage(Resources.cad16);
            btn1_0.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1_0.ShowImage = true;
            btn1_0.CommandParameter = "shiw-genAlign_polyline ";
            btn1_0.CommandHandler = new adskCommandHandlder();

            RibbonButton btn1_1 = new RibbonButton();
            btn1_1.Text = "路线csv";
            btn1_1.ShowText = true;
            btn1_1.ToolTip = "根据起始桩号提取控制点坐标坐标之间的线类型";
            btn1_1.Size = RibbonItemSize.Standard;
            btn1_1.LargeImage = LoadImage(Resources.TINpoints32);
            btn1_1.Image = LoadImage(Resources.TINpoints16);
            btn1_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1_1.ShowImage = true;
            btn1_1.CommandParameter = "shiw-exportAlignmentInfo ";
            btn1_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn1_2 = new RibbonButton();
            btn1_2.Text = "要素线csv";
            btn1_2.ShowText = true;
            btn1_2.ToolTip = "提取要素线的三维坐标csv";
            btn1_2.Size = RibbonItemSize.Standard;
            btn1_2.LargeImage = LoadImage(Resources.TINpoints32);
            btn1_2.Image = LoadImage(Resources.TINpoints16);
            btn1_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1_2.ShowImage = true;
            btn1_2.CommandParameter = "shiw-exportFeatureLine ";
            btn1_2.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn1 = new RibbonSplitButton();
            btn1.Text = "路线";
            btn1.ShowText = true;
            btn1.ShowImage = true;
            btn1.IsSplit = true;
            btn1.Size = RibbonItemSize.Standard;
            btn1.IsSynchronizedWithCurrentItem = true;
            btn1.Items.Add(btn1_0);
            btn1.Items.Add(btn1_1);
            btn1.Items.Add(btn1_2);
            #endregion

            //create button2
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "多段线";
            btn2.ShowText = true;
            btn2.ToolTip = " ";
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.station2xyz32);
            btn2.Image = LoadImage(Resources.station2xyz16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowText = true;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-drawPL ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create button3
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "纵断平行线";
            btn3.ShowText = true;
            btn3.ToolTip = "直接绘制一条纵断面的平行线，适用于绘制平台线 ";
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.parallel32);
            btn3.Image = LoadImage(Resources.parallel16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-offsetProfile ";
            btn3.CommandHandler = new adskCommandHandlder();

            //create button3
            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "深泓线";
            btn4.ShowText = true;
            btn4.ToolTip = "根据曲面和路线计算 深泓线与滩脊线";
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.thalweg32);
            btn4.Image = LoadImage(Resources.thalweg16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowImage = true;
            btn4.CommandParameter = "shiw-gen-thalweg ";
            btn4.CommandHandler = new adskCommandHandlder();

            //create button4
            RibbonButton btn0 = new RibbonButton();
            btn0.Text = " ";
            btn0.ShowText = true;
            btn0.ToolTip = "";
            btn0.Size = RibbonItemSize.Standard;
            //btn4.LargeImage = LoadImage(Resources.parallel32);
            //btn4.Image = LoadImage(Resources.parallel16);
            btn0.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn0.ShowImage = true;
            btn0.CommandParameter = "";
            btn0.CommandHandler = new adskCommandHandlder();

            //create RibbonRowPanel1
            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn12);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn13);
            row1.Items.Add(new RibbonRowBreak());

            RibbonRowPanel row2 = new RibbonRowPanel();
            row2.Items.Add(btn4);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn2);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn3);
            row2.Items.Add(new RibbonRowBreak());

            ribPanelSource.Items.Add(btn11);
            ribPanelSource.Items.Add(row1);
            ribPanelSource.Items.Add(row2);
        }//addPanel3
        #endregion

        #region pannel4：横断面
        private static void addPanel4(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "横断面";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            #region 装配、疏浚、堤坝
            RibbonButton btn13_1 = new RibbonButton();
            btn13_1.Text = "创建\n装配";
            btn13_1.ShowText = true;
            btn13_1.ToolTip = "创建C3D装配";
            btn13_1.Size = RibbonItemSize.Large;
            btn13_1.LargeImage = LoadImage(Resources.assembly32);
            btn13_1.Image = LoadImage(Resources.assembly16);
            btn13_1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn13_1.ShowImage = true;
            btn13_1.CommandParameter = "_AeccCreateAssembly ";
            btn13_1.CommandHandler = new adskCommandHandlder();

            //create button7
            RibbonButton btn13_2 = new RibbonButton();
            btn13_2.Text = "疏浚";
            btn13_2.ShowText = true;
            btn13_2.ToolTip = " ";
            btn13_2.Size = RibbonItemSize.Large;
            btn13_2.LargeImage = LoadImage(Resources.drege32);
            btn13_2.Image = LoadImage(Resources.drege16);
            btn13_2.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn13_2.ShowImage = true;
            btn13_2.CommandParameter = "shiw-goto-DregeAssembly ";
            btn13_2.CommandHandler = new adskCommandHandlder();

            //create button8
            RibbonButton btn13_3 = new RibbonButton();
            btn13_3.Text = "堤坝";
            btn13_3.ShowText = true;
            btn13_3.ToolTip = "使用中交上航院定制的《堤坝BIM设计软件》进行堤坝类复杂结构设计";
            btn13_3.Size = RibbonItemSize.Large;
            btn13_3.LargeImage = LoadImage(Resources.EBIM32);
            btn13_3.Image = LoadImage(Resources.EBIM16);
            btn13_3.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn13_3.ShowText = true;
            btn13_3.ShowImage = true;
            btn13_3.CommandParameter = "shiw-goto-EBIM ";
            btn13_3.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn13 = new RibbonSplitButton();
            btn13.Text = "装配";
            btn13.ShowText = true;
            btn13.ShowImage = true;
            btn13.IsSplit = true;
            btn13.Size = RibbonItemSize.Large;
            btn13.IsSynchronizedWithCurrentItem = true;
            btn13.LargeImage = LoadImage(Resources.assembly32);
            btn13.Image = LoadImage(Resources.assembly16);
            btn13.Items.Add(btn13_1);
            btn13.Items.Add(btn13_2);
            btn13.Items.Add(btn13_3);
            #endregion

            #region 道路、采样线、横断面
            RibbonButton btn14_1 = new RibbonButton();
            btn14_1.Text = "道路";
            btn14_1.ShowText = true;
            btn14_1.ToolTip = "创建C3D道路";
            btn14_1.Size = RibbonItemSize.Standard;
            btn14_1.LargeImage = LoadImage(Resources.sourceC3D32);
            btn14_1.Image = LoadImage(Resources.sourceC3D16);
            btn14_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn14_1.ShowImage = true;
            btn14_1.CommandParameter = "_AeccCreateCorridor ";
            btn14_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn14_2 = new RibbonButton();
            btn14_2.Text = "采样线";
            btn14_2.ShowText = true;
            btn14_2.ToolTip = "创建C3D采样线";
            btn14_2.Size = RibbonItemSize.Standard;
            btn14_2.LargeImage = LoadImage(Resources.sourceC3D32);
            btn14_2.Image = LoadImage(Resources.sourceC3D16);
            btn14_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn14_2.ShowImage = true;
            btn14_2.CommandParameter = "_AeccCreateSampleLines ";
            btn14_2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn14_21 = new RibbonButton();
            btn14_21.Text = "采样线";
            btn14_21.ShowText = true;
            btn14_21.ToolTip = "自定义C3D采样线，折点处为角平分线";
            btn14_21.Size = RibbonItemSize.Standard;
            btn14_21.LargeImage = LoadImage(Resources.spline32);
            btn14_21.Image = LoadImage(Resources.spline16);
            btn14_21.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn14_21.ShowImage = true;
            btn14_21.CommandParameter = "shiw-gen-spLines ";
            btn14_21.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn14 = new RibbonSplitButton();
            btn14.Text = "采样线";
            btn14.ShowText = true;
            btn14.ShowImage = true;
            btn14.IsSplit = true;
            btn14.Size = RibbonItemSize.Standard;
            btn14.IsSynchronizedWithCurrentItem = true;
            btn14.LargeImage = LoadImage(Resources.spline32);
            btn14.Image = LoadImage(Resources.spline16);
            btn14.Items.Add(btn14_2);
            btn14.Items.Add(btn14_21);



            RibbonButton btn11_1 = new RibbonButton();
            btn11_1.Text = "单断面";
            btn11_1.ShowText = true;
            btn11_1.ToolTip = "创建单张横断面图";
            btn11_1.Size = RibbonItemSize.Standard;
            btn11_1.LargeImage = LoadImage(Resources.sourceC3D32);
            btn11_1.Image = LoadImage(Resources.sourceC3D16);
            btn11_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn11_1.ShowImage = true;
            btn11_1.CommandParameter = "_AeccCreateSectionView ";
            btn11_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn11_2 = new RibbonButton();
            btn11_2.Text = "多断面";
            btn11_2.ShowText = true;
            btn11_2.ToolTip = "创建多张横断面图";
            btn11_2.Size = RibbonItemSize.Standard;
            btn11_2.LargeImage = LoadImage(Resources.sourceC3D32);
            btn11_2.Image = LoadImage(Resources.sourceC3D16);
            btn11_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn11_2.ShowImage = true;
            btn11_2.CommandParameter = "_AeccCreateMultipleSectionView ";
            btn11_2.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn11 = new RibbonSplitButton();
            btn11.Text = "横断面图";
            btn11.ShowText = true;
            btn11.ShowImage = true;
            btn11.IsSplit = true;
            btn11.Size = RibbonItemSize.Standard;
            btn11.IsSynchronizedWithCurrentItem = true;
            btn11.LargeImage = LoadImage(Resources.sourceC3D16);
            btn11.Image = LoadImage(Resources.sourceC3D32);
            btn11.Items.Add(btn11_1);
            btn11.Items.Add(btn11_2);
            #endregion

            //create button0
            RibbonButton btn0 = new RibbonButton();
            btn0.Text = "平均滩面";
            btn0.ShowText = true;
            btn0.ToolTip = "提取某桩号间的平均滩面，输出为dxf文件";
            btn0.Size = RibbonItemSize.Standard;
            btn0.LargeImage = LoadImage(Resources.average32);
            btn0.Image = LoadImage(Resources.average16);
            btn0.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn0.ShowImage = true;
            btn0.CommandParameter = "shiw-exportAverageSurface ";
            btn0.CommandHandler = new adskCommandHandlder();

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "批改图高";
            btn1.ShowText = true;
            btn1.ToolTip = "批量修改横断面图的高程";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.changeSectionViewHeights32);
            btn1.Image = LoadImage(Resources.changeSectionViewHeights16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-change-SectionView-Heights ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button2
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "横断面线";
            btn2.ShowText = true;
            btn2.ToolTip = "获取指定【横断面图】内的任意线信息，导出为点文件（.csv）与dxf文件（.dxf）";
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.sectionPoints32);
            btn2.Image = LoadImage(Resources.sectionPoints16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowText = true;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-get-Section-Points ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create button3 
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "断面分装";
            btn3.ShowText = true;
            btn3.ToolTip = "把横断面自动分解装入指定大小的图框";
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.installFrame32);
            btn3.Image = LoadImage(Resources.installFrame16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowText = true;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-install-frame ";
            btn3.CommandHandler = new adskCommandHandlder();

            //create button4
            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "批装图框";
            btn4.ShowText = true;
            btn4.ToolTip = "根据《断面分装》结果，套图框。可自动编排图号增量和总量";
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.shiwframe32);
            btn4.Image = LoadImage(Resources.shiwframe16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowText = true;
            btn4.ShowImage = true;
            btn4.CommandParameter = "shiw-put-shiwframe ";
            btn4.CommandHandler = new adskCommandHandlder();

            //create button5
            RibbonButton btn5 = new RibbonButton();
            btn5.Text = "断面图片";
            btn5.ShowText = true;
            btn5.ToolTip = "批量导出断面图图片，JPG格式";
            btn5.Size = RibbonItemSize.Standard;
            btn5.LargeImage = LoadImage(Resources.sectionJPG32);
            btn5.Image = LoadImage(Resources.sectionJPG16);
            btn5.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn5.ShowText = true;
            btn5.ShowImage = true;
            btn5.CommandParameter = "shiw-export-section-JPG ";
            btn5.CommandHandler = new adskCommandHandlder();

            //create button6
            RibbonButton btn6 = new RibbonButton();
            btn6.Text = " ";
            btn6.ShowText = true;
            btn6.ToolTip = " ";
            btn6.Size = RibbonItemSize.Standard;
            //btn6.LargeImage = LoadImage(Resources.average32);
            //btn6.Image = LoadImage(Resources.average16);
            btn6.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn6.ShowText = true;
            btn6.ShowImage = true;
            btn6.CommandParameter = " ";
            btn6.CommandHandler = new adskCommandHandlder();

            //create RibbonRowPanel3
            //RibbonRowPanel row3 = new RibbonRowPanel();
            //row3.Items.Add(btn13_1);
            //row3.Items.Add(new RibbonRowBreak());
            //row3.Items.Add(btn13_2);
            //row3.Items.Add(new RibbonRowBreak());
            //row3.Items.Add(btn13_3);
            //row3.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel4
            RibbonRowPanel row4 = new RibbonRowPanel();
            row4.Items.Add(btn14_1);
            row4.Items.Add(new RibbonRowBreak());
            row4.Items.Add(btn14);
            row4.Items.Add(new RibbonRowBreak());
            row4.Items.Add(btn11);
            row4.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel1
            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn0);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());

            //create RibbonRowPanel1
            RibbonRowPanel row2 = new RibbonRowPanel();
            row2.Items.Add(btn5);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn3);
            row2.Items.Add(new RibbonRowBreak());
            row2.Items.Add(btn4);
            row2.Items.Add(new RibbonRowBreak());

            ribPanelSource.Items.Add(btn13);
            ribPanelSource.Items.Add(row4);
            ribPanelSource.Items.Add(row1);
            ribPanelSource.Items.Add(row2);

        }//addPanel4
        #endregion

        #region pannel5：工程量
        private static void addPanel5(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "工程量";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "提取";
            btn1.ShowText = true;
            btn1.ToolTip = "将C3D的道路按(材质与面代码)生成材质列表，以便后续计算工程量\n注意：只提取SAC里shapecodes的第一个值，且均为结构类型";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.shiwAddMaterial32);
            btn1.Image = LoadImage(Resources.shiwAddMaterial16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-addMaterialList ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button3
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "转换";
            btn3.ShowText = true;
            btn3.ToolTip = "将《体积报告》Select Material.xsl模板生成的excel文件，转化为可读性较高的总表excel文件";
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.excel32);
            btn3.Image = LoadImage(Resources.excel16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-read-Volume-xls ";
            btn3.CommandHandler = new adskCommandHandlder();

            //create button2
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "";
            btn2.ShowText = true;
            btn2.ToolTip = "";
            btn2.Size = RibbonItemSize.Standard;
            //btn2.LargeImage = LoadImage(Resources.shiwAddMaterial32);
            //btn2.Image = LoadImage(Resources.shiwAddMaterial16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowImage = true;
            btn2.CommandParameter = " ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create RibbonRowPanel1
            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn3);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            ribPanelSource.Items.Add(row1);

            //ribPanelSource.Items.Add(btn1);
            //ribPanelSource.Items.Add(btn3);
        }//addPanel5
        #endregion

        #region pannel7：施工进度
        private static void addPanel7(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "施工进度";
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "标准\n模板";
            btn1.ShowText = true;
            btn1.ToolTip = "第1步：生成标准的shiw施工进度表，以供下一步使用。生成前必须具备道路模型，采样线，面编码等元素。";
            btn1.Size = RibbonItemSize.Large;
            btn1.LargeImage = LoadImage(Resources.step1_squre32);
            btn1.Image = LoadImage(Resources.step1_squre16);
            btn1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn1.ShowText = true;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-CPlan-excel ";
            btn1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "进度\n采样线";
            btn2.ToolTip = "第2步：根据完善后的《shiw施工进度表》，生成对应的采样线编组";
            btn2.ShowToolTipOnDisabled = true;
            btn2.IsToolTipEnabled = true;
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.step2_transparent_circle32);
            btn2.Image = LoadImage(Resources.step2_transparent_circle16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowText = true;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-CPlan-sampleLines ";
            btn2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "进度\n分块表";
            btn3.ToolTip = "第3步：根据采样线，生成对应的结构分块表";
            btn3.ShowToolTipOnDisabled = true;
            btn3.IsToolTipEnabled = true;
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.step3_transparent_circle32);
            btn3.Image = LoadImage(Resources.step3_transparent_circle16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowText = true;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-CPlan-matLists ";
            btn3.CommandHandler = new adskCommandHandlder();

            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "BRIEF\n切片";
            btn4.ToolTip = "第4步：根据结构分块表，生成BRIEF标准格式文件";
            btn4.ShowToolTipOnDisabled = true;
            btn4.IsToolTipEnabled = true;
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.step4_transparent_circle32);
            btn4.Image = LoadImage(Resources.step4_transparent_circle16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowText = true;
            btn4.ShowImage = true;
            btn4.CommandParameter = "shiw-CPlan-BIMsection ";
            btn4.CommandHandler = new adskCommandHandlder();


            RibbonSplitButton btn = new RibbonSplitButton();
            btn.Text = "施工\n进度";
            btn.ShowText = true;
            btn.ShowImage = true;
            btn.IsSplit = true;
            btn.Size = RibbonItemSize.Large;
            btn.IsSynchronizedWithCurrentItem = true;
            btn.Items.Add(btn1);
            btn.Items.Add(btn2);
            btn.Items.Add(btn3);
            btn.Items.Add(btn4);

            ribPanelSource.Items.Add(btn);
        }//addPanel_login
        #endregion

        #region pannel8：CFD
        private static void addPanel8(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "CFD";
            ribPanelSource.Id = "shiwBIM_CFD";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button1 欧拉场转拉格朗日场
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "粒子";
            btn1.ShowText = true;
            btn1.ToolTip = "将港航所提供的欧拉场结果转换为拉格朗日场 ";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.cfd32);
            btn1.Image = LoadImage(Resources.cfd16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-exportCFDLagrange ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button2 欧拉场转拉格朗日场
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "浓度场";
            btn2.ShowText = true;
            btn2.ToolTip = "将浓度场转化为标准格式 ";
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.cfd32);
            btn2.Image = LoadImage(Resources.cfd16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-exportCFDpotency ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create button3 坐标转换
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "转坐标";
            btn3.ShowText = true;
            btn3.ToolTip = "将常规格式转化为wgs84-墨卡托 ";
            btn3.Size = RibbonItemSize.Standard;
            btn3.LargeImage = LoadImage(Resources.cfd32);
            btn3.Image = LoadImage(Resources.cfd16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-exchangeCoords ";
            btn3.CommandHandler = new adskCommandHandlder();

            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn3);
            row1.Items.Add(new RibbonRowBreak());

            ribPanelSource.Items.Add(row1);
        }//addPanel8
        #endregion

        #region pannel10：河演
        private static void addPanel10(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "河演";
            ribPanelSource.Id = "shiwBIM_River";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button1 白化边界导出
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "白化边";
            btn1.ShowText = true;
            btn1.ToolTip = "导出曲面的内外边界 ";
            btn1.Size = RibbonItemSize.Standard;
            btn1.LargeImage = LoadImage(Resources.offsetProfile32);
            btn1.Image = LoadImage(Resources.offsetProfile16);
            btn1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-exportBoundaries ";
            btn1.CommandHandler = new adskCommandHandlder();

            //create button2 预留
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "";
            btn2.ShowText = true;
            btn2.ToolTip = "预留 ";
            btn2.Size = RibbonItemSize.Standard;
            //btn2.LargeImage = LoadImage(Resources.cfd32);
            //btn2.Image = LoadImage(Resources.cfd16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowImage = true;
            btn2.CommandParameter = "shiw-blank ";
            btn2.CommandHandler = new adskCommandHandlder();

            //create button3 预留
            RibbonButton btn3 = new RibbonButton();
            btn3.Text = "";
            btn3.ShowText = true;
            btn3.ToolTip = "预留 ";
            btn3.Size = RibbonItemSize.Standard;
            //btn3.LargeImage = LoadImage(Resources.cfd32);
            //btn3.Image = LoadImage(Resources.cfd16);
            btn3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3.ShowImage = true;
            btn3.CommandParameter = "shiw-blank ";
            btn3.CommandHandler = new adskCommandHandlder();

            RibbonRowPanel row1 = new RibbonRowPanel();
            row1.Items.Add(btn1);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn3);
            row1.Items.Add(new RibbonRowBreak());

            ribPanelSource.Items.Add(row1);
        }//addPanel10
        #endregion

        #region pannel6：导出
        private static void addPanel6(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "导出";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            //create button1
            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "BRIEF\n";
            btn1.ShowText = true;
            btn1.ToolTip = "将C3D的道路导入.brf文件";
            btn1.Size = RibbonItemSize.Large;
            btn1.LargeImage = LoadImage(Resources.export32);
            btn1.Image = LoadImage(Resources.export16);
            btn1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-BIMsection ";
            btn1.CommandHandler = new adskCommandHandlder();

            RibbonRowPanel row1 = new RibbonRowPanel();
            RibbonButton btn2 = new RibbonButton();
            btn2.Text = "CAD";
            btn2.ToolTip = "导出AutoCAD";
            btn2.ShowToolTipOnDisabled = true;
            btn2.IsToolTipEnabled = true;
            btn2.Size = RibbonItemSize.Standard;
            btn2.LargeImage = LoadImage(Resources.cad32);
            btn2.Image = LoadImage(Resources.cad16);
            btn2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn2.ShowText = true;
            btn2.ShowImage = true;
            btn2.CommandParameter = "_EXPORTC3DDRAWING ";
            btn2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn3_1 = new RibbonButton();
            btn3_1.Text = "表XLS";
            btn3_1.ToolTip = "导出EXCEL";
            btn3_1.ShowToolTipOnDisabled = true;
            btn3_1.IsToolTipEnabled = true;
            btn3_1.Size = RibbonItemSize.Standard;
            btn3_1.LargeImage = LoadImage(Resources.excel32);
            btn3_1.Image = LoadImage(Resources.excel16);
            btn3_1.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3_1.ShowText = true;
            btn3_1.ShowImage = true;
            btn3_1.CommandParameter = "shiw-export-Tablexls ";
            btn3_1.CommandHandler = new adskCommandHandlder();

            RibbonButton btn3_2 = new RibbonButton();
            btn3_2.Text = "图XLS";
            btn3_2.ToolTip = "导出EXCEL";
            btn3_2.ShowToolTipOnDisabled = true;
            btn3_2.IsToolTipEnabled = true;
            btn3_2.Size = RibbonItemSize.Standard;
            btn3_2.LargeImage = LoadImage(Resources.excel32);
            btn3_2.Image = LoadImage(Resources.excel16);
            btn3_2.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3_2.ShowText = true;
            btn3_2.ShowImage = true;
            btn3_2.CommandParameter = "shiw-export-CADxls ";
            btn3_2.CommandHandler = new adskCommandHandlder();

            RibbonButton btn3_3 = new RibbonButton();
            btn3_3.Text = "全景";
            btn3_3.ToolTip = "将CAD元素导出为csv格式，可直接导入全景平台";
            btn3_3.ShowToolTipOnDisabled = true;
            btn3_3.IsToolTipEnabled = true;
            btn3_3.Size = RibbonItemSize.Standard;
            btn3_3.LargeImage = LoadImage(Resources.BIM32);
            btn3_3.Image = LoadImage(Resources.BIM16);
            btn3_3.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn3_3.ShowText = true;
            btn3_3.ShowImage = true;
            btn3_3.CommandParameter = "shiw-export-CAD2GBI ";
            btn3_3.CommandHandler = new adskCommandHandlder();

            RibbonSplitButton btn3 = new RibbonSplitButton();
            btn3.Text = "XLS";
            btn3.ShowText = true;
            btn3.ShowImage = true;
            btn3.IsSplit = true;
            btn3.Size = RibbonItemSize.Standard;
            btn3.IsSynchronizedWithCurrentItem = true;
            btn3.LargeImage = LoadImage(Resources.excel32);
            btn3.Image = LoadImage(Resources.excel16);
            btn3.Items.Add(btn3_1);
            btn3.Items.Add(btn3_2);
            btn3.Items.Add(btn3_3);

            RibbonButton btn4 = new RibbonButton();
            btn4.Text = "DXF";
            btn4.ToolTip = "导出DXF2010文件";
            btn4.ShowToolTipOnDisabled = true;
            btn4.IsToolTipEnabled = true;
            btn4.Size = RibbonItemSize.Standard;
            btn4.LargeImage = LoadImage(Resources.dxf32);
            btn4.Image = LoadImage(Resources.dxf16);
            btn4.Orientation = System.Windows.Controls.Orientation.Horizontal;
            btn4.ShowText = true;
            btn4.ShowImage = true;
            btn4.CommandParameter = "_AecExportToAutoCAD2010Dxf ";
            btn4.CommandHandler = new adskCommandHandlder();

            row1.Items.Add(btn4);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn2);
            row1.Items.Add(new RibbonRowBreak());
            row1.Items.Add(btn3);
            //row1.Items.Add(new RibbonRowBreak());

            ribPanelSource.Items.Add(btn1);
            ribPanelSource.Items.Add(row1);


        }//addPanel6
        #endregion

        #region pannel9：视频教程
        private static void addPanel9(RibbonTab ribTab)
        {
            //create the panel source
            RibbonPanelSource ribPanelSource = new RibbonPanelSource();
            ribPanelSource.Title = "帮助";
            ribPanelSource.Id = "shiwBIM_help";

            //create the panel
            RibbonPanel ribPanel = new RibbonPanel();
            ribPanel.Source = ribPanelSource;
            ribTab.Panels.Add(ribPanel);

            RibbonButton btn1 = new RibbonButton();
            btn1.Text = "在线\n教程";
            btn1.ShowText = true;
            btn1.ToolTip = @"在线教程列表：-
《shiwBIM基础教程 - Civil3D》：https://www.bilibili.com/video/av78727216
《shiwBIM工具集 - Civil3D - 01高程点处理》：https://www.bilibili.com/video/av78721552
《shiwBIM工具集 - Civil3D - 02曲面》：https://www.bilibili.com/video/av78727426
《shiwBIM工具集 - Civil3D - 03轴线纵断面》：https://www.bilibili.com/video/av78727662
《shiwBIM工具集 - Civil3D - 04横断面》：https://www.bilibili.com/video/av78727778
《shiwBIM工具集 - Civil3D - 04横断面 - 疏浚》：https://www.bilibili.com/video/av78728022
《shiwBIM工具集 - Civil3D - 05工程量》：https://www.bilibili.com/video/av78728136";
            btn1.Size = RibbonItemSize.Large;
            btn1.LargeImage = LoadImage(Resources.tutorial32);
            btn1.Image = LoadImage(Resources.tutorial16);
            btn1.Orientation = System.Windows.Controls.Orientation.Vertical;
            btn1.ShowImage = true;
            btn1.CommandParameter = "shiw-help ";
            btn1.CommandHandler = new adskCommandHandlder();

            ribPanelSource.Items.Add(btn1);
        }//addPanel8
        #endregion

        public static BitmapImage LoadImage(System.Drawing.Bitmap bitmap)
        {
            System.IO.MemoryStream MS = new System.IO.MemoryStream();
            bitmap.Save(MS, System.Drawing.Imaging.ImageFormat.Png);
            System.Windows.Media.Imaging.BitmapImage bitImage = new System.Windows.Media.Imaging.BitmapImage();
            bitImage.BeginInit();
            bitImage.StreamSource = MS;
            bitImage.EndInit();
            return bitImage;
        }//LoadImage

    }//class ribbon

}//namespace
