using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ionic.Zip;
using System.IO;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices.Styles;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil;
using civSurface = Autodesk.Civil.DatabaseServices.Surface;
using Shiw.Widget.ProgressBar;
using System.Windows.Forms;
using netDxf;
using System.Data;
using System.Collections;

namespace shiw_C3D.Handler
{
    class cadHandler
    {

        #region 【0】图层layer类操作

        //创建新的图层 
        public static ObjectId create_new_layer(Database db, Editor ed, string newLayerName, short colorIndex)
        {
            ObjectId layerId = ObjectId.Null;

            if (colorIndex >= 256)
            {
                Random ra = new Random();
                colorIndex = (short)(ra.Next(1, 255));
            }


            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = commandHandler.GetWriteObject<LayerTable>(db, db.LayerTableId);
                if (allLayerTable.Has(newLayerName) == false)
                {
                    using (LayerTableRecord acLyrTblRec = new LayerTableRecord())
                    {
                        acLyrTblRec.Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
                        acLyrTblRec.Name = newLayerName;
                        allLayerTable.Add(acLyrTblRec);
                        tr.AddNewlyCreatedDBObject(acLyrTblRec, true);
                        layerId = acLyrTblRec.ObjectId;
                    }
                }
                else
                {
                    LayerTableRecord mainLayer = tr.GetObject(allLayerTable[newLayerName], OpenMode.ForWrite) as LayerTableRecord;
                    layerId = mainLayer.ObjectId;
                }
                tr.Commit();
            }
            return layerId;
        }

        //删除新的图层 
        public static bool delete_layer_withAllObjects(Database db, Editor ed, string layerName)
        {
            if (layerName == "0")
            {
                ed.WriteMessage("Layer '0' cannot be deleted.\n");
                return false;
            }


            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                var layerTable = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                if (!layerTable.Has(layerName))
                {
                    ed.WriteMessage("Layer '" + layerName + "' not found.\n");
                    return false;
                }
                try
                {
                    var layerId = layerTable[layerName];
                    if (db.Clayer == layerId)
                    {
                        ed.WriteMessage("当前图层，无法删除\n");
                        return false;
                    }

                    var layer = (LayerTableRecord)tr.GetObject(layerId, OpenMode.ForWrite);
                    layer.IsLocked = false;
                    var blockTable = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    foreach (var btrId in blockTable)
                    {
                        var block = (BlockTableRecord)tr.GetObject(btrId, OpenMode.ForRead);
                        foreach (var entId in block)
                        {
                            var ent = (Autodesk.AutoCAD.DatabaseServices.Entity)tr.GetObject(entId, OpenMode.ForRead);
                            if (ent.Layer == layerName)
                            {
                                ent.UpgradeOpen();
                                ent.Erase();
                            }
                        }
                    }
                    layer.Erase();
                    tr.Commit();
                }
                catch (System.Exception e)
                {
                    ed.WriteMessage("删除图层时出错\n" + e + "\n");
                    return false;
                }
            }

            return true;
        }


        //解锁所有图层
        public static void unlockAllLayers(Document acDoc, Database acCurDb)
        {
            using (Transaction m_trans = acCurDb.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = m_trans.GetObject(acCurDb.LayerTableId, OpenMode.ForRead) as LayerTable;
                //ed.WriteMessage("\n打开锁定图层单元");
                foreach (ObjectId id in allLayerTable)
                {
                    LayerTableRecord invisibleLayer = m_trans.GetObject(id, OpenMode.ForWrite) as LayerTableRecord;

                    if (invisibleLayer.IsLocked == true)
                    {
                        invisibleLayer.IsLocked = false;
                    }
                }
                m_trans.Commit();
            }
        }

        //删除不可见图层
        public static void deleteAllInvisibaleLayers(Document acDoc, Database acCurDb)
        {
            using (Transaction m_trans = acCurDb.TransactionManager.StartTransaction())
            {
                LayerTable allLayerTable = commandHandler.GetOpenObject<LayerTable>(acCurDb, acCurDb.LayerTableId);
                //acDoc.Editor.WriteMessage("\n删除所有隐藏、冻结的图层单元");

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

                        //首先删除图层上的元素
                        try
                        {
                            BlockTable blockTable = m_trans.GetObject(acCurDb.BlockTableId, OpenMode.ForWrite) as BlockTable;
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
                            acDoc.Editor.WriteMessage("删除隐藏图层单元时出错: " + e.Message);
                        }

                        //删除这个图层
                        EraseLayer(acDoc, acCurDb, invisibleLayer.Name);
                    }
                }
                m_trans.Commit();
            }

            return;
        }

        //删除指定图层
        public static void EraseLayer(Document acDoc, Database acCurDb, string sLayerName)
        {

            // Start a transaction
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the Layer table for read
                LayerTable acLyrTbl;
                acLyrTbl = acTrans.GetObject(acCurDb.LayerTableId, OpenMode.ForRead) as LayerTable;

                //string sLayerName = "ABC";



                if (acLyrTbl.Has(sLayerName) == true)
                {
                    // Check to see if it is safe to erase layer
                    ObjectIdCollection acObjIdColl = new ObjectIdCollection();
                    acObjIdColl.Add(acLyrTbl[sLayerName]);
                    acCurDb.Purge(acObjIdColl);

                    if (acObjIdColl.Count > 0)
                    {
                        LayerTableRecord acLyrTblRec;
                        acLyrTblRec = acTrans.GetObject(acObjIdColl[0], OpenMode.ForWrite) as LayerTableRecord;

                        try
                        {
                            // Erase the unreferenced layer
                            acLyrTblRec.Erase(true);

                            // Save the changes and dispose of the transaction
                            acTrans.Commit();
                        }
                        catch (Autodesk.AutoCAD.Runtime.Exception Ex)
                        {
                            // Layer could not be deleted
                            Autodesk.AutoCAD.ApplicationServices.Application.ShowAlertDialog("Layers can not be deleted:\n" + Ex.Message);
                        }
                    }
                }
            }
        }

        //purge掉没用的object
        public static void PurgeUnreferencedLayers(Document acDoc, Database acCurDb)
        {
            // Start a transaction
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the Layer table for read
                LayerTable acLyrTbl;
                acLyrTbl = acTrans.GetObject(acCurDb.LayerTableId, OpenMode.ForRead) as LayerTable;

                // Create an ObjectIdCollection to hold the object ids for each table record
                ObjectIdCollection acObjIdColl = new ObjectIdCollection();

                // Step through each layer and add iterator to the ObjectIdCollection
                foreach (ObjectId acObjId in acLyrTbl)
                {
                    acObjIdColl.Add(acObjId);
                }

                // Remove the layers that are in use and return the ones that can be erased
                acCurDb.Purge(acObjIdColl);

                // Step through the returned ObjectIdCollection
                // and erase each unreferenced layer
                foreach (ObjectId acObjId in acObjIdColl)
                {
                    SymbolTableRecord acSymTblRec;
                    acSymTblRec = acTrans.GetObject(acObjId, OpenMode.ForWrite) as SymbolTableRecord;

                    try
                    {
                        // Erase the unreferenced layer
                        acSymTblRec.Erase(true);
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception Ex)
                    {
                        // Layer could not be deleted
                        Autodesk.AutoCAD.ApplicationServices.Application.ShowAlertDialog("Error:\n" + Ex.Message);
                    }
                }

                // Commit the changes and dispose of the transaction
                acTrans.Commit();
            }
        }
        #endregion


        #region 【1】文字Text\字体Font类操作
        //创建文字样式shiwFont
        public static ObjectId shiwFontId(Database db)
        {
            ObjectId textstyleid = new ObjectId();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                TextStyleTable alltextStyle = trans.GetObject(db.TextStyleTableId, OpenMode.ForWrite) as TextStyleTable;
                string stylename = "shiwFont";

                //查询是否包含shiwFont样式，若果不包含就创建该文字样式，包含就取出。
                if (!alltextStyle.Has(stylename))
                {
                    TextStyleTableRecord str = new TextStyleTableRecord();
                    str.Name = "shiwFont";
                    str.FileName = "simplex";
                    str.BigFontFileName = "gbcbig";
                    textstyleid = alltextStyle.Add(str);
                    trans.AddNewlyCreatedDBObject(str, true);
                    trans.Commit();
                }
                else
                {
                    foreach (ObjectId id in alltextStyle)
                    {
                        TextStyleTableRecord str0 = trans.GetObject(id, OpenMode.ForRead) as TextStyleTableRecord;
                        if (str0.Name == "shiwFont")
                        {
                            textstyleid = id;
                        }
                    }
                }
            }
            return textstyleid;
        }

        //创建高程文字
        public static ObjectId gen_TextZ(Database db, Document doc, Point3d textGis, string layerName, short colorIndex)
        {
            ObjectId textId = new ObjectId();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                try
                {
                    using (DBText acText = new DBText())
                    {
                        acText.TextStyleId = cadHandler.shiwFontId(db);
                        acText.Layer = layerName;
                        acText.Position = textGis;
                        acText.Height = 1;
                        acText.WidthFactor = 0.8;
                        acText.TextString = textGis.Z.ToString();
                        acBlkTblRec.AppendEntity(acText);
                        tr.AddNewlyCreatedDBObject(acText, true);
                    }
                }
                catch
                {
                }
                tr.Commit();
            }
            return textId;

        }//gen_Text


        //创建文字
        public static ObjectId gen_Text(Database db, Document doc, Point3d textGis, string layerName, short colorIndex, string text)
        {
            ObjectId textId = new ObjectId();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                try
                {
                    using (DBText acText = new DBText())
                    {
                        acText.TextStyleId = cadHandler.shiwFontId(db);
                        acText.Layer = layerName;
                        acText.Position = textGis;
                        acText.Height = 1;
                        acText.WidthFactor = 0.8;
                        acText.TextString = text;
                        acBlkTblRec.AppendEntity(acText);
                        tr.AddNewlyCreatedDBObject(acText, true);
                    }
                }
                catch
                {
                }
                tr.Commit();
            }
            return textId;

        }//gen_Text

        #endregion


        #region 【2】曲面surface类操作
        //创建新的曲面
        public static ObjectId gen_surface(Database db, CivilDocument civDdoc, string name)
        {
            ObjectId id = new ObjectId();

            foreach (ObjectId tinSurfaceId in civDdoc.GetSurfaceIds())
            {
                TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(db, tinSurfaceId);
                if (oSurface == null) continue;

                if (oSurface.Name == name)
                    return tinSurfaceId;
            }


            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                try
                {
                    id = TinSurface.Create(db, name);
                }
                catch
                {
                }
                tr.Commit();
            }
            return id;
        }


        //通过无数个closed Polyline定义曲面
        public static ObjectId createSurface_from_polygons(Database db, CivilDocument civDdoc, ObjectIdCollection polygonIds)
        {
            ObjectId id = new ObjectId();

            //[1]创建一个新的曲面
            id = gen_surface(db, civDdoc, "shiwTempSurf" + DateTime.Now.ToString("HHMMss"));

            #region//[2]读取所有的polygon，提取所有点
            Point3dCollection allPt3ds = new Point3dCollection();
            foreach (ObjectId polyId in polygonIds)
            {
                Polyline poly = commandHandler.GetOpenObject<Polyline>(db, polyId);

                if (poly == null) continue;
                if (poly.NumberOfVertices == 0) continue;

                Point3dCollection pt3ds = new Point3dCollection();
                poly.GetStretchPoints(pt3ds);

                foreach (Point3d p in pt3ds)
                {
                    allPt3ds.Add(p);
                }
            }
            #endregion

            //[3]添加上述点
            TinSurface oSurface = commandHandler.GetWriteObject<TinSurface>(db, id);
            if (allPt3ds.Count == 0) return id;
            oSurface.AddVertices(allPt3ds);


            //[4]添加边界，第一个是“外部”，后面都是“显示”
            SurfaceDefinitionBoundaries surfaceBoundaries = oSurface.BoundariesDefinition;
            surfaceBoundaries.AddBoundaries(polygonIds, 1.0, SurfaceBoundaryType.Outer, true);//程序只认第一个

            if (polygonIds.Count > 1)
            {
                polygonIds.RemoveAt(0);
                surfaceBoundaries.AddBoundaries(polygonIds, 1.0, SurfaceBoundaryType.Show, true);
            }
            oSurface.Rebuild();

            return id;
        }

        //删除并创建新的TIN曲面
        public static ObjectId delete_gen_surface(Database db, CivilDocument civDdoc, string name)
        {
            ObjectId tinSurfaceId = new ObjectId();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id0 in civDdoc.GetSurfaceIds())
                {
                    Autodesk.Civil.DatabaseServices.Surface oSurface = commandHandler.GetWriteObject<Autodesk.Civil.DatabaseServices.Surface>(db, id0);
                    if (oSurface is TinSurface && oSurface.Name == name)
                    {
                        oSurface.Erase();
                        break;
                    }
                }

                tinSurfaceId = TinSurface.Create(db, name);
                tr.Commit();
            }
            return tinSurfaceId;
        }

        //删除并创建新的体积曲面
        public static ObjectId delete_gen_VolumeSurface(Database db, CivilDocument civDdoc, string name, ObjectId oriId, ObjectId newId)
        {
            ObjectId tinVolumeSurfaceId = new ObjectId();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id0 in civDdoc.GetSurfaceIds())
                {
                    Autodesk.Civil.DatabaseServices.Surface oSurface = commandHandler.GetWriteObject<Autodesk.Civil.DatabaseServices.Surface>(db, id0);
                    if (oSurface is TinVolumeSurface && oSurface.Name == name)
                    {
                        oSurface.Erase();
                        break;
                    }
                }

                tinVolumeSurfaceId = TinVolumeSurface.Create(name, oriId, newId);

                tr.Commit();
            }
            return tinVolumeSurfaceId;
        }

        //删除TIN曲面
        public static bool delete_surface(Database db, CivilDocument civDdoc, string name)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id0 in civDdoc.GetSurfaceIds())
                {
                    Autodesk.Civil.DatabaseServices.Surface oSurface =
                        commandHandler.GetWriteObject<Autodesk.Civil.DatabaseServices.Surface>(db, id0);
                    if (oSurface is TinSurface && oSurface.Name == name)
                    {
                        oSurface.Erase();
                        break;
                    }
                }

                tr.Commit();
            }
            return true;
        }

        //删除体积曲面
        public static bool delet_VolumeSurface(Database db, CivilDocument civDdoc, string name)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id0 in civDdoc.GetSurfaceIds())
                {
                    Autodesk.Civil.DatabaseServices.Surface oSurface =
                        commandHandler.GetWriteObject<Autodesk.Civil.DatabaseServices.Surface>(db, id0);
                    if (oSurface is TinVolumeSurface && oSurface.Name == name)
                    {
                        oSurface.Erase();
                        break;
                    }
                }

                tr.Commit();
            }
            return true;
        }

        //判断曲面是否存在
        public static bool surfaceExisted(Database db, CivilDocument civDdoc, string name)
        {
            TinSurface oSurface = null;
            foreach (ObjectId tinSurfaceId in civDdoc.GetSurfaceIds())
            {
                oSurface = commandHandler.GetWriteObject<TinSurface>(db, tinSurfaceId);
                if (oSurface != null)
                {
                    if (oSurface.Name == name)
                        return true;
                }
            }
            return false;
        }

        //创建曲面样式shiwSurfaceStyle（空白）
        public static ObjectId shiwSurfaceId(Database db, CivilDocument civDoc, string styleName)
        {
            ObjectId surfstyleid = new ObjectId();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                SurfaceStyleCollection surfStyles = civDoc.Styles.SurfaceStyles;
                //string stylename = "shiwSurfaceStyle_onlyTrianlge";

                //查询是否包含stylenamet样式
                if (!surfStyles.Contains(styleName))
                {
                    surfstyleid =  civDoc.Styles.SurfaceStyles.Add(styleName);
                    trans.Commit();
                }
                else
                {
                    surfstyleid = civDoc.Styles.SurfaceStyles[styleName];
                }
            }
            return surfstyleid;
        }

        //创建特定曲面样式(挖填)
        public static ObjectId shiwCutFill_SurfStyleId(Document doc, Database db, CivilDocument civDoc, short colorIndex)
        {
            ObjectId shiwCutFill_Sytle_id = ObjectId.Null;
            string styleName = "shiw_Cut_Fill";

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                SurfaceStyleCollection surfStyles = civDoc.Styles.SurfaceStyles;

                //查询是否包含stylenamet样式
                if (!surfStyles.Contains(styleName))
                {
                    shiwCutFill_Sytle_id = civDoc.Styles.SurfaceStyles.Add(styleName);
                    SurfaceStyle cutFillStyle = commandHandler.GetWriteObject<SurfaceStyle>(db, shiwCutFill_Sytle_id);

                    //设置显示方式
                    cutFillStyle.GetDisplayStylePlan(SurfaceDisplayStyleType.Elevations).Visible = true;
                    cutFillStyle.GetDisplayStyleModel(SurfaceDisplayStyleType.Triangles).Visible = true;;
                    cutFillStyle.GetDisplayStyleModel(SurfaceDisplayStyleType.Triangles).Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);

                    //设置颜色显示方式(常规方法)
                    SurfaceElevationStyle cutFillStyle_Ele = cutFillStyle.ElevationStyle;
                    cutFillStyle_Ele.ColorScheme = ColorSchemeType.Rainbow;
                    cutFillStyle_Ele.DataBandingMode = DataBandingType.NumberOfRanges;
                    cutFillStyle_Ele.NumberOfRanges = 2;
                    cutFillStyle_Ele.RangePrecision = PrecisionRangeType.Precision000001;

                    //SurfaceAnalysisElevationData[] cut_fill_Scheme = new SurfaceAnalysisElevationData[2];
                    //cut_fill_Scheme[0] = new SurfaceAnalysisElevationData(-10000, -0.00000001,
                    //                                                      Color.FromColorIndex(ColorMethod.ByAci, 1));
                    //cut_fill_Scheme[1] = new SurfaceAnalysisElevationData(0.0, 10000,
                    //                                                      Color.FromColorIndex(ColorMethod.ByAci, 250));
                    //cadHandler.setSurfaceElevation(doc, db, shiwCutFill_Sytle_id, cut_fill_Scheme);

                    tr.Commit();
                }
                else
                {
                    shiwCutFill_Sytle_id = civDoc.Styles.SurfaceStyles[styleName];
                }
            }



            return shiwCutFill_Sytle_id;
        }
        //创建特定曲面样式(仅三角形)
        public static ObjectId shiwTri_SufStyleId(Document doc, Database db, CivilDocument civDoc,short colorIndex)
        {
            ObjectId shiwTri_Sytle_id = ObjectId.Null;
            string styleName = "shiw_Triangles";

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                SurfaceStyleCollection surfStyles = civDoc.Styles.SurfaceStyles;

                //查询是否包含stylenamet样式
                if (!surfStyles.Contains(styleName))
                {
                    shiwTri_Sytle_id = civDoc.Styles.SurfaceStyles.Add(styleName);
                    SurfaceStyle TriStyle = commandHandler.GetWriteObject<SurfaceStyle>(db, shiwTri_Sytle_id);
                    TriStyle.GetDisplayStylePlan(SurfaceDisplayStyleType.Triangles).Visible = true;
                    TriStyle.GetDisplayStyleModel(SurfaceDisplayStyleType.Triangles).Visible = true;
                    TriStyle.GetDisplayStylePlan(SurfaceDisplayStyleType.Triangles).Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
                    TriStyle.GetDisplayStyleModel(SurfaceDisplayStyleType.Triangles).Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
                    tr.Commit();
                }
                else
                {
                    shiwTri_Sytle_id = civDoc.Styles.SurfaceStyles[styleName];
                }
            }

            return shiwTri_Sytle_id;
        }


        //【曲面】给曲面设置新的颜色
        public static void setSurfaceElevation(Document doc, Database db, ObjectId surfaceId, SurfaceAnalysisElevationData[] data)
        {
            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                try
                {
                    civSurface oSurface = surfaceId.GetObject(OpenMode.ForWrite) as civSurface;
                    oSurface.Analysis.SetElevationData(data);
                }
                catch (SystemException e)
                {
                }
                finally
                {
                    m_trans.Commit();
                }//catch   
            }//using

            doc.Editor.UpdateScreen();
            return;
        }

        //获取曲面三角网信息
        public static shiwPoint[] getSurfacePts (TinSurfaceVertexCollection pts)
        {

            //C3D点信息
            List<shiwPoint> p3ds = new List<shiwPoint>();
            foreach (TinSurfaceVertex pt in pts)
            {
                shiwPoint sp = new shiwPoint(pt);
                p3ds.Add(sp);
            }

            //点号校正
            int nPt = p3ds.Select(g => g.No).Max();
            shiwPoint[] allPts = new shiwPoint[nPt + 1];
            for (int i = 0; i < p3ds.Count; i = i + 1)
            {
                int index = p3ds[i].No;
                allPts[index] = p3ds[i];
            }

            return allPts;
        }

        public static shiwTriangle[] getSurfaceTris(TinSurfaceTriangleCollection tris)
        {
            //C3D面信息
            List<shiwTriangle> faces = new List<shiwTriangle>();
            List<int> edgeNum = new List<int>();
            foreach (TinSurfaceTriangle t in tris)
            {
                shiwTriangle tnew = new shiwTriangle(t);
                faces.Add(tnew);
            }

            //面号校正
            int nTri = faces.Select(g => g.No).Max();
            shiwTriangle[] allTris = new shiwTriangle[nTri + 1];
            for (int i = 0; i < faces.Count; i = i + 1)
            {
                int index = faces[i].No;
                allTris[index] = faces[i];
            }

            return allTris;
        }
        //创建一个水平曲面
        public static TinSurface createPlaneSurface(Database m_db, CivilDocument m_civDoc,Document m_doc, double z)
        {
            ObjectId zSurfaceId = cadHandler.delete_gen_surface(m_db, m_civDoc, "zSurface" + DateTime.Now.ToString("YYYYMMddHHmmss"));
            TinSurface zSurface = commandHandler.GetOpenObject<TinSurface>(m_db, zSurfaceId);

            //Point3d maxP = oSurface.Bounds.Value.MaxPoint;
            //Point3d minP = oSurface.Bounds.Value.MinPoint;

            //Point3d p0 = new Point3d(minP.X, maxP.Y, z);
            //Point3d p1 = new Point3d(maxP.X, maxP.Y, z);
            //Point3d p2 = new Point3d(maxP.X, minP.Y, z);
            //Point3d p3 = new Point3d(minP.X, minP.Y, z);

            //Point3dCollection vtxs = new Point3dCollection();
            //vtxs.Add(p0); vtxs.Add(p1); vtxs.Add(p2); vtxs.Add(p3);
            //cadHandler.draw_PolyLine(m_doc, m_db, m_doc.Editor, vtxs, true, Color.FromColorIndex(ColorMethod.ByAci, 2));
            //zSurface.AddVertices(vtxs);

            //Point3dCollection ptt = new Point3dCollection();
            return zSurface;
            //oSurface.IntersectWith(zeroSurface, Intersect.OnBothOperands, ptt, IntPtr.Zero, IntPtr.Zero);
        }

        #endregion


        #region 【3】路线Alignment类操作
        //创建"路线式"采样线by桩号
        public static ObjectId createAlignmentedSampleLine(CivilDocument civDoc, Database db, 
                                                           Alignment oAlignment, 
                                                           double station, double offset)
        {
            string alignName = "tempAlign" + station.ToString("0.000 ") + DateTime.Now.ToString("yyyyMMddHHMMss");
            ObjectId tempAlignmentId = ObjectId.Null;
            //Alignment tempAlignment = null;

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();

                ObjectId layerId0 = db.LayerZero;
                ObjectId styleId0 = civDoc.Styles.AlignmentStyles[0];
                ObjectId labelSetId0 = civDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles[0];
                ObjectId profStyleId0 = civDoc.Styles.ProfileStyles[0];
                ObjectId profLabelSetId0 = civDoc.Styles.LabelSetStyles.ProfileLabelSetStyles[0];

                double x1 = 0.0, y1 = 0.0, x2 = 0.0, y2 = 0.0;
                oAlignment.PointLocation(station, -1.0 * offset, ref x1, ref y1);
                oAlignment.PointLocation(station, offset, ref x2, ref y2);

                Polyline tempLine = new Polyline();
                tempLine.AddVertexAt(0, new Point2d(x1, y1), 0, 0, 0);
                tempLine.AddVertexAt(1, new Point2d(x2, y2), 0, 0, 0);
                acBlkTblRec.AppendEntity(tempLine);
                m_trans.AddNewlyCreatedDBObject(tempLine, true);
                //tempLine.Erase() '从数据库中删除，后面Create路线时有删除选项

                PolylineOptions plops = new PolylineOptions();
                plops.AddCurvesBetweenTangents = false;
                plops.EraseExistingEntities = false;
                plops.PlineId = tempLine.ObjectId;

                try
                {
                    tempAlignmentId = Alignment.Create(civDoc, plops, alignName, ObjectId.Null, layerId0, styleId0, labelSetId0);
                    //tempAlignment = commandHandler.GetOpenObject<Alignment>(m_db, tempAlignmentId);
                }
                catch (System.Exception ex)
                {
                    //Editor.WriteMessage("\nerror during creating alignment: " + ex.Message);
                    if (m_trans == null)
                        m_trans.Abort();
                    return ObjectId.Null;
                }
                m_trans.Commit();
                m_trans.Dispose();
            }

            return tempAlignmentId;
        }//createAlignmentedSampleLine

        //创建"路线式"采样线by点集
        public static ObjectId createAlignmentedSampleLine(CivilDocument civDoc, Database db,
                                                           Point2dCollection pts)
        {
            if (pts == null) return ObjectId.Null;
            if (pts.Count == 0) return ObjectId.Null;

            string alignName = "tempAlign" + DateTime.Now.ToString("yyyyMMddHHMMss");
            ObjectId tempAlignmentId = ObjectId.Null;
            //Alignment tempAlignment = null;

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);
                //acBlkTblRec.UpgradeOpen();

                ObjectId layerId0 = db.LayerZero;
                ObjectId styleId0 = civDoc.Styles.AlignmentStyles[0];
                ObjectId labelSetId0 = civDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles[0];
                ObjectId profStyleId0 = civDoc.Styles.ProfileStyles[0];
                ObjectId profLabelSetId0 = civDoc.Styles.LabelSetStyles.ProfileLabelSetStyles[0];

                Polyline tempLine = new Polyline();
                foreach (Point2d p in pts)
                {
                    tempLine.AddVertexAt(0, p, 0, 0, 0);
                }
                acBlkTblRec.AppendEntity(tempLine);
                m_trans.AddNewlyCreatedDBObject(tempLine, true);
                //tempLine.Erase() '从数据库中删除，后面Create路线时有删除选项

                PolylineOptions plops = new PolylineOptions();
                plops.AddCurvesBetweenTangents = false;
                plops.EraseExistingEntities = false;
                plops.PlineId = tempLine.ObjectId;

                try
                {
                    tempAlignmentId = Alignment.Create(civDoc, plops, alignName, ObjectId.Null, layerId0, styleId0, labelSetId0);
                    //tempAlignment = commandHandler.GetOpenObject<Alignment>(m_db, tempAlignmentId);
                }
                catch (System.Exception ex)
                {
                    //Editor.WriteMessage("\nerror during creating alignment: " + ex.Message);
                    if (m_trans == null)
                        m_trans.Abort();
                    return ObjectId.Null;
                }
                m_trans.Commit();
                m_trans.Dispose();
            }

            return tempAlignmentId;
        }//createAlignmentedSampleLine


        //对路线里的Entity重新排序
        public static List<AlignmentEntity> sortAlignmentEntites(Database m_db, ObjectId alignId,
                                                                     AlignmentEntityCollection m_Entites)
        {
            List<AlignmentEntity> alec = new List<AlignmentEntity>();
            if (m_Entites == null) return alec;
            if (m_Entites.Count == 0) return alec;

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return alec;
            #endregion

            #region 【2】排序计算
            double acuLength = oAlign.StartingStation;
            int nEnt = m_Entites.Count;

            for (int i = 0; i < nEnt; i = i + 1)
            {
                foreach (AlignmentCurve ale in m_Entites)
                {
                    AlignmentCurve aleCurve = (AlignmentCurve)ale;
                    if (acuLength == aleCurve.StartStation)
                    {
                        alec.Add(aleCurve);
                        acuLength = aleCurve.EndStation;
                    }
                    continue;
                }
            }
            #endregion

            return alec;
        }
        #endregion



        #region 【5】采样线SampleLine类操作
        //获取采样线编组的桩号Min & Max
        public static void get_sapGroup_Min_Max(Database db, SampleLineGroup sapG, out double sta1, out double sta2)
        {
            sta1 = 0.0;
            sta2 = 0.0;

            if (sapG.GetSampleLineIds().Count == 0) return;

            List<double> sapStationList = new List<double>();
            foreach (ObjectId id in sapG.GetSampleLineIds())
            {
                SampleLine sap = commandHandler.GetOpenObject<SampleLine>(db, id);
                sapStationList.Add(sap.Station);
            }
            sta1 = sapStationList.Min();
            sta2 = sapStationList.Max();
            return;
        }


        //创建采样线编组
        public static ObjectId gen_sapLineGroup(Database db, Editor ed, ObjectId oAlignmentId, string spgName)
        {
            ObjectId spgId = new ObjectId();
            bool SLGroupExisted = false;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Alignment oAlignment = commandHandler.GetWriteObject<Alignment>(db, oAlignmentId);

                foreach (ObjectId oid in oAlignment.GetSampleLineGroupIds())
                {
                    SampleLineGroup thisSampleLineGroup = commandHandler.GetOpenObject<SampleLineGroup>(db, oid);
                    if (thisSampleLineGroup.Name == spgName)
                    {
                        spgId = thisSampleLineGroup.Id;
                        SLGroupExisted = true;
                        //ed.WriteMessage("已含采样组: " + spgName + "不再重复创建。");
                        break;
                    }
                }

                if (SLGroupExisted == false)
                {
                    spgId = SampleLineGroup.Create(spgName, oAlignmentId);
                }
                tr.Commit();
            }
            return spgId;

        }//gen_sapLineGroup

        //创建采样线样式
        public static ObjectId gen_sapLineStyle(Database db, CivilDocument civDdoc, ObjectId oAlignmentId, string styleName, short colorIndex)
        {
            ObjectId styleId = new ObjectId();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (civDdoc.Styles.SampleLineStyles.Contains(styleName))
                {
                    styleId = civDdoc.Styles.SampleLineStyles[styleName];
                }
                else
                {
                    styleId = civDdoc.Styles.SampleLineStyles.Add(styleName);
                    SampleLineStyle lineStyle = commandHandler.GetWriteObject<SampleLineStyle>(db, styleId);
                    lineStyle.GetDisplayStylePlan(SampleLineDisplayStyleType.Lines).Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
                    lineStyle.GetDisplayStyleModel(SampleLineDisplayStyleType.Lines).Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
                    tr.Commit();
                }
            }

            return styleId;
        }//gen_sapLineGroup

        //创建采样线
        public static ObjectId gen_sapLine(Database db, Editor ed, ObjectId oSpGroupId, string spName,
                                  Point2dCollection mesureLineVertices, ObjectId styleid, string layerName, out bool isExsited)
        {
            ObjectId sapId = new ObjectId();
            isExsited = false;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                SampleLineGroup oSpGroup = commandHandler.GetWriteObject<SampleLineGroup>(db, oSpGroupId);
                if (oSpGroup == null) return sapId;

                foreach (ObjectId oid in oSpGroup.GetSampleLineIds())
                {
                    SampleLine thisSampleLine = commandHandler.GetOpenObject<SampleLine>(db, oid);
                    if (thisSampleLine.Name == spName)
                    {
                        sapId = oid;
                        isExsited = true;
                        //ed.WriteMessage("已含采样组: " + spgName + "不再重复创建。");
                        break;
                    }
                }

                if (isExsited == false)
                {
                    sapId = SampleLine.Create(spName, oSpGroupId, mesureLineVertices);
                    SampleLine thisSampleLine = commandHandler.GetWriteObject<SampleLine>(db, sapId);
                    thisSampleLine.Layer = layerName;
                    thisSampleLine.StyleId = styleid;
                }
                tr.Commit();
            }
            return sapId;
        }//gen_sapLineGroup

        //根据时间和桩号自动生成采样桩号编组
        public static List<double> cal_sations_to_CPlan
            (double sta1, double sta2, DateTime date1, DateTime date2, string unit)
        {
            List<double> stations = new List<double>();

            //ADD判断station1 和 station2是否合规
            int days = (date2 - date1).Days;
            if (days <= 0) return null;

            double weeks = days / 7.0;
            double months = days / 30.0;

            int m_unit;

            switch (unit)
            {
                case "日":
                    m_unit = days;
                    break;
                case "周":
                    m_unit = (int)Math.Ceiling(weeks);
                    break;
                case "月":
                    m_unit = (int)Math.Ceiling(months);
                    break;
                default:
                    m_unit = days;
                    break;
            }

            double spLine_interval = (sta2 - sta1) / m_unit;
            for (int i = 0; i < m_unit; i++)
            {
                double newStations = sta1 + i * spLine_interval;
                if (newStations > sta2)
                {
                    newStations = sta2;
                }

                stations.Add(Math.Round(newStations, 0));
            }
            if (stations.Contains(sta2))
            { }
            else
            {
                stations.Add(sta2);
            }
            return stations;
        }

        //创建采样线编组和采样线（1000m宽）
        public static void gen_sapLines_byItem
            (Database db, Editor ed, ObjectId oCorridorId, ObjectId oAlignmentId, List<double> stations, string itemName)
        {
            if (db == null) return;
            if (ed == null) return;
            if (oCorridorId == null) return;
            if (oAlignmentId == null) return;
            if (stations == null) return;
            if (stations.Count < 1) return;
            if (itemName == null) return;

            try
            {
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    ObjectId tempSampleLineGroupId = SampleLineGroup.Create("施工进度(" +
                                    stations[0].ToString("0.00") + "-" + stations[stations.Count - 1].ToString("0.00") + ")" + itemName,
                                    oAlignmentId);
                    Alignment oAlignment = commandHandler.GetOpenObject<Alignment>(db, oAlignmentId);
                    SampleLineGroup tempSampleLineGroup = tr.GetObject(tempSampleLineGroupId, OpenMode.ForWrite) as SampleLineGroup;

                    for (int i = 0; i < stations.Count; i++)
                    {
                        ObjectId tempLineId;
                        double x = 0;
                        double y = 0;
                        String sampleLineName = tempSampleLineGroup.Name + stations[i].ToString("0.00");
                        Point2dCollection sapLine_vtic_Collection = new Point2dCollection();
                        oAlignment.PointLocation(stations[i], -150, ref x, ref y);
                        sapLine_vtic_Collection.Add(new Point2d(x, y));
                        oAlignment.PointLocation(stations[i], 150, ref x, ref y);
                        sapLine_vtic_Collection.Add(new Point2d(x, y));
                        tempLineId = SampleLine.Create(sampleLineName, tempSampleLineGroupId, sapLine_vtic_Collection);
                        //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage
                        //    ("\n采样线名称:" + sampleLineName + tempLineId.ToString());
                    }

                    foreach (SectionSource ss in tempSampleLineGroup.GetSectionSources())
                    {
                        if (ss.SourceId == oCorridorId) ss.IsSampled = true;
                        //Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage
                        //    (string.Format("\n外部 type is {0}; id is {1} ; sampled is {2}.",ss.SourceType, ss.SourceId, ss.IsSampled));
                    }
                    tr.Commit();
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\ngen_sapLines_byItem:" + ex.ToString());
            }//try
        }//gen_sapLines_byItem


        //返回所有的点采样线（含折点）
        public static List<Point2dCollection> get_sap_LineForm(Document m_doc, Database m_db, ObjectId alignId, List<Station> splSations, double swath, bool half)
        {
            List<Point2dCollection> geos = new List<Point2dCollection>();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return geos;
            #endregion

            #region 【2】交叉对比
            int iSta = 0;
            double accum_lenth = oAlign.StartingStation;
            //计算首个点
            //geos.Add(line_prepend(alignId, splSations[0].RawStation, swath));


            //计算剩下的点
            List<AlignmentEntity> sortedAlEnts = cadHandler.sortAlignmentEntites(m_db, alignId, oAlign.Entities);
            for (int iAlignEnt = 0; iAlignEnt < sortedAlEnts.Count-1; iAlignEnt = iAlignEnt+1 )
            {
                AlignmentEntity myAe = sortedAlEnts[iAlignEnt];
                AlignmentCurve alEnt = myAe as AlignmentCurve;
                AlignmentEntity preEnt = sortedAlEnts.ElementAt(iAlignEnt);
                AlignmentEntity afterEnt = sortedAlEnts.ElementAt(iAlignEnt + 1);



                //用于排除小于上一次最小边界的情况
                if (splSations[iSta].RawStation < accum_lenth && Math.Abs(splSations[iSta].RawStation - accum_lenth) > 1e-3)
                {
                    break;
                }

                accum_lenth = alEnt.Length + accum_lenth;
                for (int iSta0 = iSta; iSta0 < splSations.Count; iSta0 = iSta0 + 1)
                {
                    Point2dCollection p2d = new Point2dCollection();
                    double sta = splSations[iSta0].RawStation;
                    //m_ed.WriteMessage("\n自查类型"+oAlign.Entities.EntityAtStation(sta));

                    if (sta > accum_lenth && Math.Abs(sta - accum_lenth) > 1e-3)
                    {
                        //超出大边界，则退出
                        iSta = iSta0;
                        break;
                    }
                    else if (sta == accum_lenth || Math.Abs(sta - accum_lenth) < 1e-3)
                    {
                        //线段的终点
                        if (half == false)
                        {
                            //按垂直于上一条来
                            geos.Add(geomHandler.line_prepend(m_doc, m_db, alignId, sta, swath));
                        }
                        else
                        {
                            //终点按垂直来
                            if (iAlignEnt == oAlign.Entities.Count)
                                geos.Add(geomHandler.line_prepend(m_doc, m_db, alignId, sta, swath));
                            else
                            {
                                //按角平分线来
                                //geos.Add(geomHandler.line_bisector(m_doc, m_db, alignId, iAlignEnt, sta, swath));
                            }

                        }
                    }
                    else
                    {
                        //线段上的点
                        geos.Add(geomHandler.line_prepend(m_doc, m_db, alignId, sta, swath));
                    }
                }
                iAlignEnt = iAlignEnt + 1;
            }
            #endregion

            return geos;

        }//retrun get_sap_LineForm


        //返回【所有】点采样线集合（含折点，可选角平分线）
        public static List<Point2dCollection> get_sapLines_Pts(Document m_doc, Database m_db, 
                                                               ObjectId alignId, List<Station> splSations, 
                                                               double swath, bool half)
        {
            List<Point2dCollection> geos = new List<Point2dCollection>();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return geos;
            #endregion

            #region 【2】交叉对比
            foreach(Station sta in splSations)
            {
                geos.Add(get_sapLine_Pts(m_doc, m_db, alignId, sta.RawStation, swath, half));
            }
            #endregion

            return geos;

        }//retrun get_sapLines_Pts


        //返回【单个】点的采样线点集（含折点，可选角平分线）
        public static Point2dCollection get_sapLine_Pts(Document m_doc, Database m_db, 
                                                              ObjectId alignId, 
                                                              double rStation, double swath, bool half)
        {
            Point2dCollection geos = new Point2dCollection();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return geos;
            #endregion


            #region 【2】查找所在Entity的位置
            List<AlignmentEntity> ales =  new List<AlignmentEntity>();
            foreach (AlignmentEntity ale in oAlign.Entities)
            {
                AlignmentCurve alEnt = ale as AlignmentCurve;
                if (Math.Abs(alEnt.StartStation -rStation) <1e-5 || Math.Abs(alEnt.EndStation - rStation) < 1e-5)
                {
                    if (alEnt.Length != 0)
                    {
                        ales.Add(ale);
                    }
                }
            }
            #endregion


            #region 【3】对Entities进行排序，只对有两个（有效折点）的进行排序
            AlignmentEntity[] sortedAles =  ales.Select(g => g as AlignmentCurve).OrderBy(k => k.StartStation).ToArray();
            #endregion


            #region 【4】计算
            if (sortedAles.Length == 0)
            {
                //只落在0个Entity上，说明在线中心
                if (rStation > oAlign.StartingStation && rStation < oAlign.EndingStation)
                {
                    geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
                }
            }
            else if (sortedAles.Length == 1)
            {
                //落在1个Entity上，说明起点、终点或者断头点
                geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
            }
            else if (sortedAles.Length == 2)
            {
                //落在两个Entity上，说明在线中心
                if(half)
                    geos = geomHandler.line_bisector(m_doc, m_db, alignId, sortedAles[0], sortedAles[1], rStation, swath);
                else
                    geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
            }
            else
            {
                //落在两个以上的Entity，或者根本就不在路线有效桩号范围内
            }
            #endregion

            return geos;

        }//retrun get_sapLine_Pts


        //返回【单个】点的采样线点集（含折点，可选角平分线）
        public static Point2dCollection get_sapLine_Pts(Document m_doc, Database m_db,
                                                              ObjectId alignId,
                                                              Point2d rStationPt, double swath, bool half)
        {
            Point2dCollection geos = new Point2dCollection();

            #region 【1】基本数据
            Alignment oAlign = commandHandler.GetOpenObject<Alignment>(m_db, alignId);
            if (oAlign == null) return geos;
            #endregion

            #region 【3】获取rStationPt对应的rStation
            double rStation = 0.0;
            double rOffset = 0.0;
            try
            {
                oAlign.StationOffset(rStationPt.X, rStationPt.Y, ref rStation, ref rOffset);
            }
            catch
            {
                return geos;
            }

            #endregion

            #region 【2】查找所在Entity的位置
            List<AlignmentEntity> ales = new List<AlignmentEntity>();
            foreach (AlignmentEntity ale in oAlign.Entities)
            {
                AlignmentCurve alEnt = ale as AlignmentCurve;
                if (Math.Abs(alEnt.StartStation - rStation) < 1e-5 || Math.Abs(alEnt.EndStation - rStation) < 1e-5)
                {
                    if (alEnt.Length != 0)
                    {
                        ales.Add(ale);
                    }
                }
            }
            #endregion


            #region 【3】对Entities进行排序，只对有两个（有效折点）的进行排序
            AlignmentEntity[] sortedAles = ales.Select(g => g as AlignmentCurve).OrderBy(k => k.StartStation).ToArray();
            #endregion


            #region 【4】计算
            if (sortedAles.Length == 0)
            {
                //只落在0个Entity上，说明在线中心
                if (rStation > oAlign.StartingStation && rStation < oAlign.EndingStation)
                {
                    geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
                }
            }
            else if (sortedAles.Length == 1)
            {
                //落在1个Entity上，说明起点、终点或者断头点
                geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
            }
            else if (sortedAles.Length == 2)
            {
                //落在两个Entity上，说明在线中心
                if (half)
                    geos = geomHandler.line_bisector(m_doc, m_db, alignId, sortedAles[0], sortedAles[1], rStation, swath);
                else
                    geos = geomHandler.line_prepend(m_doc, m_db, alignId, rStation, swath);
            }
            else
            {
                //落在两个以上的Entity，或者根本就不在路线有效桩号范围内
            }
            #endregion

            return geos;

        }//retrun get_sapLine_Pts


        #endregion


        #region 【6】断面、工程量类
        //创建新的材质列表
        public static void create_new_QTOMatList(Database db, Editor ed, ObjectId oCorridorId, ObjectId sapGroupid, string sapName)
        {
            if (db == null) return;
            if (ed == null) return;
            if (oCorridorId == null) return;
            if (sapGroupid == null) return;

            try
            {
                Corridor oCorridor = commandHandler.GetOpenObject<Corridor>(db, oCorridorId);
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    SampleLineGroup oSapLineGroup = tr.GetObject(sapGroupid, OpenMode.ForWrite) as SampleLineGroup;
                    QTOMaterialList newQTO = oSapLineGroup.MaterialLists.Add(sapName);

                    ArrayList matNameList = new ArrayList();
                    oSapLineGroup.MaterialLists.Validate(MaterialVolumeCalculationMethodType.AverageEndArea);

                    foreach (BaselineRegion oBaseLineRegion in oCorridor.Baselines[0].BaselineRegions)
                    {
                        int check = 0;
                        foreach (AppliedAssembly oAppliedAssembly in oBaseLineRegion.AppliedAssemblies)
                        {
                            check = check + 1;
                            foreach (AppliedSubassembly oAppliedSubAssembly in oAppliedAssembly.GetAppliedSubassemblies())
                            {
                                for (int iShape = 0; iShape < oAppliedSubAssembly.Shapes.Count; iShape++)
                                {
                                    CalculatedShape oShape = oAppliedSubAssembly.Shapes[iShape];
                                    if (oShape.CorridorCodes.Count == 0)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        string matName = oShape.CorridorCodes[0];
                                        if (matNameList.Count == 0)
                                        {
                                            matNameList.Add(matName);
                                            QTOMaterial q1 = newQTO.Add(matName);
                                            q1.QuantityType = MaterialQuantityType.Structure;
                                            q1.Add(oCorridor.Id, matName);
                                        }
                                        else if (matNameList.Count > 0 && !matNameList.Contains(matName))
                                        {
                                            matNameList.Add(matName);
                                            QTOMaterial q1 = newQTO.Add(matName);
                                            q1.QuantityType = MaterialQuantityType.Structure;
                                            q1.Add(oCorridor.Id, matName);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    tr.Commit();
                    //ed.Command("computematerials", "y");
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\nshiw_add_QTOMatList:" + ex.ToString());
            }//create_new_QTOMatList
        }

        //创建施工进度 标准模板
        public static List<string> create_CPlan_EXCEL(Database db, Editor ed, ObjectId oCorridorId)
        {
            List<string> matNameList = new List<string>();
            if (db == null) return matNameList;
            if (ed == null) return matNameList;
            if (oCorridorId == null) return matNameList;

            try
            {
                Corridor oCorridor = commandHandler.GetOpenObject<Corridor>(db, oCorridorId);
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    foreach (BaselineRegion oBaseLineRegion in oCorridor.Baselines[0].BaselineRegions)
                    {
                        foreach (AppliedAssembly oAppliedAssembly in oBaseLineRegion.AppliedAssemblies)
                        {
                            foreach (AppliedSubassembly oAppliedSubAssembly in oAppliedAssembly.GetAppliedSubassemblies())
                            {
                                for (int iShape = 0; iShape < oAppliedSubAssembly.Shapes.Count; iShape++)
                                {
                                    CalculatedShape oShape = oAppliedSubAssembly.Shapes[iShape];
                                    if (oShape.CorridorCodes.Count == 0)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        string matName = oShape.CorridorCodes[0];

                                        if (matNameList.Count == 0)
                                        {
                                            matNameList.Add(matName);
                                        }
                                        else if (matNameList.Count > 0 && !matNameList.Contains(matName))
                                        {
                                            matNameList.Add(matName);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    tr.Commit();
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\ncreate_CPlan_EXCEL:" + ex.ToString());
            }//create_CPlan_EXCEL

            return matNameList;
        }

        //提取断面
        public static void extract_QTO_mats(Database db, Editor ed, SampleLineGroup oSapLineGroup, Alignment oAlignment,
                                                QTOMaterialList oMatlist, string BIMSectionPath)
        {
            int nSapLine = oSapLineGroup.GetSampleLineIds().Count;
            netDxf.Tables.TextStyle dxfTextStyle = new netDxf.Tables.TextStyle("shiwFont");
            dxfTextStyle.FontFile = "Calibri";
            string sectionPath = BIMSectionPath + "\\断面";
            string sectionPathcsv = BIMSectionPath + "\\断面csv";
            System.IO.Directory.CreateDirectory(sectionPath);
            System.IO.Directory.CreateDirectory(sectionPathcsv);

            try
            {
                string selfInsct = "";
                for (int i = 0; i < nSapLine; i++)
                {
                    ObjectId oSplineId = oSapLineGroup.GetSampleLineIds()[i];
                    SampleLine oSapline = commandHandler.GetOpenObject<SampleLine>(db, oSplineId);
                    List<List<netDxf.Entities.LwPolylineVertex>> dxfEntities = new List<List<netDxf.Entities.LwPolylineVertex>>();
                    List<string> matName = new List<string>();

                    foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                    {
                        //If (matListItem.QuantityType <> MaterialQuantityType.Structure) Then '填方、挖方等，可直接输出材质和坐标点
                        ObjectId id = oSapline.GetMaterialSectionId(oMatlist.Guid, matListItem.Guid);
                        if (id == null) continue;

                        MaterialSection oMatSection = commandHandler.GetOpenObject<MaterialSection>(db, id);
                        List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                        foreach (SectionPoint omatSpts in oMatSection.SectionPoints)
                        {
                            mVertices.Add(new netDxf.Entities.LwPolylineVertex(omatSpts.Location.X * 1000, omatSpts.Location.Y * 1000));
                        }

                        if (mVertices.Count != 0)
                        {
                            dxfEntities.Add(mVertices);
                            matName.Add(matListItem.Name);
                            if (geomHandler.Check_PlineSelfIntersect(db, mVertices) == true)
                            {
                                selfInsct = "桩号：" + oSapline.Station.ToString("0.00") + "  结构名称：" + matListItem.Name + "\n";
                            }
                        }
                        //Else '结构，则需根据其中的内容输出，若只有1个可直接输出，若多个组合则需分开输出
                    }


                    if (dxfEntities.Count > 1)//输出所有的材质及其名称
                    {
                        DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
                        string csvString = "";
                        for (int j = 0; j < dxfEntities.Count; j++)
                        {
                            List<netDxf.Entities.LwPolylineVertex> dxfEntitie_removeLastVertex = new List<netDxf.Entities.LwPolylineVertex>();
                            if (dxfEntities[j].Count != 0)
                            {
                                foreach (netDxf.Entities.LwPolylineVertex a in dxfEntities[j])
                                {
                                    dxfEntitie_removeLastVertex.Add(a);
                                }
                            }
                            else
                                continue;
                            dxfEntitie_removeLastVertex.RemoveAt(dxfEntitie_removeLastVertex.Count - 1);
                            dxf.AddEntity(new netDxf.Entities.LwPolyline(dxfEntitie_removeLastVertex, true));
                            dxf.AddEntity(new netDxf.Entities.Text(matName[j], geomHandler.Get_Polygon_InnerPt(dxfEntities[j]), 100, dxfTextStyle));

                            csvString = csvString + matName[j] + ",";
                            csvString = csvString + dxfEntitie_removeLastVertex.Count.ToString() + "\r\n";
                            foreach (netDxf.Entities.LwPolylineVertex a in dxfEntitie_removeLastVertex)
                            {
                                csvString = csvString + a.Position.X.ToString() + ",";
                                csvString = csvString + a.Position.Y.ToString() + "\r\n";
                            }
                            //m_ed.WriteMessage("\ncentorid:" + geomHandler.Get_Polygon_InnerPt(dxfEntities[j]).ToString()+"   "+geomHandler.Calculate_SignedPolygonArea(dxfEntities[j]).ToString());
                        }


                        //if (i < nSapLine - 1)
                        //{
                        SampleLine oSapline_next = commandHandler.GetOpenObject<SampleLine>(db, oSapLineGroup.GetSampleLineIds()[i + 1]);
                        //毫米为单位
                        //string fileName =  "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                        //                                                    (oSapline.Station * 1000).ToString("F0") + "-" +
                        //                                                    (oSapline_next.Station * 1000).ToString("F0") ;

                        //20190519改为米m为单位
                        string fileName = "\\" + oAlignment.Name + "#" + (1 + i).ToString() + "#" +
                                                (oSapline.Station).ToString("F3");

                        dxf.Save(sectionPath + fileName + ".dxf");
                        StreamWriter sw = new StreamWriter(sectionPathcsv + fileName + ".csv", false, System.Text.Encoding.Default); //csv
                        sw.Write(csvString);
                        sw.Flush(); sw.Close();
                        //}
                        //20190519改为米m为单位，以下不需要了，因为不要求最终点的桩号+1m的
                        //else
                        //{
                        //    string fileName =  "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                        //                                            (oSapline.Station * 1000).ToString("F0") + "-" +
                        //                                            (oSapline.Station * 1000 + 1000).ToString("F0");
                        //    dxf.Save(sectionPath + fileName + ".dxf");

                        //    StreamWriter sw = new StreamWriter(sectionPathcsv+ fileName + ".csv", false, System.Text.Encoding.Default); //csv
                        //    sw.Write(csvString);
                        //    sw.Flush(); sw.Close();
                        //}
                    }

                }
                if (string.IsNullOrEmpty(selfInsct) == false)
                {
                    string info = "\n有结构相交:\n" + selfInsct + "请修改C3D或对应dxf文件，否则将会导致BRIEF软件无法生成对应实体!";
                    DialogResult result = MessageBox.Show(info, "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    ed.WriteMessage(info);
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\nshiw_BIMsection:" + ex.ToString());
            }//try
        }
        //提取断面工程量
        public static System.Data.DataTable get_single_QTO_data(Database db, Editor ed, SampleLineGroup oSapLineGroup, Alignment oAlignment,
                                                QTOMaterialList oMatlist)
        {
            int nSapLine = oSapLineGroup.GetSampleLineIds().Count;
            System.Data.DataTable dataTable = new System.Data.DataTable();
            dataTable.TableName = "-" + oSapLineGroup.Name + "-单结构细表";
            DataRow dataRow = null;
            try
            {
                //StreamWriter sw = new StreamWriter(sectionPath + ".csv", false, System.Text.Encoding.Default); //csv
                //sw.Write("桩号");
                //foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                //{
                //    sw.Write("," + matListItem.Name);
                //}
                //sw.Write("\r\n");
                dataTable.Columns.Add("桩号");
                foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                {
                    dataTable.Columns.Add(matListItem.Name);
                }

                for (int i = 0; i < nSapLine; i++)
                {
                    ObjectId oSplineId = oSapLineGroup.GetSampleLineIds()[i];
                    SampleLine oSapline = commandHandler.GetOpenObject<SampleLine>(db, oSplineId);
                    dataRow = dataTable.NewRow();
                    dataRow[0] = oSapline.Station;

                    //sw.Write(oSapline.Station.ToString());//桩号
                    for (int j = 0; j < oMatlist.Count(); j++)
                    //foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                    {
                        QTOMaterial matListItem = oMatlist[j];
                        //If (matListItem.QuantityType <> MaterialQuantityType.Structure) Then '填方、挖方等，可直接输出材质和坐标点
                        ObjectId id = oSapline.GetMaterialSectionId(oMatlist.Guid, matListItem.Guid);
                        if (id == null) continue;

                        MaterialSection oMatSection = commandHandler.GetOpenObject<MaterialSection>(db, id);
                        List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                        foreach (SectionPoint omatSpts in oMatSection.SectionPoints)
                        {
                            mVertices.Add(new netDxf.Entities.LwPolylineVertex(omatSpts.Location.X, omatSpts.Location.Y));
                        }
                        //if(mVertices.Count>=1) mVertices.RemoveAt(mVertices.Count()-1);
                        double area;
                        if (mVertices.Count >= 3)
                            area = Math.Abs(geomHandler.Calculate_SignedPolygonArea(mVertices));
                        else
                            area = 0.0;

                        dataRow[j + 1] = area;
                        //sw.Write("," + area+ "," + matListItem.Count); 
                        //Else '结构，则需根据其中的内容输出，若只有1个可直接输出，若多个组合则需分开输出
                    }
                    dataTable.Rows.Add(dataRow);
                    //sw.Write("\r\n");
                }
                //sw.Flush(); sw.Close();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\\shiw_export_matlist:" + ex.ToString());
            }//try

            return dataTable;
        }

        //提取构件（断面内的所有构件，只针对一条Alignment）
        public static void extract_QTOItems_mats(Database db, Editor ed, SampleLineGroup oSapLineGroup, Alignment oAlignment,
                                                QTOMaterialList oMatlist, string BIMSectionPath)
        {
            int nSapLine = oSapLineGroup.GetSampleLineIds().Count;
            netDxf.Tables.TextStyle dxfTextStyle = new netDxf.Tables.TextStyle("shiwFont");
            dxfTextStyle.FontFile = "Calibri";

            try
            {
                string selfInsct = "";
                DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "BIM切片输出中...请耐心等待");
                for (int i = 0; i < nSapLine; i++)
                {
                    ObjectId oSplineId = oSapLineGroup.GetSampleLineIds()[i];
                    SampleLine oSapline = commandHandler.GetOpenObject<SampleLine>(db, oSplineId);

                    foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                    {
                        ObjectId id = oSapline.GetMaterialSectionId(oMatlist.Guid, matListItem.Guid);
                        if (id == null) continue;

                        MaterialSection oMatSection = commandHandler.GetOpenObject<MaterialSection>(db, id);
                        List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                        foreach (SectionPoint omatSpts in oMatSection.SectionPoints)
                        {
                            mVertices.Add(new netDxf.Entities.LwPolylineVertex(omatSpts.Location.X * 1000, omatSpts.Location.Y * 1000));
                        }

                        if (mVertices.Count != 0)
                        {
                            if (geomHandler.Check_PlineSelfIntersect(db, mVertices) == true)
                            {
                                selfInsct = "桩号：" + oSapline.Station.ToString("0.00") + "  结构名称：" + matListItem.Name + "\n";
                            }

                            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
                            List<netDxf.Entities.LwPolylineVertex> dxfEntitie_removeLastVertex = new List<netDxf.Entities.LwPolylineVertex>();
                            foreach (netDxf.Entities.LwPolylineVertex a in mVertices)
                            {
                                dxfEntitie_removeLastVertex.Add(a);
                            }
                            dxfEntitie_removeLastVertex.RemoveAt(dxfEntitie_removeLastVertex.Count - 1);

                            dxf.AddEntity(new netDxf.Entities.LwPolyline(dxfEntitie_removeLastVertex, true));
                            dxf.AddEntity(new netDxf.Entities.Text(matListItem.Name, geomHandler.Get_Polygon_InnerPt(mVertices), 100, dxfTextStyle));


                            string itemPath = BIMSectionPath + "\\" + oAlignment.Name + "-" + matListItem.Name;
                            System.IO.Directory.CreateDirectory(itemPath);
                            string sectionPath = itemPath + "\\断面";
                            System.IO.Directory.CreateDirectory(sectionPath);

                            if (i < nSapLine - 1)
                            {

                                //SampleLine oSapline_next = commandHandler.GetOpenObject<SampleLine>(db, oSapLineGroup.GetSampleLineIds()[i + 1]);
                                //dxf.Save(sectionPath + "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                                //                                                            (oSapline.Station * 1000).ToString("F0") + "-" +
                                //                                                            (oSapline_next.Station * 1000).ToString("F0") + ".dxf");

                                //20190519改为米m为单位，以下不需要了，因为不要求最终点的桩号+1m的
                                SampleLine oSapline_next = commandHandler.GetOpenObject<SampleLine>(db, oSapLineGroup.GetSampleLineIds()[i + 1]);
                                dxf.Save(sectionPath + "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                                                                                            (oSapline.Station).ToString("F3") + ".dxf");

                            }
                            //else
                            //{
                            //    dxf.Save(sectionPath + "\\" + oAlignment.Name + "-"  + (1 + i).ToString() + "#" +
                            //                                        (oSapline.Station * 1000).ToString("F0") + "-" +
                            //                                        (oSapline.Station * 1000 + 1000).ToString("F0") + ".dxf");
                            //}

                            //材质文件
                            IOHandler.export_Material_CSV(itemPath, matListItem.Name, oMatlist);


                            //轴线文件
                            double startStation;
                            double endStation;
                            cadHandler.get_sapGroup_Min_Max(db, oSapLineGroup, out startStation, out endStation);
                            IOHandler.export_AlignmentInfo_Type_CSV(oAlignment, oAlignment.StartingStation, oAlignment.EndingStation, 0, 0, itemPath + "\\" + "轴线.csv");
                        }
                    }
                    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / nSapLine));
                }
                DialogWindowsManager.CloseWaitingAndProgressForm();

                foreach (QTOMaterial matListItem in oMatlist) //压缩zip
                {
                    commandHandler.createzip(BIMSectionPath + "\\" + oAlignment.Name + "-" + matListItem.Name, true);
                }

                if (string.IsNullOrEmpty(selfInsct) == false)
                {
                    string info = "\n有结构相交:\n" + selfInsct + "请修改C3D或对应dxf文件，否则将会导致BRIEF软件无法生成对应实体!";
                    DialogResult result = MessageBox.Show(info, "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    ed.WriteMessage(info);
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\nshiw_BIMsection-extract_QTOItem_mats:" + ex.ToString());
            }//try
        }

        //提取构件（断面内的单个构件，针对施工进度）
        public static void extract_QTOItem_mat(Database db, Editor ed, SampleLineGroup oSapLineGroup, Alignment oAlignment,
                                                QTOMaterialList oMatlist, string BIMSectionPath)
        {
            int nSapLine = oSapLineGroup.GetSampleLineIds().Count;
            netDxf.Tables.TextStyle dxfTextStyle = new netDxf.Tables.TextStyle("shiwFont");
            dxfTextStyle.FontFile = "Calibri";

            try
            {
                //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, "BIM切片输出中...请耐心等待");
                for (int i = 0; i < nSapLine; i++)
                {
                    ObjectId oSplineId = oSapLineGroup.GetSampleLineIds()[i];
                    SampleLine oSapline = commandHandler.GetOpenObject<SampleLine>(db, oSplineId);

                    string[] sapName = oSapLineGroup.Name.Split(new char[2] { '(', ')' });
                    string expectedItemName = sapName[2];

                    foreach (QTOMaterial matListItem in oMatlist) //所有的shape都应该有不同的名称，材质与之对应才行
                    {
                        if (matListItem.Name != expectedItemName) continue;
                        ObjectId id = oSapline.GetMaterialSectionId(oMatlist.Guid, matListItem.Guid);
                        if (id == null) continue;

                        MaterialSection oMatSection = commandHandler.GetOpenObject<MaterialSection>(db, id);
                        List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                        foreach (SectionPoint omatSpts in oMatSection.SectionPoints)
                        {
                            mVertices.Add(new netDxf.Entities.LwPolylineVertex(omatSpts.Location.X * 1000, omatSpts.Location.Y * 1000));
                        }

                        if (mVertices.Count != 0)
                        {
                            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
                            List<netDxf.Entities.LwPolylineVertex> dxfEntitie_removeLastVertex = new List<netDxf.Entities.LwPolylineVertex>();
                            foreach (netDxf.Entities.LwPolylineVertex a in mVertices)
                            {
                                dxfEntitie_removeLastVertex.Add(a);
                            }
                            dxfEntitie_removeLastVertex.RemoveAt(dxfEntitie_removeLastVertex.Count - 1);

                            dxf.AddEntity(new netDxf.Entities.LwPolyline(dxfEntitie_removeLastVertex, true));
                            dxf.AddEntity(new netDxf.Entities.Text(matListItem.Name, geomHandler.Get_Polygon_InnerPt(mVertices), 100, dxfTextStyle));


                            string itemPath = BIMSectionPath + "\\" + oAlignment.Name + "-" + matListItem.Name + "(" + sapName[1] + ")";
                            System.IO.Directory.CreateDirectory(itemPath);
                            string sectionPath = itemPath + "\\断面";
                            System.IO.Directory.CreateDirectory(sectionPath);

                            if (i < nSapLine - 1)
                            {
                                //SampleLine oSapline_next = commandHandler.GetOpenObject<SampleLine>(db, oSapLineGroup.GetSampleLineIds()[i + 1]);
                                //dxf.Save(sectionPath + "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                                //                                                            (oSapline.Station * 1000).ToString("F0") + "-" +
                                //                                                            (oSapline_next.Station * 1000).ToString("F0") + ".dxf");

                                //20190519改为米m为单位，以下不需要了，因为不要求最终点的桩号+1m的
                                SampleLine oSapline_next = commandHandler.GetOpenObject<SampleLine>(db, oSapLineGroup.GetSampleLineIds()[i + 1]);
                                dxf.Save(sectionPath + "\\" + oAlignment.Name + "#" + (1 + i).ToString() + "#" +
                                                                                            (oSapline.Station).ToString("F3") + ".dxf");
                            }
                            //else
                            //{
                            //    dxf.Save(sectionPath + "\\" + oAlignment.Name + "-" + (1 + i).ToString() + "#" +
                            //                                        (oSapline.Station * 1000).ToString("F0") + "-" +
                            //                                        (oSapline.Station * 1000 + 1000).ToString("F0") + ".dxf");
                            //}



                            //材质文件
                            IOHandler.export_Material_CSV(itemPath, matListItem.Name, oMatlist);

                            //轴线文件
                            double startStation;
                            double endStation;
                            cadHandler.get_sapGroup_Min_Max(db, oSapLineGroup, out startStation, out endStation);
                            IOHandler.export_AlignmentInfo_Type_CSV(oAlignment, startStation, endStation, 0, 0, itemPath + "\\" + "轴线.csv");
                        }
                    }
                    //DialogWindowsManager.setWaitingAndProgressFormPercent((int)(i * 100 / nSapLine));
                }

                //压缩zip
                DirectoryInfo TheFolder = new DirectoryInfo(BIMSectionPath);
                foreach (DirectoryInfo eachFile in TheFolder.GetDirectories())
                {
                    commandHandler.createzip(eachFile.FullName, true);
                }
                //DialogWindowsManager.CloseWaitingAndProgressForm();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\nshiw_BIMsection-extract_QTOItem_mats:" + ex.ToString());
            }//try
        }

        #endregion


        #region【7】多段线绘制
        //输出多段线对应的dxf
        public static bool ExportDXF_single_PLine(List<Point2d> surfacePts, string fileName)
        {
            if (surfacePts == null || surfacePts.Count == 0) return false;

            Vector2 centerPt = new Vector2();
            List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
            foreach (Point2d secPoint in surfacePts)
            {
                mVertices.Add(new netDxf.Entities.LwPolylineVertex(secPoint.X, secPoint.Y));
                if (secPoint.X == 0.0)
                    centerPt = new Vector2(secPoint.X, secPoint.Y);
            }


            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
            netDxf.Entities.LwPolyline pl = new netDxf.Entities.LwPolyline(mVertices, false);
            pl.Color = netDxf.AciColor.Red;

            dxf.AddEntity(pl);


            netDxf.Entities.Line horL = new netDxf.Entities.Line(new Vector2(0, 50), new Vector2(0, -50));
            horL.Color = netDxf.AciColor.LightGray;
            netDxf.Entities.Line verL = new netDxf.Entities.Line(new Vector2(-100, 0), new Vector2(100, 0));
            verL.Color = netDxf.AciColor.LightGray;
            dxf.AddEntity(horL);
            dxf.AddEntity(verL);

            if (centerPt != null)
            {
                netDxf.Entities.Text text = new netDxf.Entities.Text(centerPt.Y.ToString("0.000"), centerPt, 1);
                dxf.AddEntity(text);
            }

            dxf.Save(fileName);

            return true;
        }//ExportDXF_single_PLine

        //输出多段线对应的dxf
        public static bool ExportDXF_single_PLine(Point3dCollection surfacePts, string fileName)
        {
            if (surfacePts == null || surfacePts.Count == 0) return false;

            List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
            foreach (Point3d secPoint in surfacePts)
            {
                mVertices.Add(new netDxf.Entities.LwPolylineVertex(secPoint.X, secPoint.Y));
            }


            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
            netDxf.Entities.LwPolyline pl = new netDxf.Entities.LwPolyline(mVertices, false);
            pl.Color = netDxf.AciColor.Red;

            dxf.AddEntity(pl);
            dxf.Save(fileName);

            return true;
        }//ExportDXF_single_PLine


        //输出多段线对应的dxf
        public static bool ExportDXF_multiple_PLines(List<Point3dCollection> m_pls, string fileName)
        {
            if (m_pls == null || m_pls.Count == 0) return false;


            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010

            foreach (Point3dCollection m_pl in m_pls)
            {
                //转换为netDxf格式
                List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                foreach (Point3d secPoint in m_pl)
                    mVertices.Add(new netDxf.Entities.LwPolylineVertex(secPoint.X, secPoint.Y));

                netDxf.Entities.LwPolyline pl = new netDxf.Entities.LwPolyline(mVertices, false);
                pl.Color = netDxf.AciColor.Red;

                //增加单元个体
                dxf.AddEntity(pl);
            }


            dxf.Save(fileName);
            return true;
        }//ExportDXF_single_PLine

        //输出多组边界shiwBoundary的dxf
        public static bool ExportDXF_shiwBoundaries(List<List<shiwBoundary>> allBoundaries, string fileName)
        {
            if (allBoundaries == null || allBoundaries.Count == 0) return false;

            DxfDocument dxf = new DxfDocument(netDxf.Header.DxfVersion.AutoCad2010); //AutoCad2010
            int cadColor = 1; //每组边界的颜色
            foreach (List<shiwBoundary> oneSetBoundary in allBoundaries)
            {
                
                foreach (shiwBoundary oneBound in oneSetBoundary)
                {
                    //转换为netDxf格式
                    List<netDxf.Entities.LwPolylineVertex> mVertices = new List<netDxf.Entities.LwPolylineVertex>();
                    foreach (Point3d secPoint in oneBound.pt3ds)
                        mVertices.Add(new netDxf.Entities.LwPolylineVertex(secPoint.X, secPoint.Y));

                    netDxf.Entities.LwPolyline pl = new netDxf.Entities.LwPolyline(mVertices, false);
                    pl.Color = netDxf.AciColor.FromCadIndex((short)cadColor);

                    //增加单元个体
                    dxf.AddEntity(pl);
                }

                cadColor = cadColor + 1;
            }





            dxf.Save(fileName);
            return true;
        }//ExportDXF_single_PLine

        //绘制单根多段线
        public static bool draw_PolyLine(Document m_doc, Database m_db, Editor m_ed, Point3dCollection pts)
        {
            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                try
                {
                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);

                    using (Polyline3d pl = new Polyline3d(Poly3dType.SimplePoly, pts, false))
                    {
                        //pl.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 4); //青色
                        acBlkTblRec.AppendEntity(pl);
                        //geomHandler.Draw_zoom(m_doc, m_db, pl.Bounds.Value.MinPoint, pl.Bounds.Value.MaxPoint);
                    }
                    m_trans.Commit();
                }
                catch
                {
                    m_trans.Dispose();
                    return false;
                }
            }


            m_ed.UpdateScreen();
            m_ed.Regen();
            return true;
        }
        
        //绘制单根多段线,带有颜色和闭合选项
        public static bool draw_PolyLine(Document m_doc, Database m_db, Editor m_ed, 
                                         Point3dCollection pts, bool closed,
                                          Color color)
        {
            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                try
                {
                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);

                    using (Polyline3d pl = new Polyline3d(Poly3dType.SimplePoly, pts, closed))
                    {
                        pl.Color = color;
                        acBlkTblRec.AppendEntity(pl);
                        //geomHandler.Draw_zoom(m_doc, m_db, pl.Bounds.Value.MinPoint, pl.Bounds.Value.MaxPoint);
                    }
                    m_trans.Commit();
                }
                catch
                {
                    m_trans.Dispose();
                    return false;
                }
            }


            //m_ed.UpdateScreen();
            //m_ed.Regen();
            return true;
        }

        //绘制单根多段线
        public static bool draw_PolyLine(Document m_doc, Database m_db, Editor m_ed, Point2dCollection pts, bool zoom)
        {
            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {
                try
                {
                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);

                    using (Polyline pl = new Polyline(pts.Count))
                    {
                        int i = 0;
                        foreach (Point2d pt in pts)
                        {
                            pl.AddVertexAt(i, pt, 0, 0, 0);
                            i = i + 1;
                        }
                        
                        //pl.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(ColorMethod.ByAci, 4); //青色
                        acBlkTblRec.AppendEntity(pl);
                        if(zoom) geomHandler.Draw_zoom(m_doc, m_db, pl.Bounds.Value.MinPoint, pl.Bounds.Value.MaxPoint);
                    }
                    m_trans.Commit();
                }
                catch
                {
                    m_trans.Dispose();
                    return false;
                }
            }


            m_ed.UpdateScreen();
            //m_ed.Regen();
            return true;
        }

        //绘制多根多段线
        public static bool draw_PolyLines(Document m_doc, Database m_db, Editor m_ed, string path, string info)
        {
            var allfiles = commandHandler.GetFilesToProcess(path, new[] { ".txt", ".csv" });
            int nfile = allfiles.Count();

            //DialogWindowsManager.ShowWaitingAndProgressFormWithoutOwner(WaitAndProgressType.WaitingAndProgress, info + "\n共" + nfile.ToString() + "个文件");
            int ipts = 0;

            foreach (string ff in allfiles)
            {
                try
                {
                    Point2dCollection pts = IOHandler.NPOI_Csv2Polyline(ff);
                    cadHandler.draw_PolyLine(m_doc, m_db, m_ed, pts, true);
                }
                catch
                {
                    //DialogWindowsManager.CloseWaitingAndProgressForm();
                    continue;
                    //return false;
                }

                //if (ipts * 100 / nfile % 5 == 0)
                //    DialogWindowsManager.setWaitingAndProgressFormPercent((int)(ipts * 100 / nfile));
                ipts++;
            }
            //DialogWindowsManager.CloseWaitingAndProgressForm();

            return true;
        }


        //绘制多根多段线
        public static bool draw_PolyLines(Document m_doc, Database m_db, Editor m_ed,
                                          List<Point3dCollection> pts, bool closed,
                                          Color color)
        {

            using (Transaction m_trans = m_db.TransactionManager.StartTransaction())
            {

                try
                {
                    BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(m_db, m_db.BlockTableId);
                    BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(m_db, acBlkTbl[BlockTableRecord.ModelSpace]);

                    foreach (Point3dCollection pt in pts)
                    {
                        using (Polyline3d pl = new Polyline3d(Poly3dType.SimplePoly, pt, closed))
                        {
                            pl.Color = color;
                            acBlkTblRec.AppendEntity(pl);
                        }
                    }//foreach

                    m_trans.Commit();
                }
                catch
                {
                    m_trans.Abort();
                    return false;
                }
                finally
                {
                    m_trans.Dispose();
                }
            }

            m_ed.UpdateScreen();
            m_ed.Regen();
            return true;
        }
        #endregion


        #region 【8】CAD object类操作
        //根据id删除AutoCAD元素，集合
        public static void deleteObjects(Document acDoc, Database acCurDb, ObjectIdCollection ids)
        {
            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {
                BlockTable blockTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord modelSpace = tr.GetObject(blockTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                foreach (ObjectId entId in ids)
                {
                    try
                    {
                        Autodesk.AutoCAD.DatabaseServices.Entity ent = tr.GetObject(entId, OpenMode.ForWrite, true, false) as Autodesk.AutoCAD.DatabaseServices.Entity;
                        ent.UpgradeOpen();
                        ent.Erase(true);
                    }
                    catch (System.Exception e)
                    {
                        //acDoc.Editor.WriteMessage("某对象无法删除: " + e.Message);
                    }
                }
                tr.Commit();
            }

            return;
        }

        //根据id删除AutoCAD元素，单个
        public static void deleteObject(Document acDoc, Database acCurDb, ObjectId id)
        {
            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {
                BlockTable blockTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord modelSpace = tr.GetObject(blockTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                try
                {
                    Autodesk.AutoCAD.DatabaseServices.Entity ent = tr.GetObject(id, OpenMode.ForWrite, true, false) as Autodesk.AutoCAD.DatabaseServices.Entity;
                    ent.UpgradeOpen();
                    ent.Erase(true);
                }
                catch (System.Exception e)
                {
                    //acDoc.Editor.WriteMessage("某对象无法删除: " + e.Message);
                }

                tr.Commit();
            }

            return;
        }


        //炸开所有元素
        public static void Explodingblocks(Document acDoc, Database acCurDb)
        {
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the Block table for read
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;


                // Insert the block into the current space
                foreach (ObjectId blkRecId in acBlkTbl)
                {
                    BlockReference acBlkRef = commandHandler.GetOpenObject<BlockReference>(acCurDb, blkRecId);

                    BlockTableRecord acCurSpaceBlkTblRec;
                    acCurSpaceBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                    using (DBObjectCollection dbObjCol = new DBObjectCollection())
                    {
                        acBlkRef.Explode(dbObjCol);

                        // Open one at a time
                        //Entity ent = (Entity)tr.GetObject(so.ObjectId, OpenMode.ForRead);

                        //// Explode the object into our collection
                        //ent.Explode(objs);

                        //// Erase the original, if requested
                        //ent.UpgradeOpen();
                        //ent.Erase();
                        foreach (Autodesk.AutoCAD.DatabaseServices.Entity acEnt in dbObjCol)
                        {
                            // Add the new object to the block table record and the transaction
                            acCurSpaceBlkTblRec.AppendEntity(acEnt);
                            acTrans.AddNewlyCreatedDBObject(acEnt, true);
                        }
                    }
                }



                // Save the new object to the database
                acTrans.Commit();

                // Dispose of the transaction
            }
        }

        #endregion


        #region 【9】hatch solid 类操作
        //查找CAD中所有的指定单元Solid
        public static ObjectIdCollection Find_AllSolid(Document acDoc, Database acCurDb, Color color)
        {
            //List<Solid> allSolid = new List<Solid>();
            ObjectIdCollection allSolidIds = new ObjectIdCollection();

            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {
                // 打开资源库
                BlockTable acBlkTbl;
                acBlkTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                // Open the Block table record Model space for write
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = tr.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                foreach (ObjectId id in acBlkTblRec)
                {
                    try
                    {
                        Solid acSolid = tr.GetObject(id, OpenMode.ForWrite) as Solid;
                        if (acSolid != null)
                        {
                            if (acSolid.Color == color) //用颜色匹配
                            {
                                //allSolid.Add(acSolid);
                                allSolidIds.Add(acSolid.ObjectId);
                            }

                        }
                        else
                        {
                            continue;
                        }
                    }
                    catch
                    {
                    }

                }

                tr.Commit();
                tr.Dispose();
            }

            return allSolidIds;
        }

        //从solid中提取多段线
        public static ObjectIdCollection Draw_PolylinesFrom_SolidHatch(Document doc, Database db, ObjectIdCollection solidIds)
        {
            ObjectIdCollection ids = new ObjectIdCollection();

            using (Transaction m_trans = db.TransactionManager.StartTransaction())
            {
                BlockTable acBlkTbl = commandHandler.GetOpenObject<BlockTable>(db, db.BlockTableId);
                BlockTableRecord acBlkTblRec = commandHandler.GetWriteObject<BlockTableRecord>(db, acBlkTbl[BlockTableRecord.ModelSpace]);

                List<Polyline> polys = new List<Polyline>();
                foreach (ObjectId solidId in solidIds)
                {
                    try
                    {
                        //get solid
                        Solid solid = commandHandler.GetOpenObject<Solid>(db, solidId);

                        //get all strechPoints
                        Point3dCollection p3ds = new Point3dCollection();
                        solid.GetStretchPoints(p3ds);

                        //create new 2D-Polyline 
                        Polyline poly = new Polyline();
                        poly.SetDatabaseDefaults();
                        for (int i = 0; i < p3ds.Count; i = i + 1)
                        {
                            poly.AddVertexAt(i, new Point2d(p3ds[i].X, p3ds[i].Y), 0, 0, 0);
                        }
                        poly.Closed = true;

                        if (poly.Area < 1e-3) continue; //面积过小的不需要

                        acBlkTblRec.AppendEntity(poly);
                        m_trans.AddNewlyCreatedDBObject(poly, true);

                        //add to the collection
                        polys.Add(poly);
                        ids.Add(poly.ObjectId);
                    }
                    catch
                    {
                        continue;
                    }
                }
                m_trans.Commit();
                m_trans.Dispose();
            }//using

            return ids;

        }//hatchObjects


        //填充对象Hatch
        public static Hatch hatchObjects(Document acDoc, Database acCurDb, ObjectIdCollection ids, Color color)
        {
            Hatch hatch = new Hatch();

            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {
                BlockTable blockTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord modelSpace = tr.GetObject(blockTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                // 创建填充对象
                //Hatch hatch = new Hatch();
                modelSpace.AppendEntity(hatch);
                tr.AddNewlyCreatedDBObject(hatch, true);

                hatch.SetHatchPattern(HatchPatternType.PreDefined, "ANSI31");
                hatch.Associative = false;
                hatch.Color = color;

                foreach (ObjectId id in ids)
                {
                    ObjectIdCollection newids = new ObjectIdCollection();
                    newids.Add(id);
                    hatch.AppendLoop(HatchLoopTypes.Default, newids);
                }
                hatch.EvaluateHatch(true);

                tr.Commit();
                tr.Dispose();
            }//using

            return hatch;

        }//hatchObjects


        //创建新的dwg，并在其内填充对象Hatch
        public static bool hatchObjects(ObjectIdCollection ids, Color color)
        {
            string strTemplatePath = "C:\\Users\\X1\\AppData\\Local\\Autodesk\\C3D 2016\\chs\\Template\\AutoCAD Template\\acad.dwt";

            DocumentCollection acDocMgr = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager;
            Document acDoc = acDocMgr.Add(strTemplatePath);
            Database acCurDb = acDoc.Database;
            acDocMgr.MdiActiveDocument = acDoc;

            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {
                BlockTable blockTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord modelSpace = tr.GetObject(blockTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                // 创建填充对象
                Hatch hatch = new Hatch();
                modelSpace.AppendEntity(hatch);
                tr.AddNewlyCreatedDBObject(hatch, true);

                hatch.SetHatchPattern(HatchPatternType.PreDefined, "ANSI31");
                hatch.Associative = false;
                hatch.Color = color;

                if (ids.Count > 1000)
                {
                    System.Windows.Forms.MessageBox.Show("耗时较长...\n请耐心等待", "Information");
                }

                foreach (ObjectId id in ids)
                {
                    ObjectIdCollection newids = new ObjectIdCollection();
                    newids.Add(id);
                    hatch.AppendLoop(HatchLoopTypes.Default, newids);
                }
                hatch.EvaluateHatch(true);

                tr.Commit();
                tr.Dispose();
            }//using

            string dwgname = @"c:\DatabaseWithDefCons.dwg";
            acCurDb.SaveAs(dwgname, DwgVersion.Current);


            return true;

        }//hatchObjects


        #endregion


        #region 【10】图片Raster类操作
        //在CAD中插入图片Raster
        public static void AttachRasterImage(Document acDoc, Database acCurDb, string strImgName, string strFileName)
        {
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Define the name and image to use
                strImgName = "WorldMap";
                strFileName = "C:\\AutoCAD\\Sample\\VBA\\WorldMap.TIF";

                RasterImageDef acRasterDef;
                bool bRasterDefCreated = false;
                ObjectId acImgDefId;

                //获取图片库
                ObjectId acImgDctID = RasterImageDef.GetImageDictionary(acCurDb);

                //如果没有外部引用直接退出
                if (acImgDctID.IsNull)
                {
                    return;
                    //acImgDctID = RasterImageDef.CreateImageDictionary(acCurDb);
                }

                // 打开该图片库
                DBDictionary acImgDict = acTrans.GetObject(acImgDctID, OpenMode.ForRead) as DBDictionary;

                // Check to see if the image definition already exists
                if (acImgDict.Contains(strImgName))
                {
                    acImgDefId = acImgDict.GetAt(strImgName);
                    acRasterDef = acTrans.GetObject(acImgDefId, OpenMode.ForWrite) as RasterImageDef;
                }
                else
                {
                    // 创建一个插入图片
                    RasterImageDef acRasterDefNew = new RasterImageDef();

                    // 设置路径
                    acRasterDefNew.SourceFileName = strFileName;

                    // 链接图片，但不实例化
                    acRasterDefNew.Load();

                    // 载入图片库
                    acImgDict.UpgradeOpen();
                    acImgDefId = acImgDict.SetAt(strImgName, acRasterDefNew);
                    acTrans.AddNewlyCreatedDBObject(acRasterDefNew, true);
                    acRasterDef = acRasterDefNew;
                    bRasterDefCreated = true;
                }

                // 打开资源库
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                // Open the Block table record Model space for write
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace],
                                                OpenMode.ForWrite) as BlockTableRecord;

                // 创建一个新的图片
                using (RasterImage acRaster = new RasterImage())
                {
                    acRaster.ImageDefId = acImgDefId;

                    // 使用ImageWidth\ImageHeight来获取图片的像素大小(1024 x 768).
                    // 使用ResolutionMMPerPixel结合像素大小，计算实际的长度（公制英制不一样）

                    Vector3d width;
                    Vector3d height;
                    if (acCurDb.Measurement == MeasurementValue.English)
                    {
                        width = new Vector3d((acRasterDef.ResolutionMMPerPixel.X * acRaster.ImageWidth) / 25.4, 0, 0);
                        height = new Vector3d(0, (acRasterDef.ResolutionMMPerPixel.Y * acRaster.ImageHeight) / 25.4, 0);
                    }
                    else
                    {
                        width = new Vector3d(acRasterDef.ResolutionMMPerPixel.X * acRaster.ImageWidth, 0, 0);
                        height = new Vector3d(0, acRasterDef.ResolutionMMPerPixel.Y * acRaster.ImageHeight, 0);
                    }

                    // 插入点 
                    Point3d insPt = new Point3d(5.0, 5.0, 0.0);

                    // 设置坐标系
                    CoordinateSystem3d coordinateSystem = new CoordinateSystem3d(insPt, width * 2, height * 2);
                    acRaster.Orientation = coordinateSystem;

                    // Set the rotation angle for the image
                    acRaster.Rotation = 0;

                    // 实例插入
                    acBlkTblRec.AppendEntity(acRaster);
                    acTrans.AddNewlyCreatedDBObject(acRaster, true);

                    // 创建实例和源的链接，避免显示为“未引用”
                    RasterImage.EnableReactors(true);
                    acRaster.AssociateRasterDef(acRasterDef);

                    if (bRasterDefCreated)
                    {
                        acRasterDef.Dispose();
                    }
                }

                // Save the new object to the database
                acTrans.Commit();

                // Dispose of the transaction
            }


        }

        //查找CAD中所有的图片
        public static List<RasterImage> findAllImages(Document acDoc, Database acCurDb)
        {
            List<RasterImage> allImages = new List<RasterImage>();

            using (Transaction tr = acCurDb.TransactionManager.StartTransaction())
            {

                // 打开资源库
                BlockTable acBlkTbl;
                acBlkTbl = tr.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                // Open the Block table record Model space for write
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = tr.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;


                foreach (ObjectId id in acBlkTblRec)
                {

                    try
                    {
                        RasterImage acRaster = tr.GetObject(id, OpenMode.ForWrite) as RasterImage;
                        if (acRaster != null)
                            allImages.Add(acRaster);

                        //acDoc.Editor.WriteMessage("名称：" + acRaster.Name + "\n");
                        //acDoc.Editor.WriteMessage("Id：" + acRaster.ObjectId + "\n");
                        //acDoc.Editor.WriteMessage("引用：" + acRaster.ImageDefId + "\n");
                        //acDoc.Editor.WriteMessage("路径：" + acRaster.Path + "\n");
                        //acDoc.Editor.WriteMessage("reactorid：" + acRaster.ReactorId + "\n");
                        //acDoc.Editor.WriteMessage("插入点：" + acRaster.Position + "\n");
                        //acDoc.Editor.WriteMessage("旋转弧度：" + acRaster.Rotation + "\n");
                        //acDoc.Editor.WriteMessage("大小：" + acRaster.ImageSize(true) + "," + acRaster.ImageSize(false) + "\n");
                        //acDoc.Editor.WriteMessage("图片高度：" + acRaster.ImageHeight + "\n");
                        //acDoc.Editor.WriteMessage("图片宽度：" + acRaster.ImageWidth + "\n");
                        //acDoc.Editor.WriteMessage("高度：" + acRaster.Height + "\n");
                        //acDoc.Editor.WriteMessage("宽度：" + acRaster.Width + "\n");
                        //acDoc.Editor.WriteMessage("点集：" + acRaster.GetVertices() + "\n");
                        //acDoc.Editor.WriteMessage("缩放：" + acRaster.Scale + "\n");
                        //acDoc.Editor.WriteMessage("延伸字典：" + acRaster.ExtensionDictionary + "\n");
                    }
                    catch
                    { }

                }

                tr.Commit();
                tr.Dispose();
            }

            return allImages;
        }

        //在CAD中获取指定范围内的图片Raster
        public static RasterImage findRasterImage(Document acDoc, Database acCurDb, Point3d minP, Point3d maxP)
        {
            RasterImage ri = null;

            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                RasterImageDef acRasterDef;
                bool bRasterDefCreated = false;
                ObjectId acImgDefId;

                // 打开资源库
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                // Open the Block table record Model space for write
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                //获取图片库的id，如果没有外部引用直接退出
                ObjectId acImgDctID = RasterImageDef.GetImageDictionary(acCurDb);
                if (acImgDctID.IsNull)
                {
                    return ri;
                    //acImgDctID = RasterImageDef.CreateImageDictionary(acCurDb);
                }

                // 打开该图片库
                DBDictionary acImgDict = acTrans.GetObject(acImgDctID, OpenMode.ForRead) as DBDictionary;

                ObjectId id = acImgDict.GetAt("3");
                RasterImageDef acRasterDefNew = commandHandler.GetWriteObject<RasterImageDef>(acCurDb, id);


                //Dictionary<ObjectId, RasterImageDef> imageDefinitions = new Dictionary<ObjectId, RasterImageDef>();
                //DBDictionary imageDictionary = (DBDictionary)acTrans.GetObject(RasterImageDef.GetImageDictionary(database), OpenMode.ForWrite);
                //foreach (DBDictionaryEntry entry in acImgDict)
                //{
                //    ObjectId id = (ObjectId)entry.Value;
                //    RasterImageDef rasterImageDef = acTrans.GetObject(id, OpenMode.ForWrite) as RasterImageDef;
                //    //if (jpgPaths.Contains(rasterImageDef.LocateActivePath()))
                //    //    imageDefinitions.Add(id, rasterImageDef);
                //}
                //foreach (KeyValuePair<ObjectId, RasterImageDef> item in imageDefinitions)
                //{
                //    imageDictionary.Remove(item.Key);
                //    item.Value.Erase();
                //}

                return ri;
                /*
                // Check to see if the image definition already exists
                if (acImgDict.Contains(strImgName))
                {
                    acImgDefId = acImgDict.GetAt(strImgName);
                    acRasterDef = acTrans.GetObject(acImgDefId, OpenMode.ForWrite) as RasterImageDef;
                }
                else
                {
                    // 创建一个插入图片
                    RasterImageDef acRasterDefNew = new RasterImageDef();

                    // 设置路径
                    acRasterDefNew.SourceFileName = strFileName;

                    // 链接图片，但不实例化
                    acRasterDefNew.Load();

                    // 载入图片库
                    acImgDict.UpgradeOpen();
                    acImgDefId = acImgDict.SetAt(strImgName, acRasterDefNew);
                    acTrans.AddNewlyCreatedDBObject(acRasterDefNew, true);
                    acRasterDef = acRasterDefNew;
                    bRasterDefCreated = true;
                }



                // 创建一个新的图片
                using (RasterImage acRaster = new RasterImage())
                {
                    acRaster.ImageDefId = acImgDefId;

                    // 使用ImageWidth\ImageHeight来获取图片的像素大小(1024 x 768).
                    // 使用ResolutionMMPerPixel结合像素大小，计算实际的长度（公制英制不一样）

                    Vector3d width;
                    Vector3d height;
                    if (acCurDb.Measurement == MeasurementValue.English)
                    {
                        width = new Vector3d((acRasterDef.ResolutionMMPerPixel.X * acRaster.ImageWidth) / 25.4, 0, 0);
                        height = new Vector3d(0, (acRasterDef.ResolutionMMPerPixel.Y * acRaster.ImageHeight) / 25.4, 0);
                    }
                    else
                    {
                        width = new Vector3d(acRasterDef.ResolutionMMPerPixel.X * acRaster.ImageWidth, 0, 0);
                        height = new Vector3d(0, acRasterDef.ResolutionMMPerPixel.Y * acRaster.ImageHeight, 0);
                    }

                    // 插入点 
                    Point3d insPt = new Point3d(5.0, 5.0, 0.0);

                    // 设置坐标系
                    CoordinateSystem3d coordinateSystem = new CoordinateSystem3d(insPt, width * 2, height * 2);
                    acRaster.Orientation = coordinateSystem;

                    // Set the rotation angle for the image
                    acRaster.Rotation = 0;

                    // 实例插入
                    acBlkTblRec.AppendEntity(acRaster);
                    acTrans.AddNewlyCreatedDBObject(acRaster, true);

                    // 创建实例和源的链接，避免显示为“未引用”
                    RasterImage.EnableReactors(true);
                    acRaster.AssociateRasterDef(acRasterDef);

                    if (bRasterDefCreated)
                    {
                        acRasterDef.Dispose();
                    }
                }

                // Save the new object to the database
                acTrans.Commit();

                // Dispose of the transaction
            }

    */
            }


        }

        #endregion




        public static string materialByName(string orignName)
        {
            string matName;

            if (orignName.Contains("袋装砂"))
                matName = "shiw袋装砂";
            else if (orignName.Contains("通长袋"))
                matName = "shiw通长袋";
            else if (orignName.Contains("砂被"))
                matName = "shiw砂被";
            else if (orignName.Contains("回填砂"))
                matName = "shiw回填砂";
            else if (orignName.Contains("沙"))
                matName = "shiw沙";
            else if (orignName.Contains("防浪墙"))
                matName = "shiw防浪墙";
            else if (orignName.Contains("扭王字块"))
                matName = "shiw混凝土";
            else if (orignName.Contains("混凝土") || orignName.Contains("Concrete"))
                matName = "shiw混凝土";
            else if (orignName.Contains("块石") || orignName.Contains("Rock") || orignName.Contains("垫层石") || orignName.Contains("护肩石") || orignName.Contains("基床石"))
                matName = "shiw块石";
            else if (orignName.Contains("碎石") || orignName.Contains("stone") || orignName.Contains("二片石"))
                matName = "shiw碎石";
            else if (orignName.Contains("镇脚") || orignName.Contains("护脚"))
                matName = "shiw镇脚";
            else if (orignName.Contains("净量"))//航道
                matName = "shiw净量";
            else if (orignName.Contains("超挖量"))//航道
                matName = "shiw超挖量";
            else if (orignName.Contains("超宽量"))//航道
                matName = "shiw超宽量";
            else if (orignName.Contains("超深量"))//航道
                matName = "shiw超深量";
            else
                matName = "shiw默认";


            return matName;
        }//materialByName









    }
}
