using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Windows;
using System.Collections;
using shiw_C3D.Ribbon;
using shiw_C3D.Handler;
using shiw_C3D.WPF;
using System.Data;
using Autodesk.AutoCAD.Colors;
using System.Windows.Forms;
using Shiw.Widget.ProgressBar;
using System.IO;
using System.Diagnostics;
using netDxf;
using Autodesk.Civil.Settings;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using shiw_C3D.Properties;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.Customization;
using Autodesk.Civil;
using SHIWAuthorization.Cryptography;
//using Autodesk.AECC.Interop.Ui<domain>; domain = Land, Roadway, Pipe, or Survey
//COM的使用： http://help.autodesk.com/view/CIV3D/2016/ENU/?guid=GUID-DD447A5A-DF8B-4905-8BFC-4CBFA1C7C121

namespace shiw_C3D
{
    public class commands : IExtensionApplication
    {
        //Civil Info
        Document doc;
        Database db;
        Editor ed;
        CivilDocument civDoc;

        //COM info
        //string m_sAcadProdID = "AutoCAD.Application";
        //string m_sAeccAppProgId = "AeccXUiLand.AeccApplication.10.5";
        //string docInfo;

        #region IExtensionApplication Members
        public void Initialize()
        {
            Autodesk.Windows.ComponentManager.ItemInitialized += new EventHandler<RibbonItemEventArgs>(ComponentManager_ItemInitialized);
            //throw new NotImplementedException();

        }

        public void Terminate()
        {
            //throw new NotImplementedException();
        }

        public void ComponentManager_ItemInitialized(Object sender, RibbonItemEventArgs e)
        {

            CustomizationSection cs;
            string mainCuiFile = (string)Autodesk.AutoCAD.ApplicationServices.Application.GetSystemVariable("MENUNAME");
            mainCuiFile += ".cuix";
            cs = new CustomizationSection(mainCuiFile);

            if (ComponentManager.Ribbon != null)
            {
                shiwRibbon.createShiwRibbon();
                ComponentManager.ItemInitialized -= new EventHandler<RibbonItemEventArgs>(ComponentManager_ItemInitialized);
            }
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            auth.VersionUpdate(System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
            auth.setUpdate_Delegate(shiwRibbon.refreshLogin);
        }

        #endregion

        #region 增加面板"shiw_addRibbon"
        [CommandMethod("shiwRibbon")]
        public void shiw_addRibbon()
        {
            shiwRibbon.createShiwRibbon();

        }
        #endregion

        #region 【空命令】，用于预留按钮""
        [CommandMethod(" ")]
        public void shiw_blank()
        {
            GetCivilObject();
            ed.WriteMessage("\n命令行为空，返回~");
        }
        #endregion



        #region 【用户】shiw-user登录
        [CommandMethod("shiw-user")]
        public void shiw_user()
        {
            GetCivilObject();
            //shiw_registerFrm form = new shiw_registerFrm(); ;
            //Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            auth.Login();
            //试用版用户：1李锐、2卢晓东、3胡伟、4许文星、5于康康、6黄恺 20180528
            //试用版用户：1王飞、2鲁平泉 20180621
            //试用版用户：1晏宜兴、2陈懿强、3黄晔卉、4高削、5疏浚小女孩 201809061
        }
        #endregion



        #region 【高程】shiw-transfer-Block2Text块转文本
        [CommandMethod("shiw-transfer-Block2Text")]
        public void shiw_transfer_Block2Text()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-块转文本");
                GetCivilObject();
                transferBlock2Text();
            }
            //RegisterManger registerManger = RegisterManger.getInstance("");
            //if (registerManger.is_active())
            //{
            //    GetCivilObject();
            //    transferBlock2Text();
            //}
        }
        public void transferBlock2Text()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加块参照";
            pointEntitySelection.MessageForRemoval = "删除块参照";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "INSERT")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            PromptIntegerOptions blockZStandardin = new PromptIntegerOptions("\n块参照以表面值<0>还是以属性Z值<1>为准");
            blockZStandardin.AllowNegative = false;
            blockZStandardin.AllowZero = true;
            blockZStandardin.DefaultValue = 0;
            PromptIntegerResult blockZStandard = ed.GetInteger(blockZStandardin);

            if (pointEntityRst.Value.GetObjectIds().Count() > 5000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'块转文本'任务！");
                    return;
                }
            }

            string shiwLayer_rvsPoint_ok = "01shiw高程点_块转文本_成功";
            string shiwLayer_rvsPoint_xx = "01shiw高程点_块转文本_失败";
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_ok, 3);//绿色
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_xx, 1);// 红色

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();
                //BlockTableRecord acBlkTblRec = m_trans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                //01遍历运行
                int suceesItemCount = 0;
                int failItemCount = 0;
                foreach (ObjectId pointEntityId in pointEntityRst.Value.GetObjectIds())
                {
                    BlockReference blkRef = commandHandler.GetOpenObject<BlockReference>(db, pointEntityId);
                    //BlockTableRecord btr =  commandHandler.GetOpenObject<BlockTableRecord>(db,blkRef.BlockTableRecord)
                    //ed.WriteMessage(vbLf + "块名称: " + btr.Name)
                    //btr.Dispose()
                    //foreach( ObjectId attId As  in attCol)
                    //{   Dim attRef As AttributeReference = CType(m_trans.GetObject(attId, OpenMode.ForRead), AttributeReference);
                    //    ed.WriteMessage("Tag: " + attRef.Tag + " String: " + attRef.TextString + " 插入点: " + blkRef.Position.ToString());
                    //}
                    if (blockZStandard.Value == 1) //按照属性Z值
                    {
                        try
                        {
                            using (DBText acText = new DBText())
                            {
                                acText.TextStyleId = cadHandler.shiwFontId(db);
                                acText.Layer = shiwLayer_rvsPoint_ok;
                                acText.Position = blkRef.Position;
                                acText.TextString = blkRef.Position.Z.ToString();
                                acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 4); //青色
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            suceesItemCount = suceesItemCount + 1;
                        }
                        catch
                        {
                            using (DBText acText = new DBText())
                            {
                                acText.TextStyleId = cadHandler.shiwFontId(db);
                                acText.Layer = shiwLayer_rvsPoint_xx;
                                acText.Position = blkRef.Position;
                                acText.WidthFactor = 1.0;
                                acText.TextString = "块提取z属性失败";
                                acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 1); //红色
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            failItemCount = failItemCount + 1;
                        }
                    }
                    else if (blockZStandard.Value == 0) //按照块表面文字
                    {
                        AttributeCollection attCol = blkRef.AttributeCollection;
                        if (attCol.Count == 1)//1个属性值，代表高程点
                        {
                            AttributeReference blockAtt = commandHandler.GetOpenObject<AttributeReference>(db, attCol[0]);
                            try
                            {
                                using (DBText acText = new DBText())
                                {
                                    acText.TextStyleId = cadHandler.shiwFontId(db);
                                    acText.Layer = shiwLayer_rvsPoint_ok;
                                    acText.Position = blkRef.Position;
                                    acText.TextString = blockAtt.TextString;
                                    acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 4); //青色
                                    acBlkTblRec.AppendEntity(acText);
                                    m_trans.AddNewlyCreatedDBObject(acText, true);
                                }
                                suceesItemCount = suceesItemCount + 1;
                            }
                            catch
                            {
                                using (DBText acText = new DBText())
                                {
                                    acText.TextStyleId = cadHandler.shiwFontId(db);
                                    acText.Layer = shiwLayer_rvsPoint_xx;
                                    acText.Position = blkRef.Position;
                                    acText.WidthFactor = 1.0;
                                    acText.TextString = "块提取z属性失败";
                                    acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 1); //红色
                                    acBlkTblRec.AppendEntity(acText);
                                    m_trans.AddNewlyCreatedDBObject(acText, true);
                                }
                                failItemCount = failItemCount + 1;
                            }
                        }
                        //else if (attCol.Count == 2)//2个表示可能是整数+小数的组合
                        //{
                        //    AttributeReference blockAtt1 = commandHandler.GetOpenObject<AttributeReference>(db, attCol[0]);
                        //    AttributeReference blockAtt2 = commandHandler.GetOpenObject<AttributeReference>(db, attCol[1]);
                        //    try
                        //    {
                        //        using (DBText acText = new DBText())
                        //        {
                        //            acText.TextStyleId = ebimHandler.shiwFontId();
                        //            acText.Layer = shiwLayer_rvsPoint_ok;
                        //            acText.Position = blkRef.Position;
                        //            string textvalue = blockAtt1.TextString + "." + blockAtt2.TextString;
                        //            acText.TextString = textvalue;
                        //            acText.Color = Color.FromColorIndex(ColorMethod.ByAci, 4); //青色
                        //            acBlkTblRec.AppendEntity(acText);
                        //            m_trans.AddNewlyCreatedDBObject(acText, true);
                        //        }
                        //        suceesItemCount = suceesItemCount + 1;
                        //    }
                        //    catch
                        //    {
                        //        using (DBText acText = new DBText())
                        //        {
                        //            acText.TextStyleId = ebimHandler.shiwFontId();
                        //            acText.Layer = shiwLayer_rvsPoint_xx;
                        //            acText.Position = blkRef.Position;
                        //            acText.WidthFactor = 1.0;
                        //            acText.TextString = "块提取z属性失败";
                        //            acText.Color = Color.FromColorIndex(ColorMethod.ByAci, 1); //红色
                        //            acBlkTblRec.AppendEntity(acText);
                        //            m_trans.AddNewlyCreatedDBObject(acText, true);
                        //        }
                        //        failItemCount = failItemCount + 1;
                        //    }
                        //}
                        else if (attCol.Count == 0)
                        {
                            using (DBText acText = new DBText())
                            {
                                acText.TextStyleId = cadHandler.shiwFontId(db);
                                TextStyleTable st = m_trans.GetObject(acText.TextStyleId, OpenMode.ForRead) as TextStyleTable;
                                acText.Layer = shiwLayer_rvsPoint_xx;
                                acText.Position = blkRef.Position;
                                acText.WidthFactor = 1.0;
                                acText.TextString = "块无文本值";
                                acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 1); //红色
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            failItemCount = failItemCount + 1;
                            continue;
                        }
                        else
                        {
                            using (DBText acText = new DBText())
                            {
                                acText.TextStyleId = cadHandler.shiwFontId(db);
                                acText.Layer = shiwLayer_rvsPoint_xx;
                                acText.Position = blkRef.Position;
                                acText.WidthFactor = 1.0;
                                acText.TextString = "块有多个属性值，无法转换";
                                acText.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 1); //红色
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            failItemCount = failItemCount + 1;
                            continue;
                        }//if-else-属性值分类
                    }//if-else-表面值-属性值 
                    else
                    { }
                }

                m_trans.Commit();
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "个点成功（位于图层:01shiw高程点_块转文本_成功 ）;\n" +
                                                 failItemCount.ToString() + "个点失败（位于图层: 01shiw高程点_块转文本_失败）。\n" +
                                                 "请注意核查！！！\n";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
            }
        }
        #endregion

        #region 【高程】shiw-reverse-textPointElevation面值取反
        [CommandMethod("shiw-reverse-textPointElevation")]
        public void shiw_reverse_textPointElevation()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-面值取反1");
                GetCivilObject();
                reverseTextPtElevation();
            }
        }
        public void reverseTextPtElevation()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加文本对象";
            pointEntitySelection.MessageForRemoval = "删除文本对象";
            TypedValue[] filterList = new TypedValue[]
                {
                new TypedValue((int)DxfCode.Start, "TEXT")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            if (pointEntityRst.Value.GetObjectIds().Count() > 10000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'面值取反'任务！");
                    return;
                }
            }

            string shiwLayer_rvsPoint_ok = "02shiw高程点_取反_成功";
            string shiwLayer_rvsPoint_xx = "02shiw高程点_取反_失败";
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_ok, 3);//绿色
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_xx, 1);// 红色

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();
                //BlockTableRecord acBlkTblRec = m_trans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                //01遍历运行
                int suceesItemCount = 0;
                int failItemCount = 0;
                foreach (ObjectId pointEntityId in pointEntityRst.Value.GetObjectIds())
                {
                    //m_Editor.WriteMessage(vbLf + "读取点：" + pointEntityId.ToString);
                    BlockReference blkRef = commandHandler.GetOpenObject<BlockReference>(db, pointEntityId);

                    DBText txtPoint = commandHandler.GetOpenObject<DBText>(db, pointEntityId);
                    string pointString = txtPoint.TextString;
                    try
                    {
                        double pointvalue = Convert.ToDouble(pointString);
                        string reversePointString = (pointvalue * -1.0).ToString();
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_ok;
                            acText.Position = new Point3d(txtPoint.Position.X, txtPoint.Position.Y, pointvalue * -1.0);
                            acText.Height = txtPoint.Height;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.TextString = reversePointString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        suceesItemCount = suceesItemCount + 1;
                    }
                    catch
                    {
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_xx;
                            acText.Height = txtPoint.Height * 1.0;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.Position = txtPoint.Position;
                            acText.TextString = txtPoint.TextString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        failItemCount = failItemCount + 1;
                    }
                }

                m_trans.Commit();
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "个点成功（位于图层:02shiw高程点_取反_成功）;\n" +
                                                 failItemCount.ToString() + "个点失败（位于图层:02shiw高程点_取反_失败）。\n" +
                                                 "请注意核查！！！\n";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
            }
        }
        #endregion

        #region 【高程】shiw-change-textPointElevation面值加减
        [CommandMethod("shiw-change-textPointElevation")]
        public void shiw_change_textPointElevation()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-面值加减");
                GetCivilObject();
                changeTextPointElevation();
            }
        }
        public void changeTextPointElevation()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加文本对象";
            pointEntitySelection.MessageForRemoval = "删除文本对象";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "TEXT")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            //01用户输入
            PromptDoubleOptions upDownValueIn = new PromptDoubleOptions("\n整体偏移数值<0>（如向上5m为5，向下0.1m为-0.1）");
            upDownValueIn.AllowNegative = true;
            upDownValueIn.AllowZero = true;
            upDownValueIn.DefaultValue = 0.0;
            PromptDoubleResult upDownValue = ed.GetDouble(upDownValueIn);

            if (pointEntityRst.Value.GetObjectIds().Count() > 5000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'面值加减'任务！");
                    return;
                }
            }

            string shiwLayer_rvsPoint_ok = "03shiw高程点_加减_成功";
            string shiwLayer_rvsPoint_xx = "03shiw高程点_加减_失败";
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_ok, 3);//绿色
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_xx, 1);// 红色

            //02遍历运行
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();
                //BlockTableRecord acBlkTblRec = m_trans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                int suceesItemCount = 0;
                int failItemCount = 0;
                foreach (ObjectId pointEntityId in pointEntityRst.Value.GetObjectIds())
                {
                    //m_Editor.WriteMessage(vbLf + "读取点：" + pointEntityId.ToString);
                    BlockReference blkRef = commandHandler.GetOpenObject<BlockReference>(db, pointEntityId);

                    DBText txtPoint = commandHandler.GetOpenObject<DBText>(db, pointEntityId);
                    string pointString = txtPoint.TextString;
                    try
                    {
                        double pointvalue = Convert.ToDouble(pointString);
                        string reversePointString = (pointvalue + upDownValue.Value).ToString();
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_ok;
                            acText.Position = new Point3d(txtPoint.Position.X, txtPoint.Position.Y, pointvalue + upDownValue.Value);
                            acText.Height = txtPoint.Height;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.TextString = reversePointString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        suceesItemCount = suceesItemCount + 1;
                    }
                    catch
                    {
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_xx;
                            acText.Height = txtPoint.Height * 1.0;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.Position = txtPoint.Position;
                            acText.TextString = txtPoint.TextString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        failItemCount = failItemCount + 1;
                    }
                }

                m_trans.Commit();
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "个点成功（位于图层:03shiw高程点_加减_成功）;\n" +
                                                 failItemCount.ToString() + "个点失败（位于图层:03shiw高程点_加减_失败）。\n" +
                                                 "请注意核查！！！\n";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
            }
        }
        #endregion

        #region 【高程】shiw-equal-textPoint-zValue2Real属性归位
        [CommandMethod("shiw-equal-textPoint-zValue2Real")]
        public void shiw_equal_textPoint_zValue2Real()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-属性归位");
                GetCivilObject();
                EqualTextPointZValue2Real();
            }
        }
        public void EqualTextPointZValue2Real()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加文本对象";
            pointEntitySelection.MessageForRemoval = "删除文本对象";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "TEXT")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            if (pointEntityRst.Value.GetObjectIds().Count() > 5000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'属性归位'任务！");
                    return;
                }
            }

            string shiwLayer_rvsPoint_ok = "04shiw高程点_归位_成功";
            string shiwLayer_rvsPoint_xx = "04shiw高程点_归位_失败";
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_ok, 3);//绿色
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_xx, 1);// 红色

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();
                //BlockTableRecord acBlkTblRec = m_trans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                //01遍历运行
                int suceesItemCount = 0;
                int failItemCount = 0;
                foreach (ObjectId pointEntityId in pointEntityRst.Value.GetObjectIds())
                {
                    //m_Editor.WriteMessage(vbLf + "读取点：" + pointEntityId.ToString);
                    BlockReference blkRef = commandHandler.GetOpenObject<BlockReference>(db, pointEntityId);

                    DBText txtPoint = commandHandler.GetOpenObject<DBText>(db, pointEntityId);
                    string pointString = txtPoint.TextString;
                    try
                    {
                        double pz = Convert.ToDouble(pointString);
                        Point3d newP = new Point3d(txtPoint.Position.X, txtPoint.Position.Y, pz);
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_ok;
                            acText.Position = newP;
                            acText.Height = txtPoint.Height;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.TextString = txtPoint.TextString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        suceesItemCount = suceesItemCount + 1;
                    }
                    catch
                    {
                        using (DBText acText = new DBText())
                        {
                            acText.TextStyleId = txtPoint.TextStyleId;
                            acText.Layer = shiwLayer_rvsPoint_xx;
                            acText.Height = txtPoint.Height * 1.0;
                            acText.WidthFactor = txtPoint.WidthFactor;
                            acText.Position = txtPoint.Position;
                            acText.TextString = txtPoint.TextString;
                            acText.Rotation = txtPoint.Rotation;
                            acBlkTblRec.AppendEntity(acText);
                            m_trans.AddNewlyCreatedDBObject(acText, true);
                        }
                        failItemCount = failItemCount + 1;
                    }
                }

                m_trans.Commit();
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "个点成功（位于图层:04shiw高程点_归位_成功）;\n" +
                                                 failItemCount.ToString() + "个点失败（位于图层:04shiw高程点_归位_失败）。\n" +
                                                 "请注意核查！！！\n核查完成后可直接生成三维曲面";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
            }
        }
        #endregion

        #region 【高程】shiw-csv-textPoint文本点输出
        [CommandMethod("shiw-csv-textPoint")]
        public void shiw_csv_textPoint()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-文本点输出");
                GetCivilObject();
                csvTxtPoint();
            }
        }
        public void csvTxtPoint()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加文本对象";
            pointEntitySelection.MessageForRemoval = "删除文本对象";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "TEXT")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            if (pointEntityRst.Value.GetObjectIds().Count() > 30000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'csv文本点'任务！");
                    return;
                }
            }

            string csvPath = Path.GetDirectoryName(db.Filename) + "\\" + Path.GetFileNameWithoutExtension(db.Filename) + "-文本坐标点.csv";
            int suceesItemCount = 0;
            int failItemCount = 0;
            using (StreamWriter sw = new StreamWriter(csvPath, false, System.Text.Encoding.Default))
            {
                sw.WriteLine("序号,X,Y,Z");
                foreach (ObjectId pointEntityId in pointEntityRst.Value.GetObjectIds())
                {
                    DBText txtPoint = commandHandler.GetOpenObject<DBText>(db, pointEntityId);
                    try
                    {
                        double pz = Convert.ToDouble(txtPoint.TextString);
                        Point3d newP = new Point3d(txtPoint.Position.X, txtPoint.Position.Y, pz);
                        suceesItemCount = suceesItemCount + 1;
                        sw.WriteLine(suceesItemCount.ToString() + "," + txtPoint.Position.X.ToString() + "," + txtPoint.Position.Y.ToString() + "," + pz.ToString());
                    }
                    catch
                    {
                        failItemCount = failItemCount + 1;
                    }
                }

            }
            string dia = "转换结束:\n输出" + suceesItemCount.ToString() + "个点;\n未输出" +
                                             failItemCount.ToString() + "个点。\n输出路径：" +
                                             csvPath + "\n" +
                                             "请注意核查！！！";
            DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ed.WriteMessage(dia);
            Process.Start(Path.GetDirectoryName(csvPath));
        }
        #endregion

        #region 【高程】shiw-align-TextPoint2Line万点归一
        [CommandMethod("shiw-align-TextPoint2Line")]
        public void shiw_align_TextPoint2Line()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-万点归一");
                GetCivilObject();
                alignTextPtLine();
            }
        }
        public void alignTextPtLine()
        {
            PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
            pointEntitySelection.MessageForAdding = "添加高程文本点和采样线";
            pointEntitySelection.MessageForRemoval = "删除高程文本点或者采样线";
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
            PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
            if (pointEntityRst.Status != PromptStatus.OK) return;

            PromptDoubleOptions tolerIn = new PromptDoubleOptions("\n点到直线的最大距离(m)<0.5>");
            tolerIn.AllowNegative = false;
            tolerIn.AllowZero = true;
            tolerIn.DefaultValue = 0.5;
            PromptDoubleResult toler = ed.GetDouble(tolerIn);

            if (pointEntityRst.Value.GetObjectIds().Count() > 5000)
            {
                DialogResult result1 = MessageBox.Show("源数量过大，耗时较长...\n是否继续?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result1 == DialogResult.Cancel)
                {
                    ed.WriteMessage("退出'万点归一'任务！");
                    return;
                }
            }
            List<ObjectId> txtListIds = new List<ObjectId>();
            List<ObjectId> lineListIds = new List<ObjectId>();
            string errorMsg = "";
            int errorI = 0;

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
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
                                errorMsg = errorMsg + "测线" + errorI + "的节点超过2个，其起点为：" + pl.StartPoint + "\n";
                            }
                        }
                    }
                    //ed.WriteMessage(vbLf + "归一线：" + EntityId.ToString + "总量：" + lineListIds.Count.ToString)
                }
                ed.WriteMessage("\n选择完毕，其中文本点：" + txtListIds.Count.ToString() + "个，归一线" + lineListIds.Count.ToString() + "条。");
                ed.UpdateScreen();

                if (txtListIds.Count == 0 || lineListIds.Count == 0)
                {
                    MessageBox.Show("\n点或线的个数为0，不能继续执行，退出", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ed.WriteMessage("\n点或线的个数为0，不能继续执行，退出");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(errorMsg))
                {
                    ed.WriteMessage("\n归一线存在以下问题：\n" + errorMsg + "请注意修正！");
                    MessageBox.Show("归一线存在以下问题：\n" + errorMsg + "请注意修正！", "Information", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }

            string shiwLayer_rvsPoint_ok = "05shiw高程点_万点归一_成功";
            cadHandler.create_new_layer(db, ed, shiwLayer_rvsPoint_ok, 3);//绿色

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);

                //01遍历运行
                int suceesItemCount = 0;
                //int failItemCount = 0;

                for (int i = 0; i < txtListIds.Count; i = i + 1)
                {
                    DBText txtOb = commandHandler.GetOpenObject<DBText>(db, txtListIds[i]);
                    //ed.WriteMessage(vbLf + "大循环文本点" + i.ToString + " 值：" + txtOb.TextString);
                    Circle txtCircle = new Circle();
                    txtCircle.Center = new Point3d(txtOb.Position.X, txtOb.Position.Y, 0);
                    txtCircle.Radius = toler.Value;
                    //acBlkTblRec.AppendEntity(txtCircle);
                    //m_trans.AddNewlyCreatedDBObject(txtCircle, true);
                    for (int j = 0; j < lineListIds.Count; j = j + 1)
                    {
                        //Curve lineOb = commandHandler.GetOpenObject<Curve>(db, lineListIds[j]);
                        //Point3dCollection lineObStretchPts = new Point3dCollection();
                        //lineOb.GetStretchPoints(lineObStretchPts);

                        Object ob = m_trans.GetObject(lineListIds[j], OpenMode.ForRead);
                        if (ob.GetType() == typeof(Polyline))
                        {
                            Polyline ply = commandHandler.GetWriteObject<Polyline>(db, lineListIds[j]);
                            ply.Closed = false;

                        }

                        Curve lineOb = commandHandler.GetOpenObject<Curve>(db, lineListIds[j]);
                        Line new2DLine = new Line(new Point3d(lineOb.StartPoint.X, lineOb.StartPoint.Y, 0),
                                               new Point3d(lineOb.EndPoint.X, lineOb.EndPoint.Y, 0));//必须都是高程为0

                        //if (lineOb.Closed == true)
                        //{
                        //    int nStrPt = lineObStretchPts.Count;
                        //    if (nStrPt >= 2)
                        //    {
                        //        new2DLine = new Line(new Point3d(lineObStretchPts[0].X, lineObStretchPts[0].Y, 0),
                        //                    new Point3d(lineObStretchPts[nStrPt - 1].X, lineObStretchPts[nStrPt - 1].Y, 0));//必须都是高程为0
                        //    }
                        //    else
                        //    {
                        //        continue;
                        //    }
                        //}
                        //else
                        //{
                        //    new2DLine = new Line(new Point3d(lineOb.StartPoint.X, lineOb.StartPoint.Y, 0),
                        //                            new Point3d(lineOb.EndPoint.X, lineOb.EndPoint.Y, 0));//必须都是高程为0
                        //}

                        //ed.WriteMessage(vbLf + "小循环直线" + j.ToString + " 值：" + lineOb.ToString)

                        Point3dCollection insctPts0 = new Point3dCollection();
                        Point3dCollection insctPts = new Point3dCollection();
                        new2DLine.IntersectWith(txtCircle, Intersect.ExtendBoth, insctPts0, IntPtr.Zero, IntPtr.Zero);//改为ExtendBoth，允许直线延长相交，看是否有两个点
                        new2DLine.IntersectWith(txtCircle, Intersect.OnBothOperands, insctPts, IntPtr.Zero, IntPtr.Zero);//改为OnBothOperands，为了避免点与很远的直线延长线相交
                        //ed.WriteMessage(vbLf + "相交点：" + insctPts.Count.ToString)

                        Point3d alignPoint;
                        if (insctPts0.Count == 1 && insctPts.Count == 1)//相切
                        {
                            alignPoint = insctPts[0];
                            using (DBText acText = new DBText())
                            {
                                acText.Layer = shiwLayer_rvsPoint_ok;
                                acText.Position = new Point3d(alignPoint.X, alignPoint.Y, txtOb.Position.Z);
                                acText.Height = txtOb.Height;
                                acText.WidthFactor = txtOb.WidthFactor;
                                acText.TextString = txtOb.TextString;
                                acText.TextStyleId = txtOb.TextStyleId;
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            suceesItemCount = suceesItemCount + 1;
                        }
                        else if (insctPts0.Count == 2 && insctPts.Count == 1)//端部有一个交点，点圆与直线只相交一半
                        {
                            alignPoint = new Point3d((insctPts0[0].X + insctPts0[1].X) * 0.5, (insctPts0[0].Y + insctPts0[1].Y) * 0.5, (insctPts0[0].Z + insctPts0[1].Z) * 0.5);
                            using (DBText acText = new DBText())
                            {
                                acText.Layer = shiwLayer_rvsPoint_ok;
                                acText.Position = new Point3d(alignPoint.X, alignPoint.Y, txtOb.Position.Z);
                                acText.Height = txtOb.Height;
                                acText.WidthFactor = txtOb.WidthFactor;
                                acText.TextString = txtOb.TextString;
                                acText.TextStyleId = txtOb.TextStyleId;
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            suceesItemCount = suceesItemCount + 1;
                        }
                        else if (insctPts.Count == 2)//直线内部有两个交点
                        {
                            alignPoint = new Point3d((insctPts[0].X + insctPts[1].X) * 0.5, (insctPts[0].Y + insctPts[1].Y) * 0.5, (insctPts[0].Z + insctPts[1].Z) * 0.5);
                            using (DBText acText = new DBText())
                            {
                                acText.Layer = shiwLayer_rvsPoint_ok;
                                acText.Position = new Point3d(alignPoint.X, alignPoint.Y, txtOb.Position.Z);
                                acText.Height = txtOb.Height;
                                acText.WidthFactor = txtOb.WidthFactor;
                                acText.TextString = txtOb.TextString;
                                acText.TextStyleId = txtOb.TextStyleId;
                                acBlkTblRec.AppendEntity(acText);
                                m_trans.AddNewlyCreatedDBObject(acText, true);
                            }
                            suceesItemCount = suceesItemCount + 1;
                        }
                        else
                        {
                            //Using acText As DBText = New DBText()
                            //    acText.Layer = shiwLayer_rvsPoint_xx
                            //   acText.Position = txtOb.Position
                            //    acText.Height = txtOb.Height
                            //    acText.WidthFactor = txtOb.WidthFactor
                            //    acText.TextString = txtOb.TextString
                            //    acText.TextStyleId = txtOb.TextStyleId
                            //    acBlkTblRec.AppendEntity(acText)
                            //    m_trans.AddNewlyCreatedDBObject(acText, True)
                            //End Using
                            continue;
                        }
                    }

                }

                m_trans.Commit();
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "次成功（位于图层:05shiw高程点_万点归一_成功）;\n一个点可能投影于多条线上" +
                                                 "\n请注意核查！！！";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
            }
        }
        #endregion

        #region 【高程】shiw-rotate-riverMP内河疏浚点线旋正
        [CommandMethod("shiw-rotate-riverMP")]
        public void shiw_rotate_riverMP()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-内河疏浚点线旋正");
                GetCivilObject();
                shiw_gen_rotate_riverMP form = new shiw_gen_rotate_riverMP(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        //没有按钮的功能
        #region 【高程】shiw_gen_eleText 导入高程点
        [CommandMethod("shiw-gen-eleText")]
        public void shiw_gen_eleText()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-导入点");
                GetCivilObject();

                #region【1】设置路径
                OpenFileDialog sf = new OpenFileDialog();
                sf.Filter = "CSV文件|*.csv|所有文件|*.*";
                sf.AddExtension = true;
                sf.Title = "打开文件";
                string path = "";
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    path = sf.FileName;
                }
                #endregion

                #region【2】读取文件
                TextReader reader1 = File.OpenText(path);
                string currentLine1;
                Point3dCollection pts = new Point3dCollection();

                while ((currentLine1 = reader1.ReadLine()) != null)
                {
                    string[] mm = Regex.Split(currentLine1.Trim(), "\\s+|,", RegexOptions.IgnoreCase);//以空格分割
                    pts.Add(new Point3d(double.Parse(mm[0]), double.Parse(mm[1]), double.Parse(mm[2])));
                }
                reader1.Close();
                #endregion

                #region【3】绘制
                foreach (Point3d pt in pts)
                {
                    cadHandler.gen_TextZ(db, doc,pt,"0",(short)1);
                }
                ed.Regen();
                #endregion
            }



        }
        #endregion

        #region 【高程】shiw_export_textStation 导入高程点的桩号
        [CommandMethod("shiw-export-textStation")]
        public void shiw_export_textStation()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("高程-导入桩号");
                GetCivilObject();

                #region【1】选择文本
                PromptSelectionOptions pointEntitySelection = new PromptSelectionOptions();
                pointEntitySelection.MessageForAdding = "选择文本";
                pointEntitySelection.MessageForRemoval = "删除文本";
                TypedValue[] filterList = new TypedValue[]
                    {
                new TypedValue((int)DxfCode.Start, "TEXT")
                    };
                SelectionFilter filterType = new SelectionFilter(filterList);
                PromptSelectionResult pointEntityRst = ed.GetSelection(pointEntitySelection, filterType);
                if (pointEntityRst.Status != PromptStatus.OK) return;
                ObjectId[] ids = pointEntityRst.Value.GetObjectIds();
                if (ids.Count() == 0) return;
                #endregion

                #region【2】选择路线
                PromptEntityOptions peo = new PromptEntityOptions("选择附近的路线:");
                peo.SetRejectMessage("\n请选择附近的路线(Profile)");
                peo.AddAllowedClass(typeof(Alignment), true);
                PromptEntityResult per = ed.GetEntity(peo);

                ObjectId aligmentId = ObjectId.Null;
                if (per.Status == PromptStatus.OK)
                    aligmentId = per.ObjectId;
                else
                    return;

                Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(db, aligmentId);
                if (oAlignment == null) return;
                #endregion

                #region【3】设置路径
                SaveFileDialog sf = new SaveFileDialog();
                sf.Filter = "Excel文件|*.xlsx|所有文件|*.*";
                sf.AddExtension = true;
                sf.Title = "保存文件";
                string filename = "";
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    filename = sf.FileName;
                }
                #endregion

                #region【4】形成数据表
                if (filename == "")
                {
                    ed.WriteMessage("\n文件名为空");
                    return;
                }

                System.Data.DataTable dt1 = new System.Data.DataTable("数据表格");
                dt1.Columns.Add("序号");
                dt1.Columns.Add("测量值");
                dt1.Columns.Add("桩号");
                dt1.Columns.Add("偏移量");
                dt1.Columns.Add("坐标x");
                dt1.Columns.Add("坐标y");
                dt1.Columns.Add("坐标z");

                int suceesItemCount = 0;
                int failItemCount = 0;
                using (Transaction m_trans = db.TransactionManager.StartTransaction())
                {
                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                    DataRow dataRow = null;

                    foreach (ObjectId pointEntityId in ids)
                    {
                        BlockReference blkRef = commandHandler.GetOpenObject<BlockReference>(db, pointEntityId);
                        DBText txtPoint = commandHandler.GetOpenObject<DBText>(db, pointEntityId);
                        string pointString = txtPoint.TextString;
                        try
                        {
                            //double pointvalue = Convert.ToDouble(pointString);
                            double station = 0.0;
                            double offset = 0.0;
                            oAlignment.StationOffset(txtPoint.Position.X, txtPoint.Position.Y,ref station,ref offset);

                            suceesItemCount = suceesItemCount + 1;
                            dataRow = dt1.NewRow();
                            dataRow[0] = suceesItemCount;
                            dataRow[1] = pointString;
                            dataRow[2] = station;
                            dataRow[3] = offset;
                            dataRow[4] = txtPoint.Position.X ;
                            dataRow[5] = txtPoint.Position.Y;
                            dataRow[6] = txtPoint.Position.Z;
                            dt1.Rows.Add(dataRow); 
                        }
                        catch
                        {
                            failItemCount = failItemCount + 1;
                        }
                    }

                    m_trans.Commit();

                }
                #endregion

                #region【5】导出
                FileInfo f = new FileInfo(filename);
                string newFileName = filename;
                if (dt1.Rows.Count > 0)
                {
                    newFileName = f.Directory + "//" + Path.GetFileNameWithoutExtension(filename) + f.Extension;
                    IOHandler.NPOI_export_Datatable2EXCEL(dt1, newFileName);
                }
                #endregion

                #region【6】提示
                string dia = "转换结束:\n" + suceesItemCount.ToString() + "个点成功，"+ failItemCount.ToString() + "个点失败；"+ 
                             "\n输出路径为：" + newFileName +"。 请注意核查！！！\n";
                DialogResult result = MessageBox.Show(dia, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ed.WriteMessage(dia);
                #endregion
            }



        }
        #endregion





        #region 【曲面】shiw-reverse-surfaceColor-Elevation高程颜色翻转
        [CommandMethod("shiw-reverse-surfaceColor-Elevation")]
        public void shiw_reverse_surfaceColor_Elevation()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-高程颜色翻转");
                GetCivilObject();
                shiw_gen_elevationBanding form = new shiw_gen_elevationBanding(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }


        #endregion

        #region ****暂时删除*****【曲面】shiw-generate-SampleLine-ElevationPoint采样线布点
        [CommandMethod("shiw-generate-SampleLine-ElevationPoint")]
        public void shiw_generate_SampleLine_ElevationPoint()
        {
            ed.WriteMessage("版本迭代，暂未更新。请联系BIM研究室8051");
            //    GetCivilObject()
            //Try
            //    '选择采样线
            //    Dim surfaceSelection As PromptEntityOptions = New PromptEntityOptions（vbLf + “选择源曲面”）
            //    surfaceSelection.SetRejectMessage（vbLf + “只能选择曲面，请重新选择”）
            //    surfaceSelection.AddAllowedClass（GetType(TinSurface), True）
            //    surfaceSelection.AllowNone = True
            //    surfaceSelection.AllowObjectOnLockedLayer = True
            //    Dim surfaceSelectionRst As PromptEntityResult = m_Editor.GetEntity（surfaceSelection）
            //    If surfaceSelectionRst.Status<> PromptStatus.OK Then
            //        m_trans.Commit()
            //        Exit Sub
            //    End If

            //    m_trans = m_Database.TransactionManager.StartTransaction()
            //    Dim userSelectSurface As TinSurface = m_trans.GetObject(surfaceSelectionRst.ObjectId, OpenMode.ForRead)
            //    m_Editor.WriteMessage(vbLf + "所选曲面: " + userSelectSurface.Name)

            //    Dim oneSampleLineSelection As PromptEntityOptions = New PromptEntityOptions（vbLf + “选择一条采样线（程序会自动补全该采样线编组）”）
            //    oneSampleLineSelection.SetRejectMessage（vbLf + “只能选择采样线，请重新选择”）
            //    oneSampleLineSelection.AddAllowedClass（GetType(SampleLine), True）
            //    oneSampleLineSelection.AllowNone = True
            //    oneSampleLineSelection.AllowObjectOnLockedLayer = True
            //    Dim sampleLineSelectionRst As PromptEntityResult = m_Editor.GetEntity（oneSampleLineSelection）
            //    If sampleLineSelectionRst.Status<> PromptStatus.OK Then
            //        m_trans.Commit()
            //        Exit Sub
            //    End If

            //    Dim userSelectSampleLine As SampleLine = m_trans.GetObject(sampleLineSelectionRst.ObjectId, OpenMode.ForRead)
            //    Dim sampleLineGroup As SampleLineGroup = m_trans.GetObject(userSelectSampleLine.GroupId, OpenMode.ForRead)
            //    m_Editor.WriteMessage(vbLf + "采样线所在编组: " + sampleLineGroup.Name)

            //    Dim userInputDouble As PromptDoubleOptions = New PromptDoubleOptions(vbLf + "输入高程点分布间距")
            //    userInputDouble.AllowArbitraryInput = False
            //    userInputDouble.AllowZero = False
            //    userInputDouble.AllowNegative = False
            //    userInputDouble.DefaultValue = 10.0
            //    Dim userInputDoubleRst As PromptDoubleResult = m_Editor.GetDouble(userInputDouble)
            //    If userInputDoubleRst.Status<> PromptStatus.OK Then
            //        m_trans.Commit()
            //        Exit Sub
            //    End If
            //    Dim spotEle_interval As Double = userInputDoubleRst.Value
            //    m_Editor.WriteMessage(vbLf + "间距:” + spotEle_interval.ToString)
            //    m_Editor.WriteMessage(vbLf + "开始布点……”)

            //    Dim surfaceId = userSelectSurface.Id
            //    Dim sampleLineId As ObjectId
            //    'Dim labelStyleId As ObjectId
            //    'Dim markerStyleId As ObjectId

            //    For Each sampleLineId In sampleLineGroup.GetSampleLineIds
            //        m_Editor.WriteMessage(vbLf + "采样线编号：" + sampleLineId.ToString)
            //        Dim sampleLine As SampleLine = m_trans.GetObject(sampleLineId, OpenMode.ForRead)
            //        Dim sampline2CAD As Polyline = GetBasePLine(sampleLine)
            //        Dim sampleLineLength As Double = sampline2CAD.Length
            //        'Dim nInterpPoint As Integer = Int(sampline2CAD.Length / spotEle_interval)
            //        m_Editor.WriteMessage(vbLf + "sampleLine含点数：" + sampline2CAD.NumberOfVertices.ToString + "  长度," + sampleLineLength.ToString)

            //        Dim pnt2d As Point2d = New Point2d(sampline2CAD.StartPoint.X, sampline2CAD.StartPoint.Y)
            //        Try
            //            SurfaceElevationLabel.Create(surfaceId, pnt2d)
            //        Catch
            //        End Try
            //        pnt2d = New Point2d(sampline2CAD.EndPoint.X, sampline2CAD.EndPoint.Y)
            //        Try
            //            SurfaceElevationLabel.Create(surfaceId, pnt2d)
            //        Catch
            //        End Try

            //        Dim dist As Integer = spotEle_interval
            //        While(dist < sampline2CAD.Length)
            //            Dim vertex As Point3d = sampline2CAD.GetPointAtDist(dist)
            //            dist = dist + spotEle_interval
            //            pnt2d = New Point2d(vertex.X, vertex.Y)
            //            Try
            //                SurfaceElevationLabel.Create(surfaceId, pnt2d)
            //            Catch
            //            End Try
            //            'm_Editor.WriteMessage(vbLf + "插值点：" + pnt2d.X.ToString + " ," + pnt2d.Y.ToString)
            //        End While
            //    Next
            //    m_Editor.WriteMessage(vbLf + "成功生成新高程点")
            //Catch e As SystemException
            //    m_Editor.WriteMessage(vbLf + "【失败】无法完成采样线高程标记")
            //End Try

            //m_trans.Commit()
        }
        #endregion

        #region 【曲面】shiw-get-TIN-Information三角网点信息
        [CommandMethod("shiw-get-TIN-Information")]
        public void shiw_get_TIN_Information()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-三角网点信息");
                GetCivilObject();
                shiw_export_TIN_Info form = new shiw_export_TIN_Info(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw-create-Usercontour 用户等高线
        [CommandMethod("shiw-create-Usercontour")]
        public void shiw_create_Usercontour()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-用户等高线");
                GetCivilObject();
                shiw_gen_userContour form = new shiw_gen_userContour(db, doc, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw-gen-settlement-TIN 根据Qep-csv生成沉降曲面
        [CommandMethod("shiw-gen-settlement-TIN")]
        public void shiw_gen_settlement_TIN()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-Qep沉降曲面");
                GetCivilObject();
                shiw_gen_settlementSurface form = new shiw_gen_settlementSurface(db, doc, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw_gen_3Dmean 平均滩面
        [CommandMethod("shiw-gen-3Dmean")]
        public void shiw_gen_3Dmean()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-平均滩面");
                GetCivilObject();
                gen3Dmean();
            }
        }

        public void gen3Dmean()
        {
            //【1】选择曲面
            PromptEntityOptions peo = new PromptEntityOptions("拾取曲面");
            peo.SetRejectMessage("\n选取失败，请重新选择三角网曲面");
            peo.AddAllowedClass(typeof(TinSurface), true);
            PromptEntityResult per = doc.Editor.GetEntity(peo);
            if (per.Status != PromptStatus.OK)
            {
                return;
            }
            else
            {
                using (Transaction tr = doc.TransactionManager.StartTransaction())
                {
                    BlockTable bt = db.BlockTableId.GetObject(OpenMode.ForRead) as BlockTable;
                    BlockTableRecord btr = bt[BlockTableRecord.ModelSpace].GetObject(OpenMode.ForWrite) as BlockTableRecord;
                    Autodesk.Civil.DatabaseServices.Surface sur = commandHandler.GetWriteObject<Autodesk.Civil.DatabaseServices.Surface>(db, per.ObjectId);
                    if (sur is TinVolumeSurface)
                    {
                        ed.WriteMessage("\n所选曲面为【体积曲面】：" + sur.Name + "暂无法计算，请选择常规曲面！本次计算退出。");
                        tr.Commit();
                        return;
                    }
                    else
                    {
                        ed.WriteMessage("\n成功选择曲面，名称为：" + sur.Name + "请继续选择计算边界（多边形）：");
                    }
                    tr.Commit();
                }
            }


            //【2】选择边界
            TypedValue[] tv = new TypedValue[]
               {
                new TypedValue((int)DxfCode.Start,"LWPOLYLINE")
               };
            SelectionFilter sf = new SelectionFilter(tv);
            PromptSelectionResult psr = doc.Editor.GetSelection(sf);
            SelectionSet ss = null;
            if (psr.Status != PromptStatus.OK)
            {
                //return;
            }
            else
            {
                ss = psr.Value;
            }
            

            //【3】计算
            using (Transaction tr = doc.TransactionManager.StartTransaction())
            {
                BlockTable bt = db.BlockTableId.GetObject(OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = bt[BlockTableRecord.ModelSpace].GetObject(OpenMode.ForWrite) as BlockTableRecord;
                TinSurface sur = per.ObjectId.GetObject(OpenMode.ForRead) as TinSurface;

                if (ss == null)
                {
                    ed.WriteMessage("\n整个曲面"+ sur.Name + "的平均值为："
                        + sur.GetGeneralProperties().MeanElevation.ToString("0.000"));
                }
                else
                {
                    foreach (ObjectId id in ss.GetObjectIds())
                    {
                        Polyline pl = id.GetObject(OpenMode.ForRead) as Polyline;
                        Point3dCollection pts = new Point3dCollection();
                        for (int i = 0; i < pl.NumberOfVertices; i++)
                        {
                            pts.Add(pl.GetPoint3dAt(i));
                        }
                        if (pts[0].DistanceTo(pts[pts.Count - 1]) != 0)
                        {
                            pts.Add(pts[0]);
                        }
                        double h = sur.GetBoundedVolumes(pts).Net / pl.Area;
                        Point3d pt1 = pl.GeometricExtents.MaxPoint;
                        Point3d pt2 = pl.GeometricExtents.MinPoint;
                        Point3d pt = pt2 + (pt1 - pt2) / 2;
                        DBText t = new DBText();
                        ed.WriteMessage("\n范围1的平均值为：" + h.ToString("0.000"));
                        t.TextString = "范围1的平均值为：" + h.ToString("0.000");
                        t.Position = pt;
                        t.HorizontalMode = TextHorizontalMode.TextCenter;
                        t.VerticalMode = TextVerticalMode.TextVerticalMid;
                        t.AlignmentPoint = pt;
                        t.Height = 2.5;
                        t.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(Autodesk.AutoCAD.Colors.ColorMethod.ByColor, 1);
                        btr.AppendEntity(t);
                        tr.AddNewlyCreatedDBObject(t, true);
                    }
                }

                tr.Commit();
            }
            ed.WriteMessage("\n三维平均滩面计算完成");
        }
        #endregion




        #region 【曲面】shiw_envelopeSurfacePoints 提取包络面的高程点
        [CommandMethod("shiw-envelopePoints")]
        public void shiw_envelopeSurfacePoints()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-包络面高程点");
                GetCivilObject();
                shiw_export_envelopeSurfacePts form = new shiw_export_envelopeSurfacePts(doc,db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw_reservoir 库容曲线
        [CommandMethod("shiw-reservoir")]
        public void shiw_reservoir()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-库容曲线");
                GetCivilObject();
                shiw_export_reservoir_Volume form = new shiw_export_reservoir_Volume(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw-gen-3Ddrege 三维超挖
        [CommandMethod("shiw-gen-3Ddrege")]
        public void shiw_gen_3Ddrege()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-三维超挖");
                GetCivilObject();
                shiw_gen_3Ddrege form = new shiw_gen_3Ddrege(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw-hatch-cutArea 体积曲面色块打阴影
        [CommandMethod("shiw-hatch-cutArea")]
        public void shiw_hatch_cutArea()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-体积曲面色块打阴影");
                GetCivilObject();
                shiw_draw_hatch_CutArea form = new shiw_draw_hatch_CutArea(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion



        #region 【曲面】shiw_exportCFDLagrange CFD插值
        [CommandMethod("shiw-exportCFDLagrange")]
        public void shiw_exportCFDLagrange()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-CFD插值");
                GetCivilObject();
                shiw_export_CFDLagrange form = new shiw_export_CFDLagrange(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw_exchangeCoord 坐标转换
        [CommandMethod("shiw-exchangeCoords")]
        public void shiw_exchange_Coords()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-坐标转换");
                GetCivilObject();
                shiw_exchangeCoord form = new shiw_exchangeCoord(db, doc, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【曲面】shiw_genthinSurface 曲面疏化
        [CommandMethod("shiw_genThinSurface")]
        public void shiw_genthinSurface()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("曲面-疏化");
                GetCivilObject();
                shiw_gen_thinSurface form = new shiw_gen_thinSurface(doc, db,  civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion


        #region 【路线】shiw-genAlign_polyline路线的CAD多段线
        [CommandMethod("shiw-genAlign_polyline")]
        public void shiw_genAlignPL()
        {
            GetCivilObject();

            #region//【1】选取轴线
            PromptEntityOptions peo = new PromptEntityOptions("拾取轴线:");
            peo.SetRejectMessage("\n请选择路线");
            peo.AddAllowedClass(typeof(Alignment), true);
            PromptEntityResult per = ed.GetEntity(peo);

            ObjectId slcEntityId = ObjectId.Null;
            if (per.Status == PromptStatus.OK)
                slcEntityId = per.ObjectId;
            else
                return;
            #endregion

            Alignment oAlign = commandHandler.GetWriteObject<Alignment>(db, slcEntityId);
            oAlign.GetPolyline();

            MessageBox.Show("成功生成选取路线的多段线，请查看！", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ed.WriteMessage("成功生成选取路线的多段线，请查看！");
            return;
        }
        #endregion

        #region 【路线】shiw-exportAverageSurface生成路线csv
        [CommandMethod("shiw-exportAlignmentInfo")]
        public void shiw_exportAlignmentInfo()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-生成路线csv");
                GetCivilObject();
                shiw_export_Alignment form = new shiw_export_Alignment(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【要素线】shiw-exportFeatureLine生成特征线csv
        [CommandMethod("shiw-exportFeatureLine")]
        public void shiw_exportFeatureLineCSV()
        {
            GetCivilObject();

            #region//【1】选取特征线
            PromptEntityOptions peo = new PromptEntityOptions("拾取特征线:");
            peo.SetRejectMessage("\n请选择特征线");
            peo.AddAllowedClass(typeof(FeatureLine), true);
            PromptEntityResult per = ed.GetEntity(peo);

            ObjectId slcEntityId = ObjectId.Null;
            if (per.Status == PromptStatus.OK)
                slcEntityId = per.ObjectId;
            else
                return;
            #endregion

            FeatureLine oLine = commandHandler.GetWriteObject<FeatureLine>(db, slcEntityId);
            Point3dCollection pt3ds = new Point3dCollection();
            oLine.BaseCurve.GetStretchPoints(pt3ds);

            string newDir = Path.GetDirectoryName(db.Filename) + "\\" + Path.GetFileNameWithoutExtension(db.Filename) 
                + "-要素线-" + oLine.Name + "坐标" + DateTime.Now.ToString("yyyyMMddHHMMss");

            IOHandler.exportXYZ_txt(newDir  + ".csv", pt3ds);
            cadHandler.ExportDXF_single_PLine(pt3ds, newDir  + ".dxf");

            MessageBox.Show("\n导出完毕！导出路径：" + newDir);
            ed.WriteMessage("\n导出完毕！导出路径：" + newDir);
            return;
        }

        #endregion

        #region 【路线】shiw_draw_pl 根据csv或者txt文件生成polyline
        [CommandMethod("shiw-drawPL")]
        public void shiw_draw_pl()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-生成polyline");
                GetCivilObject();
                shiw_draw_PolyLines form = new shiw_draw_PolyLines(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【路线】shiw-offsetProfile 纵断面平行线
        [CommandMethod("shiw-offsetProfile")]
        public void shiw_offsetProfile()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-纵断面平行线");
                GetCivilObject();
                offsetProfile();
                //shiw_offsetProfile form = new shiw_offsetProfile(db, civDoc, ed);
                //Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        public void offsetProfile()
        {
            #region//【1】选取纵断面
            PromptEntityOptions peo = new PromptEntityOptions("拾取拟偏移的纵断面线:");
            peo.SetRejectMessage("\n请选择纵断面中的纵断面线(Profile)");
            peo.AddAllowedClass(typeof(Profile), true);
            PromptEntityResult per = ed.GetEntity(peo);

            ObjectId slcEntityId = ObjectId.Null;
            if (per.Status == PromptStatus.OK)
                slcEntityId = per.ObjectId;
            else
                return;
            #endregion

            #region//【2】设置偏移量
            double userOffset = 0.0;
            PromptDoubleOptions userInputDouble = new PromptDoubleOptions("\n输入偏移量：");
            userInputDouble.AllowArbitraryInput = false;
            PromptDoubleResult userInputDoubleRst = ed.GetDouble(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            userOffset = userInputDoubleRst.Value;
            #endregion

            #region//【3】获取原有断面线的信息
            Profile oProfile = commandHandler.GetWriteObject<Profile>(db, slcEntityId);
            ProfileEntityCollection oEntities = oProfile.Entities;
            ObjectId alignmentId = oProfile.AlignmentId;
            ObjectId layerId = oProfile.LayerId;
            ObjectId styleId = oProfile.StyleId;
            ObjectId labelSetId = civDoc.Styles.LabelSetStyles.ProfileLabelSetStyles[0];//["Standard"];
            if (alignmentId == ObjectId.Null || layerId == ObjectId.Null ||
                styleId == ObjectId.Null || labelSetId == ObjectId.Null ||
                oEntities.Count == 0)
            {
                MessageBox.Show("选择的纵断面线数据有误。\n退出！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ed.WriteMessage("选择的纵断面线数据有误。\n退出！");
                return;
            }
            #endregion

            #region//【4】新建断面线check 重名\可建
            string offsetName = oProfile.Name + "-偏移" + userOffset.ToString("0.000") + "m";
            Alignment align = commandHandler.GetWriteObject<Alignment>(db, alignmentId);
            ObjectIdCollection proIds = align.GetProfileIds();
            foreach (ObjectId id in proIds)
            {
                Profile tempProf = commandHandler.GetOpenObject<Profile>(db, id);
                if (tempProf.Name == offsetName)
                {
                    MessageBox.Show("已存在该纵断面线：【"+ offsetName + "】\n需先在对应'路线'中删除。\n退出！","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    ed.WriteMessage("已存在该纵断面线：【"+ offsetName + "】\n需先在对应'路线'中删除。\n退出！");
                    return;
                }
            }

            ObjectId offsetProfileId = Profile.CreateByLayout(offsetName, alignmentId, layerId, styleId, labelSetId);
            if (offsetProfileId == ObjectId.Null)
            {
                MessageBox.Show("无法新建，未能创建偏移纵断面线。\n退出！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ed.WriteMessage("无法新建，未能创建偏移纵断面线。退出！\n");
                return;
            }
            #endregion

            #region//【5】复制偏移
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Profile offsetProfile = commandHandler.GetWriteObject<Profile>(db, offsetProfileId);
                try
                {
                    //对于地形线要先改成静态的
                    var initialState = oProfile.UpdateMode;
                    if (oProfile.ProfileType == ProfileType.EG)
                    {
                        if(oProfile.UpdateMode == ProfileUpdateType.Dynamic)
                            oProfile.UpdateMode = ProfileUpdateType.Static;//对于现状曲面EG
                    }
                        
                    //复制
                    offsetProfile.CopyFrom(oProfile);
                    offsetProfile.Name = offsetName;

                    //偏移高程
                    foreach (ProfilePVI pvi in offsetProfile.PVIs)
                    {
                        pvi.Elevation = pvi.Elevation + userOffset;
                    }

                    //原来动态的改回动态
                    oProfile.UpdateMode = initialState;
                }
                catch
                {
                }
                tr.Commit();
            }
            #endregion

            ed.WriteMessage("\n 成功创建断面线：" + offsetName + "\n完成任务！");
        }
        #endregion

        #region 【路线】shiw-createProfilefromCAD 将cad图转化为设计纵断面
        [CommandMethod("shiw-createProfilefromCAD")]
        public void shiw_createProfilefromCAD()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-转化纵断面");
                GetCivilObject();
                createProfilefromCAD();
            }
        }
        public void createProfilefromCAD()
        {
            #region//【1】选择纵断面图
            PromptEntityOptions peo = new PromptEntityOptions("拾取拟偏移的纵断面线:");
            peo.SetRejectMessage("\n请选择纵断面中的纵断面线(Profile)");
            peo.AddAllowedClass(typeof(Profile), true);
            PromptEntityResult per = ed.GetEntity(peo);

            ObjectId slcEntityId = ObjectId.Null;
            if (per.Status == PromptStatus.OK)
                slcEntityId = per.ObjectId;
            else
                return;
            #endregion

            #region//【2】选择CAD纵断面
            double userOffset = 0.0;
            PromptDoubleOptions userInputDouble = new PromptDoubleOptions("\n输入偏移量：");
            userInputDouble.AllowArbitraryInput = false;
            PromptDoubleResult userInputDoubleRst = ed.GetDouble(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            userOffset = userInputDoubleRst.Value;
            #endregion

            #region//【3】设置纵断面样式
            Profile oProfile = commandHandler.GetWriteObject<Profile>(db, slcEntityId);
            ProfileEntityCollection oEntities = oProfile.Entities;
            ObjectId alignmentId = oProfile.AlignmentId;
            ObjectId layerId = oProfile.LayerId;
            ObjectId styleId = oProfile.StyleId;
            ObjectId labelSetId = civDoc.Styles.LabelSetStyles.ProfileLabelSetStyles[0];//["Standard"];
            if (alignmentId == ObjectId.Null || layerId == ObjectId.Null ||
                styleId == ObjectId.Null || labelSetId == ObjectId.Null ||
                oEntities.Count == 0)
            {
                MessageBox.Show("选择的纵断面线数据有误。\n退出！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ed.WriteMessage("选择的纵断面线数据有误。\n退出！");
                return;
            }
            #endregion

            #region//【4】新建断面线check 重名\可建
            string offsetName = oProfile.Name + "-偏移" + userOffset.ToString("0.000") + "m";
            Alignment align = commandHandler.GetWriteObject<Alignment>(db, alignmentId);
            ObjectIdCollection proIds = align.GetProfileIds();
            foreach (ObjectId id in proIds)
            {
                Profile tempProf = commandHandler.GetOpenObject<Profile>(db, id);
                if (tempProf.Name == offsetName)
                {
                    MessageBox.Show("已存在该纵断面线：【" + offsetName + "】\n需先在对应'路线'中删除。\n退出！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ed.WriteMessage("已存在该纵断面线：【" + offsetName + "】\n需先在对应'路线'中删除。\n退出！");
                    return;
                }
            }

            ObjectId offsetProfileId = Profile.CreateByLayout(offsetName, alignmentId, layerId, styleId, labelSetId);
            if (offsetProfileId == ObjectId.Null)
            {
                MessageBox.Show("无法新建，未能创建偏移纵断面线。\n退出！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ed.WriteMessage("无法新建，未能创建偏移纵断面线。退出！\n");
                return;
            }
            #endregion

            #region//【5】绘制设计纵断面 design profile
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Profile offsetProfile = commandHandler.GetWriteObject<Profile>(db, offsetProfileId);
                try
                {
                    //对于地形线要先改成静态的
                    var initialState = oProfile.UpdateMode;
                    if (oProfile.ProfileType == ProfileType.EG)
                    {
                        if (oProfile.UpdateMode == ProfileUpdateType.Dynamic)
                            oProfile.UpdateMode = ProfileUpdateType.Static;//对于现状曲面EG
                    }

                    //复制
                    offsetProfile.CopyFrom(oProfile);
                    offsetProfile.Name = offsetName;

                    //偏移高程
                    foreach (ProfilePVI pvi in offsetProfile.PVIs)
                    {
                        pvi.Elevation = pvi.Elevation + userOffset;
                    }

                    //原来动态的改回动态
                    oProfile.UpdateMode = initialState;
                }
                catch
                {
                }
                tr.Commit();
            }
            #endregion

            ed.WriteMessage("\n 成功创建断面线：" + offsetName + "\n完成任务！");
        }
        #endregion


        #region 【路线】shiw-exportAverageSurface平均滩面dxf
        [CommandMethod("shiw-exportAverageSurface")]
        public void shiw_exportAverageSurface()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-平均滩面dxf");
                GetCivilObject();
                shiw_export_AverageSurface form = new shiw_export_AverageSurface(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【路线】shiw_gen_thalweg深泓线
        [CommandMethod("shiw-gen-thalweg")]
        public void shiw_gen_Thalweg()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("路线-深泓线");
                GetCivilObject();
                shiw_gen_thalweg1 form = new shiw_gen_thalweg1(db, doc, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion






        #region 【横断面-疏浚】shiw-goto-DregeAssembly 转到疏浚BIM设计界面
        [CommandMethod("shiw-goto-DregeAssembly")]
        public void shiw_goto_DregeAssembly()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-疏浚BIM设计");
                GetCivilObject();
                Autodesk.Windows.RibbonControl ribCntrl = Autodesk.AutoCAD.Ribbon.RibbonServices.RibbonPaletteSet.RibbonControl;
                shiw_goto_DregeAssembly form = new shiw_goto_DregeAssembly(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【横断面-堤坝】shiw-goto-EBIM 转到EBIM界面
        [CommandMethod("shiw-goto-EBIM")]
        public void shiw_goto_EBIM()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-EBIM");
                GetCivilObject();
                Autodesk.Windows.RibbonControl ribCntrl = Autodesk.AutoCAD.Ribbon.RibbonServices.RibbonPaletteSet.RibbonControl;
                bool isExsited = false;
                foreach (RibbonTab rtab in ribCntrl.Tabs)
                {
                    if (rtab.Name == "堤坝BIM设计软件")
                    {
                        ribCntrl.ActiveTab = rtab;
                        ed.WriteMessage("请在该插件页进行堤坝BIM设计~");
                        isExsited = true;
                        return;
                    }
                }
                if (isExsited == false)
                {
                    MessageBox.Show("未安装堤坝BIM设计软件，无法继续!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }
        #endregion




        #region 【横断面】shiw-change-SectionView-Heights批改图高
        [CommandMethod("shiw-change-SectionView-Heights")]
        public void shiw_change_SectionView_Heights()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-批改图高");
                GetCivilObject();
                changeSectionView();
            }
        }

        public void changeSectionView()
        {
            PromptSelectionOptions sectionViewsSelection = new PromptSelectionOptions();
            sectionViewsSelection.MessageForAdding = "继续选择横断面图";
            sectionViewsSelection.MessageForRemoval = "从选择集中删除横断面图";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Start, "AECC_GRAPH_SECTION_VIEW")
                 };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult sectionViewsSelectionRst = ed.GetSelection(sectionViewsSelection, filterType);
            if (sectionViewsSelectionRst.Status != PromptStatus.OK) return;


            PromptDoubleOptions userInputDouble = new PromptDoubleOptions("\n输入横断面图-底高程");
            userInputDouble.AllowArbitraryInput = false;
            PromptDoubleResult userInputDoubleRst = ed.GetDouble(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            double elevationMin_user = userInputDoubleRst.Value;

            userInputDouble.Message = "输入横断面图-顶高程";
            userInputDoubleRst = ed.GetDouble(userInputDouble);
            if (userInputDoubleRst.Status != PromptStatus.OK) return;
            double elevationMax_user = userInputDoubleRst.Value;

            while (elevationMax_user < elevationMin_user)
            {
                userInputDouble.Message = "顶高程<顶高程？ 请重新输入:";
                userInputDoubleRst = ed.GetDouble(userInputDouble);
                if (userInputDoubleRst.Status != PromptStatus.OK) return;
                elevationMax_user = userInputDoubleRst.Value;
            }

            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "批改图高...请耐心等待运行中");
                foreach (ObjectId id in sectionViewsSelectionRst.Value.GetObjectIds())
                {
                    n = n + 1;
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(n * 100 / sectionViewsSelectionRst.Value.GetObjectIds().Count()));
                    SectionView iSectionView = commandHandler.GetWriteObject<SectionView>(db, id);
                    iSectionView.IsElevationRangeAutomatic = false;
                    iSectionView.ElevationMin = elevationMin_user;
                    iSectionView.ElevationMax = elevationMax_user;
                    //ed.WriteMessage("\n" + id.ToString() + " id " + iSectionView.Id.ToString() + "offsetL" + iSectionView.ElevationMin.ToString());
                }
                ed.WriteMessage("\n成功修改" + n.ToString() + "个横断面图");
                tr.Commit();
            }
            DialogWindowsManager.CloseWaitingAndProgressForm();
            //ed.Command("LayoutSectionViewGroup");
        }
        #endregion

        #region 【横断面】shiw-get-Section-Points断面泥面线
        [CommandMethod("shiw-get-Section-Points")]
        public void shiw_get_Section_Points()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-断面泥面线");
                GetCivilObject();
                getSectionPoints();
            }
        }

        public void getSectionPoints()
        {
            try
            {
                //选择断面线
                PromptEntityOptions surfaceSectionSelection = new PromptEntityOptions("\n选择断面图内的曲面线");
                surfaceSectionSelection.SetRejectMessage("\n只能选择'断面图SectionView'内的曲面线，请重新选择");
                surfaceSectionSelection.AddAllowedClass(typeof(Autodesk.Civil.DatabaseServices.Section), true);
                surfaceSectionSelection.AllowNone = false;
                surfaceSectionSelection.AllowObjectOnLockedLayer = true;
                PromptEntityResult surfaceSectionSelectionRst = ed.GetEntity(surfaceSectionSelection);

                if (surfaceSectionSelectionRst.Status != PromptStatus.OK) return;

                //导出断面线
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    Autodesk.Civil.DatabaseServices.Section sectionSurface = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Section>(db, surfaceSectionSelectionRst.ObjectId);
                    ed.WriteMessage("\n所选曲面线: " + sectionSurface.Name);

                    string filepath = Path.GetDirectoryName(db.Filename) + "\\" + Path.GetFileNameWithoutExtension(db.Filename) + "-" + sectionSurface.Name;
                    string fileName = filepath + "-断面线.csv";
                    StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default); //false是覆盖，true是续写
                    foreach (SectionPoint secPoint in sectionSurface.SectionPoints)
                    { sw.WriteLine(secPoint.Location.X.ToString("F12") + "," + secPoint.Location.Y.ToString("F12") + "," + secPoint.Location.Z.ToString("F12")); }

                    sw.Close();

                    List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                    foreach (SectionPoint secPoint in sectionSurface.SectionPoints)
                        mVertices.Add(new netDxf.Entities.LwPolylineVertex(secPoint.Location.X, secPoint.Location.Y));

                    DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
                    dxf.AddEntity(new netDxf.Entities.LwPolyline(mVertices, false));
                    dxf.AddEntity(new netDxf.Entities.Line(new Vector2(0, 50), new Vector2(0, -50)));
                    dxf.Save(filepath + "-断面内曲线.dxf");

                    ed.WriteMessage("\n【成功】提取曲面线文件csv+dxf" + filepath);
                    tr.Commit();
                    Process.Start(Path.GetDirectoryName(fileName));
                }//using
            }
            catch (SystemException e)
            {
                ed.WriteMessage("\n【失败】无法提取" + e.ToString());
            }//try 

        }
        #endregion

        #region 【横断面】shiw-change-SectionView-Heights分装断面
        [CommandMethod("shiw-install-frame")]
        public void shiw_install_frame()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-分装断面");
                GetCivilObject();
                shiw_gen_install_frame form = new shiw_gen_install_frame(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【横断面】shiw_export_section_JPG导出断面图image

        // And a Win32 function:
        [DllImport("user32.dll")]
        public static extern bool ClientToScreen(IntPtr hWnd, ref System.Windows.Point pt);

        [CommandMethod("shiw-export-section-JPG")]
        public void shiw_export_section_JPG()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-导出");
                GetCivilObject();

                //用户选择
                Autodesk.AutoCAD.EditorInput.PromptSelectionOptions sectionViewsSelection = new Autodesk.AutoCAD.EditorInput.PromptSelectionOptions();
                sectionViewsSelection.MessageForAdding = "继续选择横断面图";
                sectionViewsSelection.MessageForRemoval = "从选择集中删除横断面图";
                TypedValue[] filterList = new TypedValue[]
                    {
                    new TypedValue((int)DxfCode.Start, "AECC_GRAPH_SECTION_VIEW")
                     };
                SelectionFilter filterType = new SelectionFilter(filterList);
                PromptSelectionResult sectionViewsSelectionRst = ed.GetSelection(sectionViewsSelection, filterType);
                if (sectionViewsSelectionRst.Status != PromptStatus.OK) return;

                //新建目标文件夹
                string path = Path.GetDirectoryName(db.Filename) + "\\" + Path.GetFileNameWithoutExtension(db.Filename) + "-横断面截图";
                
                //导出图片
                IOHandler.export_SectionView_JPG(doc,db,ed, sectionViewsSelectionRst.Value.GetObjectIds(), path);
            }

        }
        #endregion

        #region 【横断面】shiw_put_shiwframe批装图框
        [CommandMethod("shiw-put-shiwframe")]
        public void shiw_put_shiwframe()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("横断面-批装图框");
                GetCivilObject();
                shiw_gen_shiwframe form = new shiw_gen_shiwframe(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【横断面】shiw_gen_spLines 自动生成采样线
        [CommandMethod("shiw-gen-spLines")]
        public void shiw_gen_spLines()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization()) {
                auth.Log("横断面-自动采样线");
                //if (registerManger.is_active())
                //{
                GetCivilObject();
                shiw_gen_spLines form = new shiw_gen_spLines(db, doc, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
            //}
        }
        #endregion




        #region 【工程量】shiw-addMaterialList生成材质列表
        [CommandMethod("shiw-addMaterialList")]
        public void shiw_addMaterialList()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("工程量-生成材质表");
                GetCivilObject();
                shiw_gen_add_matList form = new shiw_gen_add_matList(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region ***暂时删除***【工程量】shiw-export-matlist生成工程量断面列表，只针对结构structure，且不能是重复的
        [CommandMethod("shiw-export-matlist")]
        public void shiw_export_matlist()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("工程量-断面列表");
                GetCivilObject();
                shiw_export_matlist form = new shiw_export_matlist(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【工程量】shiw_read_Volume_xls【工程量】根据《体积报告》xml生成xlsx
        [CommandMethod("shiw-read-Volume-xls")]
        public void shiw_read_Volume_xls()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("工程量-体积报告");
                GetCivilObject();
                shiw_read_Volume_XLS form = new shiw_read_Volume_XLS(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion






        #region 【导出】根据工程量列表批量切片
        [CommandMethod("shiw-BIMsection")]
        public void shiw_BIMsection()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("导出-批量切片");
                GetCivilObject();
                shiw_export_BIMsection form = new shiw_export_BIMsection(doc, db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion


        #region ***暂时删除***【BIM切片】shiw-clean-BIMsection CAD-BIM切片清图
        [CommandMethod("shiw-clean-BIMsection")]
        public void shiw_clean_BIMsection()
        {
            DialogResult goon = MessageBox.Show("执行清理命令将不可撤回，" + "\n请确实已使用文件副本!", "AutoCAD Civil3D 2016", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (goon == DialogResult.Cancel) return;

            GetCivilObject();

            //LayerTable allLayerTable = commandHandler.GetOpenObject<LayerTable>(db, db.LayerTableId);
            //LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
            
            ed.WriteMessage("\n打开所有锁定图层");
            cadHandler.unlockAllLayers(doc,db);

            ed.WriteMessage("\n 删除所有隐藏和冻结的图层单元");
            cadHandler.deleteAllInvisibaleLayers(doc, db);


            ed.WriteMessage("\n 设定主图层0");
            ObjectId layerId = cadHandler.create_new_layer(db, ed, "0", 3);
            db.Clayer = layerId;

            //ed.WriteMessage("\n 全部移动到0图层");
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n正在将图形元素移动到0图层……");
                PromptSelectionResult allEntities = ed.SelectAll();
                if (allEntities.Status != PromptStatus.OK) return;
                SelectionSet acSSet = allEntities.Value;

                foreach (SelectedObject allObj in acSSet)
                    //Check to make sure a valid SelectedObject object was returned
                    if (allObj != null)
                    {
                        //Open the selected object for write
                        Autodesk.AutoCAD.DatabaseServices.Entity acEnt = m_trans.GetObject(allObj.ObjectId, OpenMode.ForWrite) as Autodesk.AutoCAD.DatabaseServices.Entity;
                        acEnt.Layer = "0";
                    }
                m_trans.Commit();
            }


            ed.WriteMessage("\n 针对有效图层做Purge处理");
            cadHandler.PurgeUnreferencedLayers(doc, db);


            ed.WriteMessage("\n 炸开所有元素");
            //ebimHandler.Explodingblocks(doc,db);
            



            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                //LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;


/*

                #region 2、设置当前图层为“0”，并且unfrozen\on\unlocked
                ed.WriteMessage("\n新建文字图层，并设置默认0图层……");
                string mainLayerName = "0";
                string txtLayerName = "BIM文字";
                if (allLayerTable.Has(mainLayerName) == false)
                {//不存在图层0
                    using (LayerTableRecord mainLayer = new LayerTableRecord())
                    {
                        mainLayer.Name = mainLayerName;
                        allLayerTable.UpgradeOpen();
                        allLayerTable.Add(mainLayer);
                        m_trans.AddNewlyCreatedDBObject(mainLayer, true);
                        mainLayer.IsLocked = false;
                        mainLayer.IsFrozen = false;
                        mainLayer.IsOff = false;
                        db.Clayer = mainLayer.ObjectId;
                    }
                }
                else
                {
                    //存在图层0
                    LayerTableRecord mainLayer = m_trans.GetObject(allLayerTable[mainLayerName], OpenMode.ForWrite) as LayerTableRecord;
                    mainLayer.IsLocked = false;

                    if (mainLayer.IsFrozen == true || mainLayer.IsOff == true)
                    {
                        mainLayer.IsFrozen = false;
                        mainLayer.IsOff = false;
                    }
                    db.Clayer = mainLayer.ObjectId;
                }
                
                #endregion


                #region 3、所有元素以移动到0图层
                ed.WriteMessage("\n正在将图形元素移动到0图层……");
                PromptSelectionResult allEntities = ed.SelectAll();
                if (allEntities.Status != PromptStatus.OK) return;
                SelectionSet acSSet = allEntities.Value;
                foreach (SelectedObject allObj in acSSet)
                    //Check to make sure a valid SelectedObject object was returned
                    if (allObj != null)
                    {
                        //Open the selected object for write
                        Autodesk.AutoCAD.DatabaseServices.Entity acEnt = m_trans.GetObject(allObj.ObjectId, OpenMode.ForWrite) as Autodesk.AutoCAD.DatabaseServices.Entity;
                        acEnt.Layer = mainLayerName;
                    }
                #endregion


                #region 4、合并所有图层到0图层(LayMRG)
                ed.WriteMessage("\n正在将所有图层合并到0图层……");
                foreach (ObjectId id in allLayerTable)
                {
                    LayerTableRecord symbol = m_trans.GetObject(id, OpenMode.ForRead) as LayerTableRecord;
                    if (symbol.Name != txtLayerName && symbol.Name == mainLayerName)
                        ed.Command("LAYMRG", "n", symbol.Name, "", "n", "0", "y");
                }
                #endregion


                #region 5、清理所有图层
                ed.WriteMessage("\n正在清理purge所有图元……");
                //create an objectidcollection to hold the object ids for each table record
                ObjectIdCollection acobjidcoll = new ObjectIdCollection();
                //step through each layer and add it to the objectidcollection
                foreach (ObjectId acobjid in allLayerTable)
                {
                    acobjidcoll.Add(acobjid);
                }
                //remove the layers that are in use and return the ones that can be erased
                db.Purge(acobjidcoll);

                //step through the returned objectidcollection
                foreach (ObjectId acobjid in acobjidcoll)
                {
                    SymbolTableRecord acsymtblrec = m_trans.GetObject(acobjid, OpenMode.ForWrite) as SymbolTableRecord;
                    try
                    { //erase the unreferenced layer
                        acsymtblrec.Erase(true);
                    }
                    catch (System.Exception ex)
                    //layer could not be deleted
                    {
                        Autodesk.AutoCAD.ApplicationServices.Application.ShowAlertDialog("error:" + ex.Message);
                    }
                }
                #endregion


                #region 6、新建“BIM文字”图层，并把文字全部都移动到"BIM文字"图层
                ed.WriteMessage("\n正在将文字移动到 BIM文字 图层……");
                if (allLayerTable.Has(txtLayerName) == false)
                {
                    using (LayerTableRecord acLyrTblRec = new LayerTableRecord())
                    {
                        // Assign the layer the ACI color 3 and a name
                        acLyrTblRec.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 3);
                        acLyrTblRec.Name = txtLayerName;
                        //Upgrade the Layer table for write
                        allLayerTable.UpgradeOpen();
                        //Append the new layer to the Layer table and the transaction
                        allLayerTable.Add(acLyrTblRec);
                        m_trans.AddNewlyCreatedDBObject(acLyrTblRec, true);
                    }
                }

                PromptSelectionResult txtselection;
                TypedValue[] actypvalar = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<or"),
                    new TypedValue((int)DxfCode.Start, "TEXT"),
                    new TypedValue((int)DxfCode.Start, "MTEXT"),
                    new TypedValue((int)DxfCode.Operator, "or>")
                };

                //assign the filter criteria to a selectionfilter object
                SelectionFilter acselftr = new SelectionFilter(actypvalar);
                txtselection = ed.SelectAll(acselftr);
                if (txtselection.Status != PromptStatus.OK) return;
                SelectionSet txtSSet = txtselection.Value;

                foreach (SelectedObject txtObj in txtSSet)
                {
                    if (txtObj != null)
                    {
                        Autodesk.AutoCAD.DatabaseServices.Entity acEnt = m_trans.GetObject(txtObj.ObjectId, OpenMode.ForWrite) as Autodesk.AutoCAD.DatabaseServices.Entity;
                        acEnt.Layer = txtLayerName;
                    }
                }
                #endregion


                #region 7、删除所有非几何\非文字单元
                try
                {
                    BlockTable blocktable = m_trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                    foreach (ObjectId blockId in blocktable)
                    {
                        BlockTableRecord block = m_trans.GetObject(blockId, OpenMode.ForWrite) as BlockTableRecord;
                        foreach (ObjectId entid in block)
                        {
                            Autodesk.AutoCAD.DatabaseServices.Entity ent = m_trans.GetObject(entid, OpenMode.ForWrite, true, true) as Autodesk.AutoCAD.DatabaseServices.Entity;
                            if ((ent.GetType() != typeof(Line) && ent.GetType() != typeof(Polyline) && ent.GetType() != typeof(Arc) &&
                                    ent.GetType() != typeof(Circle) && ent.GetType() != typeof(Spline) && ent.GetType() != typeof(MText) && ent.GetType() != typeof(DBText)))
                            {
                                ent.UpgradeOpen();
                                ent.Erase(true);
                            }
                        }
                    }
                }
                catch (System.Exception e)
                {
                    ed.WriteMessage("删除非几何非文字单元时出错: " + e.Message);
                }
                #endregion
*/
                //8、结束
                ed.WriteMessage("\n清理完毕……");
                m_trans.Commit();
            }


            //9、清理所有的重复单元
            //ed.Command("overkill", "all", "", "", "");
            //ed.Command("purge", "A", "y", "y", "y");

        }
        #endregion

        #region ***暂时删除***【BIM切片】shiw-clean-Violence CAD暴力清图
        [CommandMethod("shiw-clean-Violence")]
        public void shiw_clean_Violence()
        {
            DialogResult goon = MessageBox.Show("执行清理命令将不可撤回，" + "\n请确实已使用文件副本!", "AutoCAD Civil3D 2016", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (goon == DialogResult.Cancel) return;

            GetCivilObject();


            //1、删除隐藏冻结图层的所有单元
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n删除所有隐藏、冻结的图层单元");
                foreach (ObjectId id in allLayerTable)
                {
                    LayerTableRecord invisibleLayer = m_trans.GetObject(id, OpenMode.ForWrite) as LayerTableRecord;

                    if (invisibleLayer.IsOff == true || invisibleLayer.IsFrozen == true)
                    {
                        //打开隐藏的图层
                        invisibleLayer.IsOff = false;

                        //打开冻结的图层
                        invisibleLayer.IsFrozen = false;

                        //同时解锁
                        invisibleLayer.IsLocked = false;

                        //删除
                        try
                        {
                            BlockTable blockTable = m_trans.GetObject(db.BlockTableId, OpenMode.ForWrite) as BlockTable;
                            foreach (ObjectId btrId in blockTable)
                            {
                                BlockTableRecord block = m_trans.GetObject(btrId, OpenMode.ForWrite) as BlockTableRecord;
                                foreach (ObjectId entId in block)
                                {
                                    Autodesk.AutoCAD.DatabaseServices.Entity ent = m_trans.GetObject(entId, OpenMode.ForWrite, true, true) as Autodesk.AutoCAD.DatabaseServices.Entity;
                                    if (ent.Layer == invisibleLayer.Name)
                                    {
                                        ent.UpgradeOpen();
                                        ent.Erase(true);
                                    }
                                }
                            }
                        }
                        catch (System.Exception e)
                        {
                            ed.WriteMessage("删除隐藏图层单元时出错: " + e.Message);
                        }
                    }
                }
                m_trans.Commit();
            }

            //2、打开锁定图层
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n打开锁定图层单元");
                foreach (ObjectId id in allLayerTable)
                {
                    LayerTableRecord invisibleLayer = m_trans.GetObject(id, OpenMode.ForWrite) as LayerTableRecord;

                    if (invisibleLayer.IsLocked == true)
                    {
                        //同时解锁
                        invisibleLayer.IsLocked = false;
                    }
                }
                m_trans.Commit();
            }

            //3、设置当前图层为“0”，并且unfrozen\on\unlocked
            string mainLayerName = "0";
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n新建图层，并设置默认0图层……");

                if (allLayerTable.Has(mainLayerName) == false)
                {
                    using (LayerTableRecord mainLayer = new LayerTableRecord())
                    {
                        mainLayer.Name = mainLayerName;
                        allLayerTable.UpgradeOpen();
                        allLayerTable.Add(mainLayer);
                        m_trans.AddNewlyCreatedDBObject(mainLayer, true);
                        mainLayer.IsLocked = false;
                        mainLayer.IsFrozen = false;
                        mainLayer.IsOff = false;
                    }
                }
                else
                {
                    LayerTableRecord mainLayer = m_trans.GetObject(allLayerTable[mainLayerName], OpenMode.ForWrite) as LayerTableRecord;
                    mainLayer.IsLocked = false;
                    mainLayer.IsOff = false;
                    if (mainLayer.IsFrozen == true)
                    {
                        mainLayer.IsFrozen = false;
                    }
                    db.Clayer = mainLayer.ObjectId;
                }
                m_trans.Commit();
            }

            //4、所有元素以移动到0图层
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n正在将图形元素移动到0图层……");
                PromptSelectionResult allEntities = ed.SelectAll();
                if (allEntities.Status != PromptStatus.OK) return;
                SelectionSet acSSet = allEntities.Value;
                foreach (SelectedObject allObj in acSSet)
                    //Check to make sure a valid SelectedObject object was returned
                    if (allObj != null)
                    {
                        //Open the selected object for write
                        Autodesk.AutoCAD.DatabaseServices.Entity acEnt = m_trans.GetObject(allObj.ObjectId, OpenMode.ForWrite) as Autodesk.AutoCAD.DatabaseServices.Entity;
                        acEnt.Layer = mainLayerName;
                    }
                m_trans.Commit();
            }


            //5、合并所有图层到0图层(LayMRG)
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;


                ed.WriteMessage("\n正在将所有图层合并到0图层……");
                foreach (ObjectId id in allLayerTable)
                {
                    LayerTableRecord symbol = m_trans.GetObject(id, OpenMode.ForRead) as LayerTableRecord;
                    if (symbol.Name == mainLayerName)
                        ed.Command("LAYMRG", "n", symbol.Name, "", "n", "0", "y");
                }

                m_trans.Commit();
            }

            //6、清理所有的重复单元
            ed.Command("explode", "all", "");

            //7、清理所有图层
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
                ed.WriteMessage("\n正在清理purge所有图元……");
                
                //create an objectidcollection to hold the object ids for each table record
                ObjectIdCollection acobjidcoll = new ObjectIdCollection();
                
                //step through each layer and add it to the objectidcollection
                foreach (ObjectId acobjid in allLayerTable)
                {
                    acobjidcoll.Add(acobjid);
                }

                //remove the layers that are in use and return the ones that can be erased
                db.Purge(acobjidcoll);

                //step through the returned objectidcollection
                foreach (ObjectId acobjid in acobjidcoll)
                {
                    SymbolTableRecord acsymtblrec = m_trans.GetObject(acobjid, OpenMode.ForWrite) as SymbolTableRecord;
                    try
                    { //erase the unreferenced layer
                        acsymtblrec.Erase(true);
                    }
                    catch (System.Exception ex)
                    //layer could not be deleted
                    {
                        Autodesk.AutoCAD.ApplicationServices.Application.ShowAlertDialog("error:" + ex.Message);
                    }
                }


                //7、结束
                ed.WriteMessage("\n图形整理到0图层完毕");
                m_trans.Commit();
            }



        }
        #endregion


        #region 【导出】shiw_export_xls 导出Table的excel表格
        [CommandMethod("shiw-export-Tablexls")]
        public void shiw_export_Tablexls()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("导出-Table");
                GetCivilObject();
                exportTableCSV();
            }
        }
        public void exportTableCSV()
        {
            #region【1】选择表格
            //PromptSelectionOptions peo = new PromptSelectionOptions();
            //peo.MessageForAdding = "\n选择要输出的表格";
            //peo.MessageForRemoval = "\n需选择C3D的内嵌表格";
            //TypedValue[] filterList = new TypedValue[]
            //    {
            //        new TypedValue((int)DxfCode.Start, "AECC_LEGEND_TABLE"),
            //        new TypedValue((int)DxfCode.Start, "AECC_LEGEND_TABLE")
            //    };
            //SelectionFilter filterType = new SelectionFilter(filterList);
            //PromptSelectionResult per = ed.GetSelection(peo, filterType);
            //if (per.Status != PromptStatus.OK) return;
            //ObjectId[] tableids = per.Value.GetObjectIds();

            PromptEntityOptions peo = new PromptEntityOptions("\n选择要输出的表格");
            peo.SetRejectMessage("\n需选择C3D的内嵌表格");
            peo.AddAllowedClass(typeof(Autodesk.Civil.DatabaseServices.Table), false);
            PromptEntityResult per = ed.GetEntity(peo);
            if (per.Status != PromptStatus.OK) return;
            ObjectId tableId = per.ObjectId;
            #endregion

            #region【2】设置路径
            //foreach (ObjectId id in tableids)
            //{
            //    Autodesk.Civil.DatabaseServices.Table table =
            //        commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Table>(db, id);
            //    ed.WriteMessage("\n" + table.Name);
            //}
            SaveFileDialog sf = new SaveFileDialog();
            sf.Filter = "csv文件|*.csv|所有文件|*.*";
            sf.AddExtension = true;
            sf.Title = "保存文件";
            string filename = "";
            if (sf.ShowDialog() == DialogResult.OK)
            {
                filename = sf.FileName;
            }
            #endregion

            #region【3】解析表格
            List<MText> mts = new List<MText>();
            DBObjectCollection objs = new DBObjectCollection();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Autodesk.AutoCAD.DatabaseServices.Entity ent = tableId.GetObject(OpenMode.ForWrite) as Autodesk.AutoCAD.DatabaseServices.Entity;
                DBObjectCollection tmpobjs = new DBObjectCollection();
                ent.Explode(tmpobjs);

                if (tmpobjs.Count == 1)
                {
                    Autodesk.AutoCAD.DatabaseServices.Entity ent0 = tmpobjs[0] as Autodesk.AutoCAD.DatabaseServices.Entity;
                    ent0.Explode(objs);
                }
                tr.Commit();
            }
            if (objs.Count > 0)
            {
                using (Transaction mtr = db.TransactionManager.StartTransaction())
                {
                    foreach (Object obj in objs)
                    {
                        MText mt = obj as MText;
                        if (mt != null)
                        {
                            mts.Add(mt);
                        }
                    }
                    mtr.Commit();
                }
            }

            #endregion

            #region【4】导出
            if (mts.Count < 1 || filename =="")
            {
                ed.WriteMessage("\n表格选取错误");
                return;
            }

            FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite);
            StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
            var sortedMts = from mt in mts
                            orderby mt.Location.Y descending, mt.Location.X
                            group mt by mt.Location.Y;
            Array.ForEach(sortedMts.ToArray(), a =>
            {
                Array.ForEach(a.ToArray(), b => { sw.Write("{0},", b.Text); });
                sw.Write(System.Environment.NewLine);
            });
            sw.Flush();
            sw.Close();
            fs.Close();
            #endregion
        }
        #endregion

        #region 【导出】shiw_export_CADxls 导出CAD的excel表格
        [CommandMethod("shiw-export-CADxls")]
        public void shiw_export_CADxls()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("导出-CAD");
                GetCivilObject();
                exportCADCSV();
            }
        }
        public void exportCADCSV()
        {
            #region【1】选择
            PromptSelectionOptions peo = new PromptSelectionOptions();
            peo.MessageForAdding = "\n选择要输出的线、文字、数字";
            peo.MessageForRemoval = "\n需选择多段线、文字、数字";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<or"),
                    new TypedValue((int)DxfCode.Start, "TEXT"),
                    new TypedValue((int)DxfCode.Start, "MTEXT"),
                    new TypedValue((int)DxfCode.Start, "LINE"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    new TypedValue((int)DxfCode.Start, "ARC"),
                    new TypedValue((int)DxfCode.Start, "CIRCLE"),
                    new TypedValue((int)DxfCode.Start, "ELLIPSE"),
                    new TypedValue((int)DxfCode.Start, "SPLINE"),
                    new TypedValue((int)DxfCode.Operator, "or>"),
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult per = ed.GetSelection(peo, filterType);
            if (per.Status != PromptStatus.OK) return;
            ObjectId[] ids = per.Value.GetObjectIds();

            //PromptEntityOptions peo = new PromptEntityOptions("\n选择要输出的线、文字、数字");
            //peo.SetRejectMessage("\n需选择多段线、文字、数字");
            //peo.AddAllowedClass(typeof(MText), false);//文字
            //peo.AddAllowedClass(typeof(Polyline), false);//多段线
            //peo.AddAllowedClass(typeof(Polyline3d), false);//多段线
            //peo.AddAllowedClass(typeof(Arc), false);//圆弧
            //peo.AddAllowedClass(typeof(Spline), false);//样条曲线
            //PromptEntityResult per = ed.GetEntity(peo);
            //if (per.Status != PromptStatus.OK) return;
            //ObjectId tableId = per.ObjectId;
            #endregion

            #region【2】设置路径
            SaveFileDialog sf = new SaveFileDialog();
            sf.Filter = "Excel文件|*.xlsx|所有文件|*.*";
            //sf.Filter = "Excel文件|*.csv|所有文件|*.*";
            sf.AddExtension = true;
            sf.Title = "保存文件";
            string filename = "";
            if (sf.ShowDialog() == DialogResult.OK)
            {
                filename = sf.FileName;
            }
            #endregion

            #region【3】形成数据表
            if (ids.Length < 1 || filename == "")
            {
                ed.WriteMessage("\n未选择");
                return;
            }
            #region 各类表格
            System.Data.DataTable dt1 = new System.Data.DataTable("CADGraph_Text");
            dt1.Columns.Add("name");
            dt1.Columns.Add("position");
            dt1.Columns.Add("type");

            System.Data.DataTable dt2 = new System.Data.DataTable("CADGraph_Line");
            dt2.Columns.Add("name");
            dt2.Columns.Add("position");
            dt2.Columns.Add("type");

            System.Data.DataTable dt3 = new System.Data.DataTable("CADGraph_ClosedLine");
            dt3.Columns.Add("name");
            dt3.Columns.Add("position");
            dt3.Columns.Add("type");

            System.Data.DataTable dt4 = new System.Data.DataTable("CADGraph_ClosedLine_As_Line");
            dt4.Columns.Add("name");
            dt4.Columns.Add("position");
            dt4.Columns.Add("type");
            #endregion

            int iText = 1;
            int iLine = 1;
            string precision = "0.000";

            foreach (ObjectId id in ids)
            {
                Object ob = commandHandler.GetOpenObject<Object>(db, id);
                DataRow dataRow = null;

                #region 文字
                if (ob.GetType() == typeof(DBText))
                {
                    DBText ob1 = commandHandler.GetOpenObject<DBText>(db, id);

                    dataRow = dt1.NewRow();
                    dataRow[0] = "Text" + iText;
                    dataRow[1] = ob1.Position.X.ToString(precision) + "," 
                        + ob1.Position.Y.ToString(precision) + "," 
                        + ob1.Position.Z.ToString(precision) + "," + ob1.TextString;
                    dataRow[2] = "T";
                    dt1.Rows.Add(dataRow);
                                        
                    iText = iText + 1;
                }
                //文字
                else if (ob.GetType() == typeof(MText))
                {
                    MText ob1 = commandHandler.GetOpenObject<MText>(db, id);

                    dataRow = dt1.NewRow();
                    dataRow[0] = "Text" + iText;
                    dataRow[1] = ob1.Location.X.ToString(precision) + "," 
                        + ob1.Location.Y.ToString(precision) + "," 
                        + ob1.Location.Z.ToString(precision) + ob1.Text.Replace("\r\n", "<换行>");
                    dataRow[2] = "T";
                    dt1.Rows.Add(dataRow);

                    iText = iText + 1;
                }
                #endregion

                #region 直线
                else if (ob.GetType() == typeof(Line))
                {
                    Line ob1 = commandHandler.GetOpenObject<Line>(db, id);

                    dataRow = dt2.NewRow();
                    dataRow[0] = "Line" + iLine;
                    dataRow[1] = ob1.StartPoint.X.ToString(precision) + "," + ob1.StartPoint.Y.ToString(precision) + "," + ob1.StartPoint.Z.ToString(precision) +";"
                        + ob1.EndPoint.X.ToString(precision) + "," + ob1.EndPoint.Y.ToString(precision) + "," + ob1.EndPoint.Z.ToString(precision);
                    dataRow[2] = "L";
                    dt2.Rows.Add(dataRow);

                    iLine = iLine + 1;
                }
                #endregion

                #region 多段线
                else if (ob.GetType() == typeof(Polyline))
                {
                    Polyline ob1 = commandHandler.GetOpenObject<Polyline>(db, id);

                    //获取所有的点
                    Point3dCollection p3d0 = new Point3dCollection();
                    //Point3dCollection p3d = new Point3dCollection();
                    //ob1.GetStretchPoints(p3d);
                    string longstring = "";

                    int nseg = ob1.NumberOfVertices - 1;//有可能是合成多段线（多段线+圆弧）
                    //p3d0.Add(ob1.StartPoint);
                    longstring = longstring + ob1.StartPoint.X.ToString(precision) + "," + ob1.StartPoint.Y.ToString(precision) + "," + ob1.StartPoint.Z.ToString(precision) + ";";
                    for (int iSeg = 0; iSeg < nseg; iSeg = iSeg + 1)
                    {
                        SegmentType segType = ob1.GetSegmentType(iSeg);
                        //Line增加End点即可
                        if (segType == SegmentType.Line )
                        {
                            Point3d p = ob1.GetLineSegmentAt(iSeg).EndPoint;
                            longstring = longstring + p.X.ToString(precision) + "," + p.Y.ToString(precision) + "," + p.Z.ToString(precision) + ";";
                        }
                        //Arc则需
                        else if (segType == SegmentType.Arc)
                        {
                            double startParam = ob1.GetParameterAtPoint(ob1.GetArcSegmentAt(iSeg).StartPoint);
                            double endParam = ob1.GetParameterAtPoint(ob1.GetArcSegmentAt(iSeg).EndPoint);
                            for (double j = startParam; j < endParam; j = j + 0.1)
                            {
                                Point3d pt = ob1.GetPointAtParameter(j);
                                longstring = longstring + pt.X.ToString(precision) + "," + pt.Y.ToString(precision) + "," + pt.Z.ToString(precision) + ";";
                            }

                            Point3d pt1 = ob1.GetArcSegmentAt(iSeg).EndPoint;
                            longstring = longstring + pt1.X.ToString(precision) + "," + pt1.Y.ToString(precision) + "," + pt1.Z.ToString(precision);
                        }
                    }
                    if (longstring.Last().ToString() == ";")
                        longstring = longstring.Remove(longstring.Length-1,1);

                    //for (int i = 0; i < p3d.Count; i = i + 1) 
                    //{
                    //    Point3d p = p3d[i];
                    //    if (i != p3d.Count-1)
                    //    {
                    //        longstring = longstring + p.X.ToString(precision) + "," + p.Y.ToString(precision) + "," + p.Z.ToString(precision) + ";";
                    //    }
                    //    else
                    //    {
                    //        longstring = longstring + p.X.ToString(precision) + "," + p.Y.ToString(precision) + "," + p.Z.ToString(precision);
                    //    }
                    //}

                    int nLong_seg = (int)(longstring.Length / 32767) + 1;
                    List<string> segments = new List<string>();
                    string[] allPts = Regex.Split(longstring.Trim(), "\\s+|;",RegexOptions.IgnoreCase);
                    int nPts = allPts.Length;
                    int eachSegNo = nPts / nLong_seg;

                    
                    for (int iPt = 0; iPt < nLong_seg; iPt = iPt + 1)
                    {
                        string newLine = "";
                        for (int eachSegStart = iPt* eachSegNo; eachSegStart < (iPt+1) * eachSegNo; eachSegStart = eachSegStart + 1)
                        {
                            if (eachSegStart >= nPts) break;
                            newLine = newLine + allPts[eachSegStart] + ";";
                        }
                        if (newLine.Last().ToString() == ";") newLine = newLine.Remove(newLine.Length - 1, 1);
                        segments.Add(newLine);
                    }


                    foreach (string longstring1 in segments)
                    {
                        //闭合
                        if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                        {
                            dataRow = dt3.NewRow();
                            dataRow[0] = "Line" + iLine;
                            dataRow[1] = longstring1;
                            dataRow[2] = "CL";
                            dt3.Rows.Add(dataRow);

                            //也按照直线存储一份
                            dataRow = dt4.NewRow();
                            dataRow[0] = "Line" + iLine;
                            dataRow[1] = longstring1;
                            dataRow[2] = "L";
                            dt4.Rows.Add(dataRow);
                        }
                        //非闭合
                        else
                        {
                            dataRow = dt2.NewRow();
                            dataRow[0] = "Line" + iLine;
                            dataRow[1] = longstring1;
                            dataRow[2] = "L";
                            dt2.Rows.Add(dataRow);
                        }

                        iLine = iLine + 1;
                    }


                }
                #endregion

                #region 样条曲线
                else if (ob.GetType() == typeof(Spline))
                {
                    Spline ob1 = commandHandler.GetOpenObject<Spline>(db, id);
                    Point3dCollection p3d = new Point3dCollection();
                    Curve c = ob1.ToPolylineWithPrecision(5, false, true);
                    c.GetStretchPoints(p3d);
                    string longstring = "";

                    for (int i = 0; i < p3d.Count; i = i + 1)
                    {
                        Point3d p = p3d[i];
                        if (i != p3d.Count - 1)
                        {
                            longstring = longstring + p.X.ToString(precision) + "," + p.Y.ToString(precision) + "," + p.Z.ToString(precision) + ";";
                        }
                        else
                        {
                            longstring = longstring + p.X.ToString(precision) + "," + p.Y.ToString(precision) + "," + p.Z.ToString(precision);
                        }
                    }

                    //闭合
                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint)<1e-6)
                    {
                        dataRow = dt3.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "CL";
                        dt3.Rows.Add(dataRow);

                        //也按照直线存储一份
                        dataRow = dt4.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "L";
                        dt4.Rows.Add(dataRow);
                    }
                    //非闭合
                    else
                    {
                        dataRow = dt2.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "L";
                        dt2.Rows.Add(dataRow);
                    }


                    iLine = iLine + 1;
                }
                #endregion

                #region 圆弧
                else if (ob.GetType() == typeof(Arc))
                {
                    Arc ob1 = commandHandler.GetOpenObject<Arc>(db, id);
                    string longstring = "";

                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        longstring = longstring + pt.X.ToString(precision) + "," + pt.Y.ToString(precision) + "," + pt.Z.ToString(precision) + ";";
                    }

                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + "," + pt1.Y.ToString(precision) + "," + pt1.Z.ToString(precision);

                    dataRow = dt2.NewRow();
                    dataRow[0] = "Line" + iLine;
                    dataRow[1] = longstring;
                    dataRow[2] = "L";
                    dt2.Rows.Add(dataRow);

                    iLine = iLine + 1;
                }
                #endregion

                #region 圆形
                else if (ob.GetType() == typeof(Circle))
                {
                    Circle ob1 = commandHandler.GetOpenObject<Circle>(db, id);
                    string longstring = "";

                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        longstring = longstring + pt.X.ToString(precision) + "," + pt.Y.ToString(precision) + "," + pt.Z.ToString(precision) + ";";
                    }

                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + "," + pt1.Y.ToString(precision) + "," + pt1.Z.ToString(precision);

                    dataRow = dt3.NewRow();
                    dataRow[0] = "Line" + iLine;
                    dataRow[1] = longstring;
                    dataRow[2] = "CL";
                    dt3.Rows.Add(dataRow);

                    //也按照直线存储一份
                    dataRow = dt4.NewRow();
                    dataRow[0] = "Line" + iLine;
                    dataRow[1] = longstring;
                    dataRow[2] = "L";
                    dt4.Rows.Add(dataRow);

                    iLine = iLine + 1;
                }
                #endregion

                #region 椭圆
                else if (ob.GetType() == typeof(Ellipse))
                {
                    Ellipse ob1 = commandHandler.GetOpenObject<Ellipse>(db, id);
                    string longstring = "";

                    for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
                    {
                        Point3d pt = ob1.GetPointAtParameter(j);
                        longstring = longstring + pt.X.ToString(precision) + "," + pt.Y.ToString(precision) + "," + pt.Z.ToString(precision) + ";";
                    }

                    Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
                    longstring = longstring + pt1.X.ToString(precision) + "," + pt1.Y.ToString(precision) + "," + pt1.Z.ToString(precision);

                    if (ob1.Closed == true || ob1.StartPoint.DistanceTo(ob1.EndPoint) < 1e-6)
                    {
                        dataRow = dt3.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "CL";
                        dt3.Rows.Add(dataRow);

                        //也按照直线存储一份
                        dataRow = dt4.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "L";
                        dt4.Rows.Add(dataRow);
                    }
                    else
                    {
                        dataRow = dt2.NewRow();
                        dataRow[0] = "Line" + iLine;
                        dataRow[1] = longstring;
                        dataRow[2] = "L";
                        dt2.Rows.Add(dataRow);
                    }


                    iLine = iLine + 1;
                }
                #endregion
            }
            #endregion

            #region【4】导出
            FileInfo f = new FileInfo(filename);
            string newFileName = filename;
            if (dt1.Rows.Count > 0)
            {
                newFileName = f.Directory +"//" + Path.GetFileNameWithoutExtension(filename) + "_Text"+ f.Extension;
                IOHandler.NPOI_export_Datatable2EXCEL(dt1, newFileName);
                //IOHandler.NPOI_export_Datatable2CSV(dt1, newFileName);
            }

            if (dt2.Rows.Count > 0)
            {
                newFileName = f.Directory + "//" + Path.GetFileNameWithoutExtension(filename) + "_Line" + f.Extension;
                IOHandler.NPOI_export_Datatable2EXCEL(dt2, newFileName);
                //IOHandler.NPOI_export_Datatable2CSV(dt2, newFileName);
            }

            if (dt3.Rows.Count > 0)
            {
                newFileName = f.Directory + "//" + Path.GetFileNameWithoutExtension(filename) + "_ClosedLine" + f.Extension;
                IOHandler.NPOI_export_Datatable2EXCEL(dt3, newFileName);
                //IOHandler.NPOI_export_Datatable2CSV(dt3, newFileName);
                newFileName = f.Directory + "//" + Path.GetFileNameWithoutExtension(filename) + "_ClosedLine_As_Line" + f.Extension;
                IOHandler.NPOI_export_Datatable2EXCEL(dt4, newFileName);
                //IOHandler.NPOI_export_Datatable2CSV(dt3, newFileName);
            }
            #endregion
            ed.WriteMessage("\n导出完毕！导出路径："+ sf.InitialDirectory.ToString());
        }

        private string coordsInfo_circle(ObjectId id, string precision)
        {
            Arc ob1 = commandHandler.GetOpenObject<Arc>(db, id);
            string longstring = "";

            for (double j = ob1.StartParam; j < ob1.EndParam; j = j + 0.1)
            {
                Point3d pt = ob1.GetPointAtParameter(j);
                longstring = longstring + pt.X.ToString(precision) + "," + pt.Y.ToString(precision) + "," + pt.Z.ToString(precision) + ";";
            }

            Point3d pt1 = ob1.GetPointAtParameter(ob1.EndParam);
            longstring = longstring + pt1.X.ToString(precision) + "," + pt1.Y.ToString(precision) + "," + pt1.Z.ToString(precision);


            return longstring;
        }
        #endregion

        #region 【导出】shiw-export-CAD2GBI导出CAD元素到全景平台
        [CommandMethod("shiw-export-CAD2GBI")]
        public void shiw_export_CAD2GBI()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("导出-全景");
                GetCivilObject();
                shiw_export_CADelements form = new shiw_export_CADelements(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【河演】shiw-exportBoundaries 导出CAD的excel表格
        [CommandMethod("shiw-exportBoundaries")]
        public void shiw_exportBoundaries()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("河演-CAD");
                GetCivilObject();
                exportDLN();
            }
        }
        public void exportDLN()
        {
            #region【1】选择
            PromptEntityOptions peo = new PromptEntityOptions("拾取曲面");
            peo.SetRejectMessage("\n选取失败，请重新选择三角网曲面");
            peo.AddAllowedClass(typeof(TinSurface), true);
            PromptEntityResult per = doc.Editor.GetEntity(peo);
            if (per.Status == PromptStatus.OK)
            {
                ed.WriteMessage("\n成功选择1个曲面");
            }
            #endregion

            #region【2】提取内外边界，并且分组
            TinSurface ob = commandHandler.GetOpenObject<TinSurface>(db, per.ObjectId);

            List<shiwBoundary> initial_allBoundaries = new List<shiwBoundary>();//未排序的所有边界
            List<Point3dCollection> initial_allBoundariesPts = new List<Point3dCollection>();//未排序的所有边界点集

            ObjectIdCollection boundIds = ob.ExtractBorder(Autodesk.Civil.SurfaceExtractionSettingsType.Plan);
            foreach (ObjectId boundId in boundIds)
            {
                //提取边界
                Polyline3d sfcBound = commandHandler.GetOpenObject<Polyline3d>(db, boundId);
                
                //转换为shiwBoundary
                Point3dCollection pt3ds = new Point3dCollection();
                sfcBound.GetStretchPoints(pt3ds);
                shiwBoundary initialBound = new shiwBoundary(pt3ds, SurfaceBoundaryType.Outer);

                //添加到初始边界群里
                initial_allBoundariesPts.Add(pt3ds);
                initial_allBoundaries.Add(initialBound);
                
            }

            //按面积排序
            List<shiwBoundary> sorted_allBounds = initial_allBoundaries.OrderByDescending(x => x.Area).ToList();

            //按顺序分组
            List<List<shiwBoundary>> allBoundaries = new List<List<shiwBoundary>>();//所有边界分组
            while (sorted_allBounds.Count != 0)
            {
                //把第一个加入newSet，同时在原来的组里删除
                List<shiwBoundary> newSet = new List<shiwBoundary>();
                newSet.Add(sorted_allBounds[0]);
                double xMin = sorted_allBounds[0].xMin;
                double xMax = sorted_allBounds[0].xMax;
                double yMin = sorted_allBounds[0].yMin;
                double yMax = sorted_allBounds[0].yMax;

                sorted_allBounds.RemoveAt(0);

                //循环剩余的，看是否在本组里，直到结束
                int nbounds = sorted_allBounds.Count;
                for (int i = nbounds - 1; i >= 0; i = i - 1)
                {
                    shiwBoundary pl3d = sorted_allBounds[i];
                    if (pl3d.xMax <= xMax && pl3d.yMax <= yMax && pl3d.xMin >= xMin && pl3d.yMin >= yMin)
                    {
                        pl3d.Type = SurfaceBoundaryType.Hide;
                        newSet.Add(pl3d);
                        sorted_allBounds.RemoveAt(i);
                    }
                }

                //增加完整的一组边界：第一个为outer，剩下的都是hide
                allBoundaries.Add(newSet);
            }
            #endregion

            #region【3】设置路径
            string currentDir = Path.GetDirectoryName(db.Filename);
            string newDir = Path.GetDirectoryName(db.Filename) + "\\" + Path.GetFileNameWithoutExtension(db.Filename) + "-白化边界" +DateTime.Now.ToString("yyyyMMddHHMMss");
            Directory.CreateDirectory(newDir);
            #endregion

            #region【4】导出
            int iFile = 1;
            foreach (List<shiwBoundary> oneSetBoundary in allBoundaries)
            {
                string strFileName = newDir + "\\" + iFile + ".bln";
                FileInfo f = new FileInfo(strFileName);
                
                IOHandler.export_Boundary_Bln(oneSetBoundary, strFileName);
                iFile = iFile + 1;
            }


            cadHandler.ExportDXF_shiwBoundaries(allBoundaries, newDir + "\\" + "白化边界.dxf");

            #endregion

            ed.WriteMessage("\n导出完毕！导出路径：" + newDir.ToString());
        }
        #endregion


        #region 【施工BIM切片】1/4:生成标准的EXCEL表
        [CommandMethod("shiw-CPlan-excel")]
        public void shiw_CPlan_excel()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("施工BIM-导出");
                GetCivilObject();
                shiw_export_CPlan_excel form = new shiw_export_CPlan_excel(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【施工BIM切片】2/4:根据施工进度表格创建采样线
        [CommandMethod("shiw-CPlan-sampleLines")]
        public void shiw_CPlan_sampleLines()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("施工BIM-创建采样线");
                GetCivilObject();
                shiw_read_CPlan form = new shiw_read_CPlan(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【施工BIM切片】3/4:根据采样线创建工程量列表
        [CommandMethod("shiw-CPlan-matLists")]
        public void shiw_CPlan_matLists()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("施工BIM-创建工程量");
                GetCivilObject();
                shiw_gen_add_CPlan_matList form = new shiw_gen_add_CPlan_matList(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion

        #region 【施工BIM切片】4/4:根据工程量列表批量切片
        [CommandMethod("shiw-CPlan-BIMsection")]
        public void shiw_CPlan_BIMsection()
        {
            AuthManger auth = AuthManger.getInstance("shiw_C3D");
            if (auth.CheckAuthorization())
            {
                auth.Log("施工BIM-创建批量切片");
                GetCivilObject();
                shiw_export_CPlan_BIMsection form = new shiw_export_CPlan_BIMsection(db, civDoc, ed);
                Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(System.IntPtr.Zero, form, false);
            }
        }
        #endregion



        #region 【帮助】
        [CommandMethod("shiw-help")]
        public void shiw_help()
        {
            System.Diagnostics.Process.Start("https://www.bilibili.com/video/av78727216");
            //AuthManger auth = AuthManger.getInstance("shiw_C3D");
            //if (auth.CheckAuthorization())
            //{
            //    auth.Log("帮助");
            //    System.Diagnostics.Process.Start("https://www.bilibili.com/video/av78727216");
            //}
        }
        #endregion


        #region 【Math.Net测试】
        [CommandMethod("shiw-mathNet")]
        public void shiw_mathnet()
        {
            //// data points: we compute y perfectly but then add strong random noise to it
            //var rnd = new Random(1);
            //var xdata = new double[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 128, 129, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140, 141, 142, 143, 144, 145, 146, 147, 148, 149, 150, 151, 152, 153, 154, 155, 156, 157, 158, 159, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175, 176, 177, 178, 179, 180, 181, 182, 183, 184, 185, 186, 187, 188, 189, 190, 191, 192, 193, 194, 195, 196, 197, 198, 199, 200, 201, 202, 203, 204, 205, 206, 207, 208, 209, 210, 211, 212, 213, 214, 215, 216, 217, 218, 219, 220, 221, 222, 223, 224, 225, 226, 227, 228, 229, 230, 231, 232, 233, 234, 235, 236, 237, 238, 239, 240, 241, 242, 243, 244, 245, 246, 247, 248, 249, 250, 251, 252, 253, 254, 255, 256, 257, 258, 259, 260, 261, 262, 263, 264, 265, 266, 267, 268, 269, 270, 271, 272, 273, 274, 275, 276, 277, 278, 279, 280, 281, 282, 283, 284, 285, 286, 287, 288, 289, 290, 291, 292, 293, 294, 295, 296, 297, 298, 299, 300, 301, 302, 303, 304, 305, 306, 307, 308, 309, 310, 311, 312, 313, 314, 315, 316, 317, 318, 319, 320, 321, 322, 323, 324, 325, 326, 327, 328, 329, 330, 331, 332, 333, 334, 335, 336, 337 };
            //var ydata = new double[] { 0.8058, 0.8603, 0.9213, 0.9791, 1.042, 1.1041, 1.1529, 1.2055, 1.2573, 1.3044, 1.3636, 1.4101, 1.4489, 1.4887, 1.5277, 1.5623, 1.6019, 1.6302, 1.6559, 1.6845, 1.7017, 1.7162, 1.7357, 1.75, 1.7529, 1.7624, 1.765, 1.7607, 1.7616, 1.7505, 1.7318, 1.7241, 1.7054, 1.6752, 1.654, 1.6252, 1.5878, 1.5604, 1.5335, 1.4901, 1.4576, 1.4202, 1.3701, 1.3284, 1.2826, 1.2227, 1.1725, 1.1231, 1.0629, 1.011, 0.9549, 0.894, 0.8411, 0.7794, 0.7118, 0.649, 0.586, 0.5181, 0.4547, 0.3932, 0.3209, 0.2519, 0.1844, 0.1114, 0.0388, -0.0256, -0.0925, -0.1596, -0.2282, -0.3006, -0.3761, -0.4428, -0.511, -0.584, -0.6514, -0.7107, -0.7763, -0.8472, -0.913, -0.975, -1.0433, -1.1028, -1.1648, -1.2254, -1.2847, -1.3376, -1.3887, -1.4306, -1.458, -1.4944, -1.5317, -1.5577, -1.5859, -1.6141, -1.6403, -1.6645, -1.6789, -1.688, -1.6946, -1.6955, -1.6983, -1.6994, -1.6961, -1.6906, -1.6839, -1.6692, -1.652, -1.6351, -1.6136, -1.5935, -1.5715, -1.5433, -1.5145, -1.4862, -1.4532, -1.4215, -1.3881, -1.3464, -1.3035, -1.2595, -1.2053, -1.1605, -1.1079, -1.049, -0.9999, -0.9443, -0.88, -0.8234, -0.7616, -0.6958, -0.6356, -0.5682, -0.496, -0.4328, -0.3617, -0.28, -0.2058, -0.1258, -0.0444, 0.0264, 0.1046, 0.1803, 0.2531, 0.3351, 0.4132, 0.4873, 0.5688, 0.643, 0.7138, 0.7872, 0.8596, 0.9293, 0.996, 1.0576, 1.1229, 1.1948, 1.2566, 1.3246, 1.3934, 1.4459, 1.506, 1.5589, 1.6079, 1.6595, 1.7047, 1.7486, 1.7965, 1.8359, 1.8706, 1.9081, 1.9327, 1.9547, 1.9812, 1.9979, 2.0125, 2.0299, 2.0351, 2.0368, 2.0477, 2.0456, 2.0407, 2.0403, 2.0346, 2.0125, 2.0029, 1.9846, 1.958, 1.9406, 1.9176, 1.8885, 1.8623, 1.8295, 1.7926, 1.7616, 1.7226, 1.6776, 1.6464, 1.6018, 1.5555, 1.52, 1.4659, 1.4146, 1.3698, 1.3204, 1.2685, 1.2236, 1.1652, 1.1005, 1.0501, 0.9904, 0.9233, 0.8654, 0.8108, 0.7505, 0.6925, 0.6353, 0.5758, 0.5103, 0.4562, 0.3929, 0.3288, 0.2668, 0.2072, 0.1479, 0.0965, 0.0355, -0.0269, -0.0891, -0.1505, -0.2093, -0.271, -0.3231, -0.3795, -0.4271, -0.4664, -0.5078, -0.5582, -0.6014, -0.6427, -0.6874, -0.7227, -0.7498, -0.7802, -0.8038, -0.8235, -0.8446, -0.8585, -0.8676, -0.8724, -0.8796, -0.89, -0.8935, -0.8949, -0.8999, -0.8966, -0.8907, -0.8921, -0.8884, -0.8749, -0.8642, -0.8544, -0.842, -0.8279, -0.8141, -0.7897, -0.7637, -0.7317, -0.6977, -0.6675, -0.6311, -0.5967, -0.5704, -0.5426, -0.5077, -0.4648, -0.4175, -0.3801, -0.3444, -0.2978, -0.2492, -0.2017, -0.1473, -0.092, -0.0438, 0.0173, 0.0736, 0.1249, 0.1812, 0.2392, 0.2972, 0.3602, 0.4092, 0.4574, 0.5081, 0.5551, 0.6063, 0.6618, 0.7161, 0.7702, 0.8205, 0.8627, 0.9095, 0.9568, 0.9973, 1.0469, 1.0915, 1.1337, 1.1793, 1.2149, 1.2438, 1.2789, 1.3139, 1.3429, 1.3738, 1.3994, 1.4178, 1.4384, 1.4589, 1.479, 1.4955, 1.5021, 1.5056, 1.508, 1.5095, 1.5015, 1.4975, 1.4875, 1.4731, 1.4587, 1.4416, 1.4226, 1.4031, 1.383, 1.3576, 1.3338, 1.3031, 1.2702 };
            //var w = Math.Abs(ydata.Max()- ydata.Min());

            //// build matrices
            //var X = DenseMatrix.OfColumns(new[] {new DenseVector(Enumerable.Repeat(1d , xdata.Length).ToArray()),
            //                                        new DenseVector(xdata.Select(t => Math.Sin(w*t)).ToArray()),
            //                                        new DenseVector(xdata.Select(t => Math.Cos(w*t)).ToArray())
            //                                        }
            //                                );
            //var y = new DenseVector(ydata);

            //// solve
            //var p = X.QR().Solve(y);
            //var a = p[0];
            //var b = SpecialFunctions.Hypotenuse(p[1], p[2]);
            //var c = Math.Atan2(p[2], p[1]);

            //GetCivilObject();
            //ed.WriteMessage("\na:" + a + ", b:" + b + ", c:" + c + ", w:" + w);

            ////原始线
            //Point2dCollection pts = new Point2dCollection();
            //int i = 0;
            //foreach (double x in xdata)
            //{
            //    pts.Add(new Point2d(x,y[i]));
            //    i = i + 1;
            //}
            //cadHandler.draw_PolyLine(doc, db, ed, pts);

            ////拟合线
            //Point2dCollection pts0 = new Point2dCollection();
            //for (double xx = 0; xx < xdata.Last(); xx = xx + 1)
            //{
            //    pts0.Add(new Point2d(xx, a + b * Math.Sin(w * xx + c) ));
            //}
            //cadHandler.draw_PolyLine(doc, db, ed, pts0);
        }
        #endregion

        public void GetCivilObject()
        {
            Autodesk.AutoCAD.ApplicationServices.DocumentCollection docCol = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager;
            doc = docCol.MdiActiveDocument;
            db = doc.Database;
            ed = doc.Editor;
            civDoc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
        }
    }//commands class

}//namespace
