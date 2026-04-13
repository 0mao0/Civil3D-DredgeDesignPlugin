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
    public partial class shiw_gen_shiwframe : Form
    {
        List<BlockReference> dBolcks = new List<BlockReference>();
        List<ObjectId> frameIds =  new List<ObjectId>();
        CivilDocument m_civDoc;
        Database m_db;
        Editor m_ed;

        public shiw_gen_shiwframe()
        {
            InitializeComponent();
        }// shiw_put_shiwframe()

        public shiw_gen_shiwframe(Database db, CivilDocument civDoc, Editor ed)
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
            cmbox_shiwframe.Items.Clear();
            frame_stats.ResetText();
            txt_date.Text = DateTime.Now.ToString("yyyy.MM");

            dBolcks.Clear();
            frameIds.Clear();
        }//shiw_put_shiwframe(Database db, CivilDocument civDoc)

        private void shiw_put_shiwframe_Load(object sender, EventArgs e)
        {
            using (Transaction tr = m_db.TransactionManager.StartTransaction())
            {
                var modelSpaceBtr = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(m_db), OpenMode.ForRead);
                var brclass = RXObject.GetClass(typeof(BlockReference));

                var blocks = modelSpaceBtr
                    .Cast<ObjectId>()  //做成IEnumerable<>，然后才可以使用LinQ
                    .Where(id => id.ObjectClass == brclass)  //通过id.objectType来确认
                    .Select(id => (BlockReference)tr.GetObject(id, OpenMode.ForRead));
                    //.GroupBy(br => ((BlockTableRecord)tr.GetObject(br.DynamicBlockTableRecord, OpenMode.ForRead)).Name);

                foreach (BlockReference block in blocks)
                {
                    dBolcks.Add(block);
                    cmbox_shiwframe.Items.Add(block.Name);
                }

                if (blocks.Count() > 0)
                {
                    cmbox_shiwframe.SelectedIndex = 0;
                }
            }


        }//shiw_put_shiwframe_Load

        private void cmbox_shiwframe_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }//cmbox_alignment_SelectedIndexChanged

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
            m_ed.WriteMessage("已退出'批装图框'操作");
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            List<ObjectId> sortedViewIds = new List<ObjectId>();
            if (dBolcks.Count == 0 )
            {
                DialogResult result0 = MessageBox.Show("无图框块，请从《shiw标准图框.dwg》中复制!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            else if (frameIds.Count == 0)
            {
                DialogResult result0 = MessageBox.Show("未选择有效的图框外轮廓!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            else
            {
                //sortedViewIds = sortByStation(frameIds);
            }


            //依次摆放
            cadHandler.create_new_layer(m_db, m_ed, "批装图框", 1);
            int iSection = 0;
            int iFrame = -1;
            for (iSection = 0; iSection < frameIds.Count(); iSection = iSection + 1)
            {
                //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "批装图框...请耐心等待运行中");
                //iSection = iSection + 1;
                iFrame = iFrame + 1;
                using (Transaction tr = m_db.TransactionManager.StartTransaction())
                {
                    //[1]打开块列表
                    BlockTable acBlkTbl;
                    acBlkTbl = tr.GetObject(m_db.BlockTableId, OpenMode.ForRead) as BlockTable;
                    BlockTableRecord acBlkTblRec;
                    acBlkTblRec = tr.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                    //[2]读取当前外轮廓大小
                    Polyline frame = commandHandler.GetOpenObject<Polyline>(m_db, frameIds[iSection]);
                    Point3d minP = frame.Bounds.Value.MinPoint;
                    Point3d maxP = frame.Bounds.Value.MaxPoint;
                    double h = Math.Abs(maxP.Y - minP.Y);

                    BlockReference shiwFrame = dBolcks[cmbox_shiwframe.SelectedIndex];
                    Point3d shiw_minP = shiwFrame.Bounds.Value.MinPoint;
                    Point3d shiw_maxP = shiwFrame.Bounds.Value.MaxPoint;
                    double shiw_h = Math.Abs(shiw_maxP.Y - shiw_minP.Y);

                    double ratio = h / shiw_h;

                    using (BlockReference acBlkRef = new BlockReference(minP, dBolcks[cmbox_shiwframe.SelectedIndex].Id))
                    {
                        acBlkRef.ScaleFactors = new Scale3d(ratio);

                        acBlkTblRec.AppendEntity(acBlkRef);
                        tr.AddNewlyCreatedDBObject(acBlkRef, true);
                    }

                    using (Circle al = new Circle(minP,new Vector3d(0,0,1) ,100))
                    {
                        acBlkTblRec.AppendEntity(al);
                        tr.AddNewlyCreatedDBObject(al, true);
                    }

                    tr.Commit();
                }

                //ed.WriteMessage("\n成功修改" + n.ToString() + "个横断面图");
            }


            //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "点旋归正...请耐心等待运行中");
            //for (int i = 0; i < lineListIds.Count; i = i + 1)
            //{                
            //    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / lineListIds.Count));

            //}
            //DialogWindowsManager.CloseWaitingAndProgressForm();

            //string info;
            //info = "\n【原测线共】：" +lineListIds.Count.ToString() + "条";
            //info = info + "\n【  已重复】：" + repeatItemCount.ToString() + "条";
            //info = info+ "\n【成功旋转】：" +suceesItemCount.ToString() + "条";
            //if (faliureItemCount != 0)
            //{
            //    info = info + "\n【失败旋转】：" + faliureItemCount.ToString() + "条，位于图层：05shiw点旋归正_失败";                    
            //}

            //DialogResult result = MessageBox.Show(info, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //m_ed.WriteMessage(info);

            Close();
            m_ed.WriteMessage("\n完成'批装图框'操作");            
        }//btn_ok_Click

        //框选按钮
        private void button1_Click(object sender, EventArgs e)
        {
            frame_stats.ResetText();
            frameIds.Clear();

            PromptSelectionOptions frameSelection = new PromptSelectionOptions();
            frameSelection.MessageForAdding = "继续选择外轮廓";
            frameSelection.MessageForRemoval = "删除外轮廓";
            TypedValue[] filterList = new TypedValue[]
                {
                    new TypedValue((int)DxfCode.Operator, "<and"),
                    new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                    new TypedValue((int)DxfCode.LayerName, "批装图框"),
                    new TypedValue((int)DxfCode.Operator, "and>")
                };
            SelectionFilter filterType = new SelectionFilter(filterList);
            PromptSelectionResult frameSelectionRst = m_ed.GetSelection(frameSelection, filterType);
            if (frameSelectionRst.Status != PromptStatus.OK) return;

            //所有断面图view的边框情况
            int nFrames = frameSelectionRst.Value.GetObjectIds().Count();
            for (int i = 0; i < nFrames; i = i + 1)
            {
                ObjectId id = frameSelectionRst.Value.GetObjectIds()[i];
                frameIds.Add(id);
            }
            frame_stats.Text = "共选择 "+ nFrames.ToString()+" 个有效图框";
        }//btn_ok_Click

        
        //每次变化都计算一下推荐值
        private void initialCase_calculation()
        {
            frame_stats.ResetText();
            if (dBolcks.Count() == 0) return;

            double recommendRatio = 0.0;
            for (int i = 0; i < dBolcks.Count(); i = i + 1)
            {
                //SectionView iSectionView = commandHandler.GetWriteObject<SectionView>(m_db, dBolcks[i]);
                //double length1 = Math.Abs(iSectionView.Bounds.Value.MaxPoint.X - iSectionView.Bounds.Value.MinPoint.X);
                //double height1 = Math.Abs(iSectionView.Bounds.Value.MaxPoint.Y - iSectionView.Bounds.Value.MinPoint.Y);
                //if (length1 / frameWidth > recommendRatio) recommendRatio = length1 / frameWidth;

                //List<Point2d> tempSecViewPts = new List<Point2d>();
                //tempSecViewPts.Add(new Point2d(0.0, 0.0));
                //tempSecViewPts.Add(new Point2d(0.0 + length1, 0.0));
                //tempSecViewPts.Add(new Point2d(0.0 + length1, 0.0 - height1));
                //tempSecViewPts.Add(new Point2d(0.0, 0 - height1));
                //secViewPts.Add(tempSecViewPts);
            }
            frame_stats.Text = "共选择" + dBolcks.Count().ToString() + "个横断面";
            //label15.Text = "建议值≥ 1:" + recommendRatio.ToString("0.0");
        }

        //根据位置对所有的断面sectionView进行重新排序
        private List<ObjectId> sortByStation(List<ObjectId> listA)
        {
            List<ObjectId> newlist = new List<ObjectId>();
            List<double> stationList = new List<double>();

            for (int i = 0; i < listA.Count(); i = i + 1)
            {
                SectionView iSectionView = commandHandler.GetOpenObject<SectionView>(m_db, listA[i]);
                SectionOverrideCollection s = iSectionView.GraphOverrides;
                Autodesk.Civil.DatabaseServices.Section sect = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Section>(m_db, s[0].SectionId);

                if (i == 0)
                {
                    newlist.Add(listA[i]);
                    stationList.Add(sect.Station);
                }                    
                else
                {
                    for (int j = 0; j < newlist.Count(); j = j + 1)
                    {
                        if (sect.Station >= stationList[j])
                        {
                            newlist.Insert(j, listA[i]);
                            stationList.Add(sect.Station);
                            break;
                        }
                    }
                    newlist.Insert(0, listA[i]);
                    stationList.Insert(0,sect.Station);
                }

            }
            return newlist;
        }


         //获取所有的块
        //Using the above, you just open the BlockTableRecord whose references you need,
        //and call GetBlockReferences() on the open BlockTableRecord, and use foreach() to iterate over the blocks.
        //If you only want block references from model space, 
        //you can simply check the BlockId property of each BlockReference 
        //and compare it to the ObjectId of the model space BlockTableRecord, 
        //to filter out BlockReferences that aren't in model space. 
        //If you wanted only BlockReferences inserted into paper space, 
        //you can do the same as described above, 
        //except comparing the BlockId property of each BlockReference to the ObjectId of the paper space BlockTableRecord.
        //private static IEnumerable<BlockReference> GetBlockReferences(this BlockTableRecord btr, OpenMode mode = OpenMode.ForRead, bool directOnly = true)
        //{
        //    if (btr == null)
        //        throw new ArgumentNullException("btr");

        //    var tr = btr.Database.TransactionManager.TopTransaction;
        //    if (tr == null)
        //        throw new InvalidOperationException("No transaction");

        //    var ids = btr.GetBlockReferenceIds(directOnly, true);
        //    int cnt = ids.Count;
        //    for (int i = 0; i < cnt; i++)
        //    {
        //        yield return (BlockReference)tr.GetObject(ids[i], mode, false, false);
        //    }

        //    if (btr.IsDynamicBlock)
        //    {
        //        BlockTableRecord btr2 = null;
        //        var blockIds = btr.GetAnonymousBlockIds();
        //        cnt = blockIds.Count;
        //        for (int i = 0; i < cnt; i++)
        //        {
        //            btr2 = (BlockTableRecord)tr.GetObject(blockIds[i], OpenMode.ForRead, false, false);
        //            ids = btr2.GetBlockReferenceIds(directOnly, true);
        //            int cnt2 = ids.Count;
        //            for (int j = 0; j < cnt2; j++)
        //            {
        //                yield return (BlockReference)tr.GetObject(ids[j], mode, false, false);
        //            }
        //        }
        //    }
        //}


    }
}
