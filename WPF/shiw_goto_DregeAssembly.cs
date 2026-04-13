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
using Autodesk.Civil.Runtime;

namespace shiw_C3D.WPF
{
    public partial class shiw_goto_DregeAssembly : Form
    {
        List<ObjectId> codeStyleIds = new List<ObjectId>();//代码样式集合
        List<ObjectId> assemblyStyleIds = new List<ObjectId>();//代码样式集合
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;
        Point3d assembly_center_Pt = new Point3d();

        public shiw_goto_DregeAssembly()
        {
            InitializeComponent();
        }// shiw_install_frame()

        public shiw_goto_DregeAssembly(Database db, CivilDocument civDoc, Editor ed)
        {
            InitializeComponent();
            
            if (db == null || civDoc == null|| ed==null)
            {
                DialogResult result = MessageBox.Show("No Database<function:shiw_goto_DregeAssembly>", "Warning", 
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            m_db = db;
            m_civDoc = civDoc;
            m_ed = ed;
        }//shiw_goto_DregeAssembly(Database db, CivilDocument civDoc)

        private void shiw_goto_DregeAssembly_Load(object sender, EventArgs e)
        {
            cmbox_assemblyType.Items.Add("一级坡");
            cmbox_assemblyType.Items.Add("二级坡");
            cmbox_assemblyType.SelectedIndex = 0;

            CodeSetStyleCollection cds = m_civDoc.Styles.CodeSetStyles;
            int i = 0;
            bool hasIt = false;
            foreach (ObjectId cdid in cds)
            {
                CodeSetStyle cd = commandHandler.GetOpenObject<CodeSetStyle>(m_db, cdid);
                codeStyleIds.Add(cdid);
                cbx_codeStyle.Items.Add(cd.Name);

                if (cd.Name.Contains("疏浚"))
                {
                    cbx_codeStyle.SelectedIndex = i;
                    hasIt = true;
                }
                    
                i = i + 1;
            }
            if (hasIt == false) cbx_codeStyle.SelectedIndex = 0;

            AssemblyStyleCollection asbs = m_civDoc.Styles.AssemblyStyles;
            i = 0;
            foreach (ObjectId asbid in asbs)
            {
                AssemblyStyle cd = commandHandler.GetOpenObject<AssemblyStyle>(m_db, asbid);
                assemblyStyleIds.Add(asbid);
                //cbx_codeStyle.Items.Add(cd.Name);

                //if (cd.Name.Contains("疏浚"))
                //    cbx_codeStyle.SelectedIndex = i;

                i = i + 1;
            }

        }//shiw_goto_DregeAssembly_Load

        //更新数据
        private void cmbox_assemblyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbox_assemblyType.SelectedIndex == 0)
            {
                //更换为一级坡
            }
            else if (cmbox_assemblyType.SelectedIndex == 1)
            {
                //更换为二级坡
            }

        }//cmbox_assemblyType_SelectedIndexChanged

        //代码样式集
        private void cbx_codeStyle_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        //退出
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'疏浚BIM设计标准横断面'操作");
        }

        //生成按钮
        private void btn_ok_Click(object sender, EventArgs e)
        {
            string subAssemblyName = "";
            string commonPath = System.Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string atcFilePath = "";
            string itemId = "";

            #region【1】确定装配类型
            if (cmbox_assemblyType.SelectedIndex == 0)
            {
                //更换为一级坡
                subAssemblyName = "shiwChannel1";
                atcFilePath = commonPath + "\\Autodesk\\C3D 2016\\chs\\Imported Tools\\疏浚BIM工具V1.5\\shiwC.atc";
                itemId = "731660b7-a4ce-4c14-a5bd-4b2ad173dc10";
            }
            else if (cmbox_assemblyType.SelectedIndex == 1)
            {
                //更换为二级坡
                subAssemblyName = "shiwChannel2";
                atcFilePath = commonPath + "\\Autodesk\\C3D 2016\\chs\\Imported Tools\\疏浚BIM工具V2.0\\shiwChannel22016.atc";
                itemId = "7B166DB9-67E8-4A2A-B18B-CC5916E71014";
            }
            #endregion

            #region【2】载入SubAssembly
            Point3d location = new Point3d(0, 0, 0);
            ObjectId q_SubassemblyId;
            q_SubassemblyId = m_civDoc.SubassemblyCollection.ImportSubassembly(subAssemblyName, atcFilePath, itemId, location);
            #endregion

            #region【3】点选装配Assembly摆放点
            PromptPointOptions userInputDouble = new PromptPointOptions("\n点选装配摆放点");
            userInputDouble.AllowArbitraryInput = false;
            PromptPointResult userInputDoubleRst = m_ed.GetPoint(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            assembly_center_Pt = userInputDoubleRst.Value;
            #endregion

            #region【4】创建Assembly
            //摆放Assembly，并获取id
            string assemblyName = "疏浚装配" + DateTime.Now.ToString("_yyyyMMdd_HHMMss");
            
            ObjectId newAssemblyId = ObjectId.Null;
            ObjectId styleId = ObjectId.Null;
            ObjectId codeSetStyleId = ObjectId.Null;

            if(codeStyleIds.Count !=0)
                codeSetStyleId = codeStyleIds[cbx_codeStyle.SelectedIndex];
            
            if (assemblyStyleIds.Count != 0)
                styleId = assemblyStyleIds[0];

            //newAssemblyId = m_civDoc.AssemblyCollection.Add(assemblyName, AssemblyType.Other, assembly_center_Pt);

            if (styleId != ObjectId.Null || codeSetStyleId != ObjectId.Null)
            {
                newAssemblyId = m_civDoc.AssemblyCollection.Add(assemblyName, 
                                                                AssemblyType.Other, 
                                                                assembly_center_Pt, 
                                                                styleId, 
                                                                codeSetStyleId);
            }
            #endregion

            #region 【5】把SubAssembly载入Assembly，并修改参数
            Subassembly q_Subassembly;
            Assembly q_Assembly;

            using (Transaction tr = HostApplicationServices.WorkingDatabase.TransactionManager.StartTransaction())
            {
                q_Subassembly = tr.GetObject(q_SubassemblyId, OpenMode.ForWrite) as Subassembly;
                //q_Subassembly2 = tr.GetObject(q_SubassemblyId2, OpenMode.ForWrite) as Subassembly;

                //ParamDoubleCollection q_Parameters;
                //q_Parameters = q_Subassembly.ParamsDouble;
                //for (int i = 0; i < q_Parameters.Count - 1; i++)
                //{
                //    if (q_Parameters[i].DisplayName == "509")
                //        q_Parameters[i].Value = 5;
                //}

                q_Assembly = tr.GetObject(newAssemblyId, OpenMode.ForWrite) as Assembly;
                q_Assembly.AddSubassembly(q_Subassembly.Id);
                //q_Assembly.InsertSubassemblyAfter(q_Subassembly2.Id, q_Subassembly.Points[3]);

                tr.Commit();
            }
            #endregion

            Close();
            m_ed.WriteMessage("\n完成'疏浚BIM横断面摆放'操作");            
        }//btn_ok_Click


    }
}
