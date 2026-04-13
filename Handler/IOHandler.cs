using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using cadDB = Autodesk.AutoCAD.DatabaseServices;

namespace shiw_C3D.Handler
{
    class IOHandler
    {
        //读取施工进度 标准模板EXCEL
        public static DataTable NPOI_Excel2DataTable_ConstructPlan(string filePath)
        {
            System.Data.DataTable dataTable = null;
            FileStream fs = null;

            IWorkbook workbook = null;
            ISheet sheet = null;

            fs = File.OpenRead(filePath); //文件验真
            if (fs == null)
            {
                fs.Close();
                return null;
            }

            if (filePath.IndexOf(".xlsx") > 0) //2007版本
                workbook = new XSSFWorkbook(fs);
            else if (filePath.IndexOf(".xls") > 0) //2003版本
                workbook = new HSSFWorkbook(fs);

            if (workbook == null)
            {
                fs.Close();
                return null;
            }

            sheet = workbook.GetSheetAt(0);//读取第一个sheet
            if (sheet == null)
            {
                fs.Close();
                return null;
            }

            int rowCount = sheet.LastRowNum;//总行数
            if (rowCount == 0)
            {
                fs.Close();
                return null;
            }

            int ncol = 6;
            int nRow = rowCount - 1;
            string cellString;
            //double cellDouble;
            //int cellInt;
            //DateTime cellDat;
            DataRow dataRow = null;
            IRow row = null;
            ICell cell = null;
            dataTable = new System.Data.DataTable();
            dataTable.TableName = "CPlan";

            ////读取表头
            IRow headerRow = sheet.GetRow(0);
            for (int i = 0; i < ncol; i++)
            {
                cell = headerRow.GetCell(i);
                if (cell != null)
                {
                    cellString = cell.StringCellValue;
                    dataTable.Columns.Add(cellString);
                }
                else
                {
                    dataTable.Columns.Add("");
                }
            }

            ////核心数据
            for (int i = 1; i < nRow; i++)
            {
                row = sheet.GetRow(i);
                if (row == null) continue;

                //读取规则 string,double,double,dat,dat,string
                dataRow = dataTable.NewRow();

                #region read all value
                cell = row.GetCell(0);
                //CellType(Unknown = -1,Numeric = 0,String = 1,Formula = 2,Blank = 3,Boolean = 4,Error = 5,)
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.String)
                        dataRow[0] = cell.StringCellValue;
                    else
                        continue;
                }

                cell = row.GetCell(1);
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.Numeric)
                        dataRow[1] = cell.NumericCellValue;
                    else
                        continue;
                }

                cell = row.GetCell(2);
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.Numeric)
                        dataRow[2] = cell.NumericCellValue;
                    else
                        continue;
                }

                cell = row.GetCell(3);
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.Numeric)
                    {
                        short format = cell.CellStyle.DataFormat;//对时间格式（2015.12.5、2015/12/5、2015-12-5等）的处理
                        if (format == 14 || format == 31 || format == 57 || format == 58 || format == 176)
                            dataRow[3] = cell.DateCellValue;
                        else
                            continue;
                    }
                    else
                        continue;
                }

                cell = row.GetCell(4);
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.Numeric)
                    {
                        short format = cell.CellStyle.DataFormat;//对时间格式（2015.12.5、2015/12/5、2015-12-5等）的处理
                        if (format == 14 || format == 31 || format == 57 || format == 58 || format == 176)
                            dataRow[4] = cell.DateCellValue;
                        else
                            continue;
                    }
                    else
                        continue;
                }

                cell = row.GetCell(5);
                if (cell == null)
                    continue;
                else
                {
                    if (cell.CellType == CellType.String)
                        dataRow[5] = cell.StringCellValue;
                    else
                        continue;
                }
                #endregion

                dataTable.Rows.Add(dataRow);

            }//for i

            return dataTable;
        }//NPOI_Excel2DataTable_ConstructPlan

        //读取土方报告xlsx
        public static DataSet NPOI_volume2Dataset(string filePath)
        {
            FileStream fs = null;

            IWorkbook workbook = null;
            ISheet sheet = null;

            fs = File.OpenRead(filePath); //文件验真
            if (fs == null)
            {
                fs.Close();
                return null;
            }

            if (filePath.IndexOf(".xlsx") > 0) //2007版本
                workbook = new XSSFWorkbook(fs);
            else if (filePath.IndexOf(".xls") > 0) //2003版本
                workbook = new HSSFWorkbook(fs);

            if (workbook == null)
            {
                fs.Close();
                return null;
            }

            sheet = workbook.GetSheetAt(0);//读取第一个sheet
            if (sheet == null)
            {
                fs.Close();
                return null;
            }

            int rowCount = sheet.LastRowNum;//总行数
            if (rowCount == 0)
            {
                fs.Close();
                return null;
            }

            DataSet ds = new DataSet();
            System.Data.DataTable dt = null;
            string cellString;
            string ufileName;

            DataRow dataRow = null;
            IRow row = null;
            ICell cell = null;
            try
            {
                cell = sheet.GetRow(4).GetCell(0);//轴线
                cellString = cell.StringCellValue.Substring(5);
                ufileName = cellString;

                cell = sheet.GetRow(5).GetCell(0);//采样线
                cellString = cell.StringCellValue.Substring(8);
                ufileName = ufileName + "-" + cellString;

                ds.DataSetName = ufileName;

                ////核心数据
                for (int i = 11; i < rowCount; i++)
                {
                    row = sheet.GetRow(i);
                    cell = row.GetCell(0);
                    if (cell.StringCellValue.Contains("桩号"))
                    {
                        dt = new System.Data.DataTable();
                        dt.TableName = cell.StringCellValue.Substring(4);
                        dt.Columns.Add("项目");
                        dt.Columns.Add("断面量");
                        dt.Columns.Add("断面增量");
                        dt.Columns.Add("至本断面总量");

                        //工程量读取规则 
                        for (int j = i + 1; j <= rowCount; j++)
                        {
                            row = sheet.GetRow(j);
                            if (row.GetCell(1) != null && row.GetCell(2) != null
                                && row.GetCell(3) != null && row.GetCell(4) != null)
                            {
                                dataRow = dt.NewRow();
                                dataRow[0] = row.GetCell(1).StringCellValue;
                                dataRow[1] = row.GetCell(2).NumericCellValue;
                                dataRow[2] = row.GetCell(3).NumericCellValue;
                                dataRow[3] = row.GetCell(4).NumericCellValue;
                                dt.Rows.Add(dataRow);
                            }
                            else
                            {
                                i = j - 1;
                                break;
                            }
                        }
                        ds.Tables.Add(dt);
                    }
                }
            }
            catch
            {
                //("非土方表格EXCEL格式，请核查！:\n", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            return ds;
        }//NPOI_volume2Dataset

        //***标准化读取csv
        public static List<string[]> read_ASCII22List(string file, char[] standard)
        {
            // standard = new char[3] { ',', ' ', ';' };
            List<string[]> rst = new List<string[]>();

            //空值退出
            if (File.Exists(file) == false) return rst;

            //创建一个文件流
            FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None);
            StreamReader sw = new StreamReader(fs, System.Text.Encoding.Default);

            //读取数据
            string str = "";
            while (str != null)
            {
                str = sw.ReadLine();//读取一行
                if (str == null || string.IsNullOrWhiteSpace(str)) continue;//读完了就跳出循环
                string[] eachLine = str.Split(standard, StringSplitOptions.RemoveEmptyEntries); 

                rst.Add(eachLine);
            }

            sw.Close();
            fs.Close();
            return rst;
        }//read_ASCII22List



        //读取Qep沉降线列表
        public static DataSet NPOI_Csv2DataTable_Qep(string path)
        {
            DataSet dataSet = new DataSet("csvData");

            //遍历所有文件
            DirectoryInfo root = new DirectoryInfo(path);
            foreach (FileInfo f in root.GetFiles())
            {
                //过滤非csv文件
                if (f.Extension != ".csv") continue;

                //创建一个文件流
                FileStream fs = new FileStream(f.FullName, FileMode.Open, FileAccess.Read, FileShare.None);
                StreamReader sw = new StreamReader(fs, System.Text.Encoding.Default);

                //创建dataTable，重名则跳过
                System.Data.DataTable dataTable = new System.Data.DataTable();
                DataRow dataRow = null;
                string fileName = Path.GetFileNameWithoutExtension(f.FullName);

                if (dataSet.Tables.Contains(fileName))
                {
                    continue;
                }
                else
                {
                    dataTable.TableName = fileName;
                }

                dataTable.Columns.Add("X");
                dataTable.Columns.Add("dz");

                //读取数据
                string str = "";
                string lastRow1 = "";
                while (str != null)
                {
                    str = sw.ReadLine();//读取一行
                    if (str == null) break;//读完了就跳出循环

                    string[] eachLine = str.Split(',');
                    string x = eachLine[0];//x值
                    string dz = eachLine[6];//沉降值

                    if (x != lastRow1)//不等则新增一行
                    {
                        dataRow = dataTable.NewRow();
                        dataRow[0] = x;
                        dataRow[1] = dz;
                        dataTable.Rows.Add(dataRow);
                    }
                    else//相等则覆盖原值
                    {
                        dataTable.Rows[dataTable.Rows.Count - 1][1] = dz;
                    }
                    lastRow1 = x;
                }
                sw.Close();
                fs.Close();

                dataSet.Tables.Add(dataTable);
            }


            return dataSet;
        }//NPOI_Excel2DataTable_ConstructPlan


        //由DataTable直接生成CSV
        public static void NPOI_export_Datatable2CSV(System.Data.DataTable dt, string strFileName)
        {
            int maxRow = dt.Rows.Count;
            int maxCol = dt.Columns.Count;
            Encoding utf8_Bom = new UTF8Encoding(true);

            using (StreamWriter sw = new StreamWriter(strFileName, false, utf8_Bom))
            {
                string line = "";
                for (int i = 0; i < maxCol; i++)
                {
                    line = line + dt.Columns[i].ColumnName + ",";
                }
                sw.WriteLine(line);

                
                for (int i = 0; i < maxRow; i++)
                {
                    line = "";
                    for (int j = 0; j < maxCol; j++)
                    {
                        line = line + dt.Rows[i][j].ToString() + ",";
                    }
                    sw.WriteLine(line);
                }
            }



        }


        //******由DataTable直接生成标准模板EXCEL，标准化的，都按照string来
        public static void NPOI_export_Datatable2EXCEL(System.Data.DataTable dt, string strFileName)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(dt.TableName);
            int maxRow = dt.Rows.Count;
            int maxCol = dt.Columns.Count;

            ICellStyle headerStyle = workbook.CreateCellStyle();
            ICellStyle doubleStyle = workbook.CreateCellStyle();
            ICellStyle stringStyle = workbook.CreateCellStyle();
            ICellStyle dateStyle = workbook.CreateCellStyle();

            //表头样式
            IFont hfont = workbook.CreateFont();
            hfont.FontName = "黑体";
            hfont.FontHeightInPoints = 12;
            hfont.IsBold = true;
            headerStyle.SetFont(hfont);
            headerStyle.FillBackgroundColor = IndexedColors.Yellow.Index;//背景色
            headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;//前景色
            headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;//填充方式

            //内容样式
            IDataFormat dataformat = workbook.CreateDataFormat();
            IFont sfont = workbook.CreateFont();
            sfont.FontName = "等线";
            doubleStyle.DataFormat = dataformat.GetFormat("0.000");
            dateStyle.DataFormat = dataformat.GetFormat("yyyy/MM/dd");
            doubleStyle.SetFont(sfont);
            stringStyle.SetFont(sfont);
            dateStyle.SetFont(sfont);

            //创建表头
            //IRow sheetRow1 = sheet.CreateRow(0);
            //ICell cell1 = sheetRow1.CreateCell(0);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("2017");
            //cell1 = sheetRow1.CreateCell(1);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("Q4");

            IRow sheetRow1 = sheet.CreateRow(0);
            for (int i = 0; i < maxCol; i++)
            {
                ICell cell1 = sheetRow1.CreateCell(i);
                cell1.SetCellType(CellType.String);
                cell1.SetCellValue(dt.Columns[i].ColumnName);
                cell1.CellStyle = headerStyle;
                sheet.AutoSizeColumn(i);
            }

            //IRow sheetRow2 = sheet.CreateRow(1);
            //ICell cell2 = sheetRow2.CreateCell(0);
            //cell2.SetCellValue("增加一行说明");

            for (int i = 0; i < maxRow; i++)
            {
                IRow row = sheet.CreateRow(i + 1);
                for (int j = 0; j < maxCol; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(dt.Rows[i][j].ToString());
                    cell.CellStyle = stringStyle;
                }
            }
            sheet.CreateFreezePane(0, 1, 0, 1);

            workbook.Write(new FileStream(strFileName, FileMode.Create, FileAccess.Write));
        }


        //由DataTable直接生成标准模板EXCEL，C3D工程量清单
        public static void NPOI_export_QTODatatable2EXCEL(System.Data.DataTable dt, string strFileName)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(dt.TableName);
            int maxRow = dt.Rows.Count;
            int maxCol = dt.Columns.Count;

            ICellStyle headerStyle = workbook.CreateCellStyle();
            ICellStyle doubleStyle = workbook.CreateCellStyle();
            ICellStyle stringStyle = workbook.CreateCellStyle();
            ICellStyle dateStyle = workbook.CreateCellStyle();

            //表头样式
            IFont hfont = workbook.CreateFont();
            hfont.FontName = "黑体";
            hfont.FontHeightInPoints = 12;
            hfont.IsBold = true;
            headerStyle.SetFont(hfont);
            headerStyle.FillBackgroundColor = IndexedColors.Yellow.Index;//背景色
            headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;//前景色
            headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;//填充方式

            //内容样式
            IDataFormat dataformat = workbook.CreateDataFormat();
            IFont sfont = workbook.CreateFont();
            sfont.FontName = "等线";
            doubleStyle.DataFormat = dataformat.GetFormat("0.000");
            dateStyle.DataFormat = dataformat.GetFormat("yyyy/MM/dd");
            doubleStyle.SetFont(sfont);
            stringStyle.SetFont(sfont);
            dateStyle.SetFont(sfont);

            //创建表头
            //IRow sheetRow1 = sheet.CreateRow(0);
            //ICell cell1 = sheetRow1.CreateCell(0);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("2017");
            //cell1 = sheetRow1.CreateCell(1);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("Q4");

            IRow sheetRow1 = sheet.CreateRow(0);
            for (int i = 0; i < maxCol; i++)
            {
                ICell cell1 = sheetRow1.CreateCell(i);
                cell1.SetCellType(CellType.String);
                cell1.SetCellValue(dt.Columns[i].ColumnName);
                cell1.CellStyle = headerStyle;
                sheet.AutoSizeColumn(i);
            }

            IRow sheetRow2 = sheet.CreateRow(1);
            ICell cell2 = sheetRow2.CreateCell(0);
            cell2.SetCellValue("由于C3D限制了工程量导出，本表仅方便用户进行快速提取查看，请注意校核！ 建议使用分析→体积报告功能 转EXCEL");

            for (int i = 0; i < maxRow; i++)
            {
                IRow row = sheet.CreateRow(i + 2);
                for (int j = 0; j < maxCol; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(double.Parse(dt.Rows[i][j].ToString()));
                    cell.CellStyle = doubleStyle;
                }
            }
            sheet.CreateFreezePane(0, 1, 0, 1);

            workbook.Write(new FileStream(strFileName, FileMode.Create, FileAccess.Write));
        }

        //由DataSet直接生成标准模板EXCEL-桩号横向
        public static void NPOI_export_DataSet2EXCEL_hori(DataSet ds, string strFileName)
        {
            int ndt = ds.Tables.Count;
            if (ndt == 0) return;

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(ds.DataSetName);

            ICellStyle headerStyle = workbook.CreateCellStyle();
            ICellStyle doubleStyle = workbook.CreateCellStyle();
            ICellStyle stringStyle = workbook.CreateCellStyle();
            ICellStyle dateStyle = workbook.CreateCellStyle();

            //表头样式
            IFont hfont = workbook.CreateFont();
            hfont.FontName = "宋体";
            hfont.FontHeightInPoints = 12;
            hfont.IsBold = false;
            headerStyle.SetFont(hfont);
            headerStyle.FillBackgroundColor = IndexedColors.Yellow.Index;//背景色
            headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;//前景色
            headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;//填充方式

            //内容样式
            IDataFormat dataformat = workbook.CreateDataFormat();
            IFont sfont = workbook.CreateFont();
            sfont.FontName = "等线";
            doubleStyle.DataFormat = dataformat.GetFormat("0.000");
            dateStyle.DataFormat = dataformat.GetFormat("yyyy/MM/dd");
            doubleStyle.SetFont(sfont);
            stringStyle.SetFont(sfont);
            dateStyle.SetFont(sfont);

            //创建表头0，项目信息
            IRow sheetRow0 = sheet.CreateRow(0);
            ICell cell0 = sheetRow0.CreateCell(0);
            cell0.SetCellType(CellType.String);
            cell0.SetCellValue(ds.DataSetName);

            //创建核心表
            IRow sheetRow1;
            ICell cell1;

            //1-创建表头-桩号
            sheetRow1 = sheet.CreateRow(0);
            cell1 = sheetRow1.CreateCell(0);
            cell1.SetCellValue("项目");

            //1-桩号横列模式
            for (int i = 0; i < ndt; i++)
            {
                cell1 = sheetRow1.CreateCell(i+1);
                cell1.SetCellValue(ds.Tables[i].TableName.ToString());
            }

            //2-创建-表身-断面量
            int QTOmatItems = ds.Tables[0].Rows.Count;
            int newRow = 0;
            for (int i = 0; i < QTOmatItems; i++)
            {
                newRow = newRow + 1;
                sheetRow1 = sheet.CreateRow(newRow);
                cell1 = sheetRow1.CreateCell(0);
                cell1.SetCellValue(ds.Tables[0].Columns[1].ColumnName + "-"+ ds.Tables[0].Rows[i][0].ToString());
                for (int j = 0; j < ndt; j++)
                {
                    cell1 = sheetRow1.CreateCell(j + 1);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][1].ToString()));
                }
            }

            //2-创建-表身-断面增量
            newRow = newRow + 1;
            sheetRow1 = sheet.CreateRow(newRow);
            for (int i = 0; i < QTOmatItems; i++)
            {
                newRow = newRow + 1;
                sheetRow1 = sheet.CreateRow(newRow);
                cell1 = sheetRow1.CreateCell(0);
                cell1.SetCellValue(ds.Tables[0].Columns[2].ColumnName + "-" + ds.Tables[0].Rows[i][0].ToString());
                for (int j = 0; j < ndt; j++)
                {
                    cell1 = sheetRow1.CreateCell(j + 1);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][2].ToString()));
                }
            }

            //2-创建-表身-断面当前总量
            newRow = newRow + 1;
            sheetRow1 = sheet.CreateRow(newRow);
            for (int i = 0; i < QTOmatItems; i++)
            {
                newRow = newRow + 1;
                sheetRow1 = sheet.CreateRow(newRow);
                cell1 = sheetRow1.CreateCell(0);
                cell1.SetCellValue(ds.Tables[0].Columns[3].ColumnName + "-" + ds.Tables[0].Rows[i][0].ToString());
                for (int j = 0; j < ndt; j++)
                {
                    cell1 = sheetRow1.CreateCell(j + 1);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][3].ToString()));
                }
            }


            sheet.CreateFreezePane(0, 1, 0, 1);
            workbook.Write(new FileStream(strFileName, FileMode.Create, FileAccess.Write));
        }

        //由DataSet直接生成标准模板EXCEL-桩号纵向
        public static void NPOI_export_DataSet2EXCEL_verti(DataSet ds, string strFileName)
        {
            int ndt = ds.Tables.Count;
            if (ndt == 0) return;

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(ds.DataSetName);

            ICellStyle headerStyle = workbook.CreateCellStyle();
            ICellStyle doubleStyle = workbook.CreateCellStyle();
            ICellStyle stringStyle = workbook.CreateCellStyle();
            ICellStyle dateStyle = workbook.CreateCellStyle();

            //表头样式
            IFont hfont = workbook.CreateFont();
            hfont.FontName = "宋体";
            hfont.FontHeightInPoints = 12;
            hfont.IsBold = false;
            headerStyle.SetFont(hfont);
            headerStyle.FillBackgroundColor = IndexedColors.Yellow.Index;//背景色
            headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;//前景色
            headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;//填充方式

            //内容样式
            IDataFormat dataformat = workbook.CreateDataFormat();
            IFont sfont = workbook.CreateFont();
            sfont.FontName = "等线";
            doubleStyle.DataFormat = dataformat.GetFormat("0.000");
            dateStyle.DataFormat = dataformat.GetFormat("yyyy/MM/dd");
            doubleStyle.SetFont(sfont);
            stringStyle.SetFont(sfont);
            dateStyle.SetFont(sfont);

            //创建表头0，项目信息
            IRow sheetRow0 = sheet.CreateRow(0);
            ICell cell0 = sheetRow0.CreateCell(0);
            cell0.SetCellType(CellType.String);
            cell0.SetCellValue(ds.DataSetName);

            //创建核心表
            IRow sheetRow1;
            ICell cell1;

            //1-创建表头-桩号
            sheetRow1 = sheet.CreateRow(0);
            cell1 = sheetRow1.CreateCell(0);
            cell1.SetCellValue("项目");

            //1-创建-表头-断面量
            int QTOmatItems = ds.Tables[0].Rows.Count;
            int newCol = 0;
            for (int i = 0; i < QTOmatItems; i++)
            {
                newCol = newCol + 1;
                cell1 = sheetRow1.CreateCell(newCol);
                cell1.SetCellValue(ds.Tables[0].Columns[1].ColumnName + "-" + ds.Tables[0].Rows[i][0].ToString());
            }

            newCol = newCol + 1;
            cell1 = sheetRow1.CreateCell(newCol);
            for (int i = 0; i < QTOmatItems; i++)
            {
                newCol = newCol + 1;
                cell1 = sheetRow1.CreateCell(newCol);
                cell1.SetCellValue(ds.Tables[0].Columns[2].ColumnName + "-" + ds.Tables[0].Rows[i][0].ToString());
            }

            newCol = newCol + 1;
            cell1 = sheetRow1.CreateCell(newCol);
            for (int i = 0; i < QTOmatItems; i++)
            {
                newCol = newCol + 1;
                cell1 = sheetRow1.CreateCell(newCol);
                cell1.SetCellValue(ds.Tables[0].Columns[3].ColumnName + "-" + ds.Tables[0].Rows[i][0].ToString());
            }


            //2-桩号横列模式
            //2-创建-表身-断面量
            int newRow = 0;
            
            for (int j = 0; j < ndt; j++)
            {
                newRow = newRow + 1;
                sheetRow1 = sheet.CreateRow(newRow);
                cell1 = sheetRow1.CreateCell(0);
                cell1.SetCellValue(ds.Tables[j].TableName);
                newCol = 0;
                for (int i = 0; i < QTOmatItems; i++)
                {
                    newCol = newCol + 1;
                    cell1 = sheetRow1.CreateCell(newCol);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][1].ToString()));
                }

                newCol = newCol + 1;
                for (int i = 0; i < QTOmatItems; i++)
                {
                    newCol = newCol + 1;
                    cell1 = sheetRow1.CreateCell(newCol);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][2].ToString()));
                }

                newCol = newCol + 1;
                for (int i = 0; i < QTOmatItems; i++)
                {
                    newCol = newCol + 1;
                    cell1 = sheetRow1.CreateCell(newCol);
                    cell1.SetCellValue(double.Parse(ds.Tables[j].Rows[i][3].ToString()));
                }
            }


            sheet.CreateFreezePane(0, 1, 0, 1);
            workbook.Write(new FileStream(strFileName, FileMode.Create, FileAccess.Write));
        }


        //导出材质列表（按断面，多个）
        public static void export_Materials_CSV(string BIMSectionPath, QTOMaterialList oMatlist)
        {
            using (StreamWriter sw = new StreamWriter(BIMSectionPath + "\\材质.csv", false, System.Text.Encoding.Default))
            {
                sw.WriteLine("项目" + "," + "材质");
                foreach (QTOMaterial matListItem in oMatlist)//所有的shape都应该有不同的名称，材质与之对应才行
                    sw.WriteLine(matListItem.Name + "," + cadHandler.materialByName(matListItem.Name));
            }
        }//export_Materials_CSV

        //导出材质列表（按构件，单个）
        public static void export_Material_CSV(string sectionPath, string matName, QTOMaterialList oMatlist)
        {
            using (StreamWriter sw = new StreamWriter(sectionPath + "\\材质.csv", false, System.Text.Encoding.Default))
            {
                sw.WriteLine("项目" + "," + "材质");
                sw.WriteLine(matName + "," + cadHandler.materialByName(matName));
            }
        }//export_Material_CSV


        //导出边界列表
        public static void export_Boundary_Bln(List<shiwBoundary> oneSetBoundary, string fileName)
        {
            using (StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.Default))
            {
                foreach (shiwBoundary bound in oneSetBoundary)
                {
                    sw.WriteLine(bound.pt2ds.Count + "," + (bound.Type == Autodesk.Civil.SurfaceBoundaryType.Outer ? 0 : 1));
                    foreach (Point2d pt in bound.pt2ds)
                    {
                        sw.WriteLine(pt.X + "," + pt.Y);
                    }
                }
                
            }
        }//export_Material_CSV


        //读取多段线列表
        public static Point2dCollection NPOI_Csv2Polyline(string path)
        {
            Point2dCollection pppts = new Point2dCollection();
            //创建一个文件流
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
            StreamReader sw = new StreamReader(fs, System.Text.Encoding.Default);

            //读取数据
            while (!sw.EndOfStream)
            {
                string str = sw.ReadLine();//读取一行
                if (str == null ||string.IsNullOrWhiteSpace(str)) continue;//读完了就跳出循环

                string[] eachLine = str.Split(new char[3]{',',' ',';'}, StringSplitOptions.RemoveEmptyEntries);
                double x = Convert.ToDouble(eachLine[0]);//x值
                double y = Convert.ToDouble(eachLine[1]);//y值
                //double z = Convert.ToDouble(eachLine[2]);//z值

                pppts.Add(new Point2d(x,y));
            }
            sw.Close();
            fs.Close();

            return pppts;
        }//NPOI_Excel2DataTable_ConstructPlan



        //导出路线信息（按点）
        public static bool export_AlignmentInfo_Point_CSV(Alignment oAlignment, 
                                                          double InSta1, double InSta2, 
                                                          double dx, double dy, string fileName)
        {
            //1、获取当前轴线，少于1条的退出
            if (oAlignment == null)
                return false;

            //2、获取几何点，少于1个点说明轴线内为空，
            List<double> geoP = new List<double>();
            Station[] oAlignmentStations;

            oAlignmentStations = oAlignment.GetStationSet(StationTypes.GeometryPoint);
            for (int i = 0; i < oAlignmentStations.Count(); i++)
            {
                geoP.Add(oAlignmentStations[i].RawStation);
            }

            if (oAlignmentStations.Count() < 1)
            {
                DialogResult result = MessageBox.Show(oAlignment.Name + "轴线内没有几何元素！\n请重新设置!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            //3 桩号大小比较
            double InStation1 = InSta1;
            double InStation2 = InSta2;

            if (InStation2 < InStation1)
            {
                //MessageBoxResult = MessageBox.Show("起点桩号应小于终点桩号" + vbLf + "请重新设置!", "AutoCAD Civil3D 2016", MessageBoxButton.OK, MessageBoxImage.Warning)
                return false;
            }

            //4、输出结果（核心） 判断桩号范围
            AlignmentCurve iAlgEntity;
            int si = 0;
            int sj = 0;

            for (int i = 0; i < oAlignment.Entities.Count; i++)
            {
                iAlgEntity = oAlignment.Entities[i] as AlignmentCurve;
                if (iAlgEntity.StartStation < InStation1 && InStation1 < iAlgEntity.EndStation)
                {
                    si = i;
                }
                if (iAlgEntity.StartStation < InStation2 && InStation2 < iAlgEntity.EndStation)
                {
                    sj = i;
                }
                if (Math.Abs(iAlgEntity.StartStation - InStation1) < 0.001) //谨防出现端点的情况，起点只能是0~n-2
                {
                    si = i;
                }
                if (Math.Abs(iAlgEntity.EndStation - InStation2) < 0.001) //谨防出现端点的情况，终点只能是1~n-1
                {
                    sj = i;
                }
            }

            //string fileName = "\\" + "轴线.csv";
            StreamWriter Sw;
            Sw = new StreamWriter(fileName, false, System.Text.Encoding.Default);

            for (int i = si; i <= sj; i++) //一个个判断，是Arc直接输出三点，是Line则继续往下挖直到Arc为止
            {
                List<double> out_stations = new List<double>();
                double[] effectiveStations = new double[2];

                AlignmentCurve oCurve = oAlignment.Entities[i] as AlignmentCurve;
                effectiveStations = ReturnSegmentStations(oCurve.StartStation, oCurve.EndStation, InStation1, InStation2);

                if (oCurve.EntityType == AlignmentEntityType.Line)
                {
                    //m_Editor.WriteMessage(vbLf + "进入Line首循环:i=" + i.ToString + "，类型:" + oCurve.EntityType.ToString + "，☆先记录两个点下来")
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add(effectiveStations[1]);
                    while (i < sj)
                    {
                        if (oAlignment.Entities[i + 1].EntityType == AlignmentEntityType.Line)
                        {
                            //m_Editor.WriteMessage(vbLf + "进入Line循环:i=" + i.ToString + "，类型:" + oAlignment.Entities.Item(i).EntityType.ToString + "，☆接上一条直线，i+1")
                            oCurve = oAlignment.Entities[i + 1] as AlignmentCurve;
                            effectiveStations = ReturnSegmentStations(oCurve.StartStation, oCurve.EndStation, InStation1, InStation2);
                            out_stations.Add(effectiveStations[1]);
                            i = i + 1;
                        }
                        else
                            break;
                    }
                }
                else if (oCurve.EntityType == AlignmentEntityType.Arc)
                {
                    //m_Editor.WriteMessage(vbLf + "进入Arc循环:i=" + i.ToString + "，类型:" + oAlignment.Entities.Item(i).EntityType.ToString)
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add(effectiveStations[1]);
                }
                else if (oCurve.EntityType == AlignmentEntityType.Spiral)
                {
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.1);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.2);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.3);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.4);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.6);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.7);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.8);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.9);
                    out_stations.Add(effectiveStations[1]);
                }
                else
                {
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.1);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.2);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.3);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.4);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.6);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.7);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.8);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.9);
                    out_stations.Add(effectiveStations[1]);
                }

                List<int> hash = new List<int>();

                for (int j = 0; j < out_stations.Count - 1; j++)
                {    //删除重复单元
                    if (out_stations.Count < 2) break;
                    if (Math.Abs(out_stations[j] - out_stations[j + 1]) < 0.001)
                        hash.Add(j);
                }

                for (int m = hash.Count - 1; m >= 0; m--)
                {
                    out_stations.RemoveAt(hash[m]);
                    if (out_stations.Count < 2) break;//少于两个点不用输出了，说明是重复的点，不是线
                }

                //输出结果
                double InOffset = 0.0;
                double outX = 0.0;
                double outY = 0.0;


                for (int k = 0; k < out_stations.Count - 1; k++)
                {
                    oAlignment.PointLocation(out_stations[k], InOffset, ref outX, ref outY);
                    Sw.WriteLine(out_stations[k].ToString() + "," + (outX-dx).ToString() + "," + (outY-dy).ToString());
                }
                if (i == sj)
                {
                    oAlignment.PointLocation(out_stations[out_stations.Count - 1], InOffset, ref outX, ref outY);
                    Sw.WriteLine(out_stations[out_stations.Count - 1].ToString() + "," + (outX - dx).ToString() + "," + (outY - dy).ToString());
                }
            }

            Sw.Close();
            return true;
        }

        //导出路线信息（按类型）
        public static bool export_AlignmentInfo_Type_CSV(Alignment oAlignment, 
                                                        double InSta1, double InSta2,
                                                        double dx,double dy, string fileName)
        {
            //1、获取当前轴线，少于1条的退出
            if (oAlignment == null)
                return false;

            //2、获取几何点，少于1个点说明轴线内为空，
            List<double> geoP = new List<double>();
            Station[] oAlignmentStations;

            oAlignmentStations = oAlignment.GetStationSet(StationTypes.GeometryPoint);
            for (int i = 0; i < oAlignmentStations.Count(); i++)
            {
                geoP.Add(oAlignmentStations[i].RawStation);
            }

            if (oAlignmentStations.Count() < 1)
            {
                DialogResult result = MessageBox.Show(oAlignment.Name + "轴线内没有几何元素！\n请重新设置!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            //3 桩号大小比较
            double InStation1 = InSta1;
            double InStation2 = InSta2;

            if (InStation2 < InStation1)
            {
                //MessageBoxResult = MessageBox.Show("起点桩号应小于终点桩号" + vbLf + "请重新设置!", "AutoCAD Civil3D 2016", MessageBoxButton.OK, MessageBoxImage.Warning)
                return false;
            }

            //4、输出结果（核心） 判断桩号范围
            AlignmentCurve iAlgEntity;
            int si = 0;
            int sj = 0;

            for (int i = 0; i < oAlignment.Entities.Count; i++)
            {
                iAlgEntity = oAlignment.Entities[i] as AlignmentCurve;
                if (iAlgEntity.StartStation < InStation1 && InStation1 < iAlgEntity.EndStation)
                {
                    si = i;
                }
                if (iAlgEntity.StartStation < InStation2 && InStation2 < iAlgEntity.EndStation)
                {
                    sj = i;
                }
                if (Math.Abs(iAlgEntity.StartStation - InStation1) < 0.001) //谨防出现端点的情况，起点只能是0~n-2
                {
                    si = i;
                }
                if (Math.Abs(iAlgEntity.EndStation - InStation2) < 0.001) //谨防出现端点的情况，终点只能是1~n-1
                {
                    sj = i;
                }
            }

            //string fileName = "\\" + "轴线.csv";
            StreamWriter Sw;
            Sw = new StreamWriter(fileName, false, System.Text.Encoding.Default);

            for (int i = si; i <= sj; i++) //一个个判断，是Arc直接输出三点，是Line则继续往下挖直到Arc为止
            {
                List<double> out_stations = new List<double>();
                double[] effectiveStations = new double[2];

                AlignmentCurve oCurve = oAlignment.Entities[i] as AlignmentCurve;
                effectiveStations = ReturnSegmentStations(oCurve.StartStation, oCurve.EndStation, InStation1, InStation2);

                if (oCurve.EntityType == AlignmentEntityType.Line)
                {
                    //m_Editor.WriteMessage(vbLf + "进入Line首循环:i=" + i.ToString + "，类型:" + oCurve.EntityType.ToString + "，☆先记录两个点下来")
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add(effectiveStations[1]);
                    while (i < sj)
                    {
                        if (oAlignment.Entities[i + 1].EntityType == AlignmentEntityType.Line)
                        {
                            //m_Editor.WriteMessage(vbLf + "进入Line循环:i=" + i.ToString + "，类型:" + oAlignment.Entities.Item(i).EntityType.ToString + "，☆接上一条直线，i+1")
                            oCurve = oAlignment.Entities[i + 1] as AlignmentCurve;
                            effectiveStations = ReturnSegmentStations(oCurve.StartStation, oCurve.EndStation, InStation1, InStation2);
                            out_stations.Add(effectiveStations[1]);
                            i = i + 1;
                        }
                        else
                            break;

                    }
                }
                else if (oCurve.EntityType == AlignmentEntityType.Arc)
                {
                    //m_Editor.WriteMessage(vbLf + "进入Arc循环:i=" + i.ToString + "，类型:" + oAlignment.Entities.Item(i).EntityType.ToString)
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add(effectiveStations[1]);
                }
                else if (oCurve.EntityType == AlignmentEntityType.Spiral)
                {
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.1);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.2);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.3);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.4);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.6);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.7);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.8);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.9);
                    out_stations.Add(effectiveStations[1]);
                }
                else
                {
                    out_stations.Add(effectiveStations[0]);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.1);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.2);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.3);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.4);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.5);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.6);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.7);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.8);
                    out_stations.Add((effectiveStations[0] + effectiveStations[1]) * 0.9);
                    out_stations.Add(effectiveStations[1]);
                }

                List<int> hash = new List<int>();

                for (int j = 0; j < out_stations.Count - 1; j++)
                {    //删除重复单元
                    if (out_stations.Count < 2) break;
                    if (Math.Abs(out_stations[j] - out_stations[j + 1]) < 0.001)
                        hash.Add(j);
                }

                for (int m = hash.Count - 1; m >= 0; m--)
                {
                    out_stations.RemoveAt(hash[m]);
                    if (out_stations.Count < 2) break;//少于两个点不用输出了，说明是重复的点，不是线
                }

                //输出结果
                double InOffset = 0.0;
                double outX = 0.0;
                double outY = 0.0;

                Sw.WriteLine("类型<点数>:," + oCurve.EntityType.ToString() + "," + out_stations.Count.ToString());
                for (int k = 0; k < out_stations.Count; k++)
                {
                    oAlignment.PointLocation(out_stations[k], InOffset, ref outX, ref outY);
                    Sw.WriteLine("桩号<XY坐标>:," + out_stations[k].ToString() + "," + (outX-dx).ToString() + "," + (outY - dy).ToString());
                }
            }

            Sw.WriteLine("逐桩模式," + "BIM切片");
            Sw.Close();
            return true;
        }

        //导出路线信息（按类型）
        public static bool export_AlignmentInfo_Type2_CSV(Alignment oAlignment,
                                                        double InSta1, double InSta2, double interval,
                                                        double dx, double dy, string fileName)
        {
            //1、获取当前轴线，少于1条的退出
            if (oAlignment == null)
                return false;

            //2、获取几何点，少于1个点说明轴线内为空，
            List<double> geoP = new List<double>();
            Station[] oAlignmentStations;

            oAlignmentStations = oAlignment.GetStationSet(StationTypes.Major, interval);
            for (int i = 0; i < oAlignmentStations.Count(); i++)
            {
                geoP.Add(oAlignmentStations[i].RawStation);
            }

            if (geoP.Count() < 1)
            {
                DialogResult result = MessageBox.Show(oAlignment.Name + "轴线内没有几何元素！\n请重新设置!", "Warning",
                                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            //3 用户要求的桩号大小比较
            double InStation1 = InSta1;
            double InStation2 = InSta2;

            if (InStation2 < InStation1)
            {
                //MessageBoxResult = MessageBox.Show("起点桩号应小于终点桩号" + vbLf + "请重新设置!", "AutoCAD Civil3D 2016", MessageBoxButton.OK, MessageBoxImage.Warning)
                return false;
            }

            //string fileName = "\\" + "轴线.csv";
            StreamWriter Sw;
            Sw = new StreamWriter(fileName, false, System.Text.Encoding.Default);
            double InOffset = 0.0;
            double outX = 0.0;
            double outY = 0.0;

            foreach (double sta in geoP)
            {
                if (sta >= InSta1 && sta <= InSta2)
                {
                    oAlignment.PointLocation(sta, InOffset, ref outX, ref outY);
                    Sw.WriteLine("桩号<XY坐标>:," + sta.ToString() + "," + (outX - dx).ToString() + "," + (outY - dy).ToString());
                }
            }

            Sw.Close();
            return true;
        }
        private static double[] ReturnSegmentStations(double StartSta, double EndSta, double InSta1, double InSta2)
        {
            //根据首尾点，返回本段实际的点
            double[] results = new double[2];

            if (InSta1 <= StartSta && InSta2 >= EndSta)  //基本款，线段在起始中间
            {
                results[0] = StartSta;
                results[1] = EndSta;
            }

            else if (StartSta <= InSta1 && InSta2 <= EndSta)  //只有在同一段上才会出现
            {
                results[0] = InSta1;
                results[1] = InSta2;
            }
            else if (InSta1 <= StartSta && InSta2 <= EndSta && InSta2 > StartSta)  //startStation和Station2
            {
                results[0] = StartSta;
                results[1] = InSta2;
            }
            else if (InSta2 >= EndSta && InSta1 <= EndSta && InSta1 > StartSta)  //Station1和EndStation
            {
                results[0] = InSta1;
                results[1] = EndSta;
            }
            else if (InSta1 <= StartSta && InSta2 <= StartSta)  //都小于start，其实不存在，只有右边点跟start相等时才存在
            {
                results[0] = InSta2;
                results[1] = InSta2;
            }
            else if (InSta1 >= EndSta && InSta2 >= EndSta)  //都大于start，其实不存在，只有左边点跟end相等时才存在

            {
                results[0] = InSta1;
                results[1] = InSta1;
            }
            //m_Editor.WriteMessage(vbLf + "比较结果:" + ccase.ToString + "," + results(0).ToString + "," + results(1).ToString)
            return results;
        }


        // 对指定区域增加下拉列表
        public static ISheet setXSSFValidation(ISheet sheet, string[] textlist, int firstRow, int endRow, int firstCol, int endCol)
        {
            XSSFDataValidationHelper helper = new XSSFDataValidationHelper((XSSFSheet)sheet);
            // 加载下拉列表内容
            IDataValidationConstraint constraint = helper.CreateExplicitListConstraint(textlist);
            // 设置数据有效性加载在哪个单元格上,四个参数分别是：起始行、终止行、起始列、终止列
            CellRangeAddressList regions = new CellRangeAddressList(firstRow, endRow, firstCol, endCol);
            // 数据有效性对象
            IDataValidation data_validation_list = helper.CreateValidation(constraint, regions);
            sheet.AddValidationData(data_validation_list);
            return sheet;
        }//setXSSFValidation

        //导出施工进度 标准模板EXCEL
        public static void NPOI_export_CPlan(List<string> ds, string strFileName)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("施工进度");
            int maxRow = 500;

            ICellStyle headerStyle = workbook.CreateCellStyle();
            ICellStyle doubleStyle = workbook.CreateCellStyle();
            ICellStyle stringStyle = workbook.CreateCellStyle();
            ICellStyle dateStyle = workbook.CreateCellStyle();

            //表头样式
            IFont hfont = workbook.CreateFont();
            hfont.FontName = "黑体";
            hfont.FontHeightInPoints = 12;
            hfont.IsBold = true;
            headerStyle.SetFont(hfont);
            headerStyle.FillBackgroundColor = IndexedColors.Yellow.Index;//背景色
            headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;//前景色
            headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;//填充方式

            //内容样式
            IDataFormat dataformat = workbook.CreateDataFormat();
            IFont sfont = workbook.CreateFont();
            sfont.FontName = "等线";
            doubleStyle.DataFormat = dataformat.GetFormat("0.00");
            dateStyle.DataFormat = dataformat.GetFormat("yyyy/MM/dd");
            doubleStyle.SetFont(sfont);
            stringStyle.SetFont(sfont);
            dateStyle.SetFont(sfont);

            //创建表头
            //IRow sheetRow1 = sheet.CreateRow(0);
            //ICell cell1 = sheetRow1.CreateCell(0);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("2017");
            //cell1 = sheetRow1.CreateCell(1);
            //cell1.SetCellType(CellType.String);
            //cell1.SetCellValue("Q4");

            IRow sheetRow2 = sheet.CreateRow(0);
            string[] header = {
                "施工任务",
                "起点桩号",
                "终点桩号",
                "起始日期",
                "终止日期",
                "颗粒度",
            };
            for (int i = 0; i < 6; i++)
            {
                ICell cell2 = sheetRow2.CreateCell(i);
                cell2.SetCellType(CellType.String);
                cell2.SetCellValue(header[i]);
                cell2.CellStyle = headerStyle;
            }
            sheet.SetColumnWidth(0, 30 * 256);
            sheet.SetColumnWidth(1, 10 * 256);
            sheet.SetColumnWidth(2, 10 * 256);
            sheet.SetColumnWidth(3, 12 * 256);
            sheet.SetColumnWidth(4, 12 * 256);
            sheet.SetColumnWidth(5, 8 * 256);

            string[] textlist = { "日", "周", "月" };
            sheet = setXSSFValidation(sheet, textlist, 1, maxRow, 5, 5);// 第一列的前501行都设置为选择列表形式

            for (int i = 0; i < maxRow; i++)
            {
                int cur_row = i + 1;
                IRow row = sheet.CreateRow(cur_row);

                ICell cell = row.CreateCell(0);//施工任务
                if (i < ds.Count)
                    cell.SetCellValue(ds[i]);
                else
                    cell.SetCellValue("");
                cell.CellStyle = stringStyle;

                cell = row.CreateCell(1);//起点桩号              
                if (i < ds.Count)
                    cell.SetCellValue(0.0);
                cell.CellStyle = doubleStyle;

                cell = row.CreateCell(2);//终点桩号
                if (i < ds.Count)
                    cell.SetCellValue(0.0);
                cell.CellStyle = doubleStyle;

                cell = row.CreateCell(3);//起始日期
                if (i < ds.Count)
                    cell.SetCellValue(new DateTime(2017, 01, 01));
                cell.CellStyle = dateStyle;

                cell = row.CreateCell(4);//终止日期
                if (i < ds.Count)
                    cell.SetCellValue(new DateTime(2018, 01, 01));
                cell.CellStyle = dateStyle;

                cell = row.CreateCell(5);//颗粒度
                if (i < ds.Count)
                    cell.SetCellValue("日");
                cell.CellStyle = stringStyle;
            }
            sheet.CreateFreezePane(0, 1, 0, 1);

            workbook.Write(new FileStream(strFileName, FileMode.Create, FileAccess.Write));
        }



        //读取港航所CFD结果
        public static Point3dCollection read_CFD_XYZData(string path)
        {
            //创建一个文件流
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
            StreamReader sw = new StreamReader(fs, System.Text.Encoding.Default);
            Point3dCollection pd = new Point3dCollection();

            //读取数据
            while (sw.Peek() >= 0) //判断文件是否读完
            {
                string str = sw.ReadLine();//读取一行
                if (str == null) continue;
                str = str.Trim();

                string[] eachLine = Regex.Split(str, "\\s+", RegexOptions.IgnoreCase);

                double x = 0.0;
                double y = 0.0;
                double u = 0.0;
                double v = 0.0;

                if (eachLine.Length == 6)
                {
                    //string i = eachLine[0];//i值
                    //string j = eachLine[1];//j值
                    x = Convert.ToDouble(eachLine[2]);//x值
                    y = Convert.ToDouble(eachLine[3]);//y值
                    u = Convert.ToDouble(eachLine[4]);//u值
                    v = Convert.ToDouble(eachLine[5]);//v值
                }
                else if (eachLine.Length == 4)
                {
                    x = Convert.ToDouble(eachLine[0]);//x值
                    y = Convert.ToDouble(eachLine[1]);//y值
                    u = Convert.ToDouble(eachLine[2]);//u值
                    v = Convert.ToDouble(eachLine[3]);//v值
                }


                pd.Add(new Point3d(x, y, u));
            }

            sw.Close();
            fs.Close();

            return pd;
        }//read_CFD_XYZData

        public static List<shiwCFDPt> read_CFD_Euler_Data(string path)
        {
            TextReader reader1 = File.OpenText(path);
            string currentLine1;
            List<shiwCFDPt> rst = new List<shiwCFDPt>();

            while ((currentLine1 = reader1.ReadLine()) != null)
            {
                string[] mm = Regex.Split(currentLine1.Trim(), "\\s+", RegexOptions.IgnoreCase);//以空格分割
                if(mm.Length == 6)
                    rst.Add(new shiwCFDPt(double.Parse(mm[2]), double.Parse(mm[3]), double.Parse(mm[4]), double.Parse(mm[5]), int.Parse(mm[0]), int.Parse(mm[1])));
                else
                    rst.Add(new shiwCFDPt(double.Parse(mm[0]), double.Parse(mm[1]), double.Parse(mm[2]), double.Parse(mm[3]), 0, 0));
            }
            reader1.Close();

            return rst;
        }

        public static List<shiwCFDPt> read_CFD_Lagrange_Data(string path)
        {
            //TextReader reader1 = File.OpenText(path);
            //string currentLine1;
            List<shiwCFDPt> rst = new List<shiwCFDPt>();

            using (StreamReader sr = new StreamReader(path, System.Text.Encoding.Default))
            {
                while (!sr.EndOfStream)
                {
                    string str = sr.ReadLine();//读取一行
                    if (str == null || string.IsNullOrWhiteSpace(str)) continue;//读完了就跳出循环

                    string[] eachLine = str.Split(new char[3] { ',', ' ', ';' });
                    double x = Convert.ToDouble(eachLine[0]);//x值
                    double y = Convert.ToDouble(eachLine[1]);//y值
                    double u = Convert.ToDouble(eachLine[2]);//u值
                    double v = Convert.ToDouble(eachLine[3]);//v值
                    int i = Convert.ToInt32(eachLine[4]);//i值

                    rst.Add(new shiwCFDPt(x, y, u, v, i, i));
                }
            }
            //sr.Close();

            //while ((currentLine1 = reader1.ReadLine()) != null)
            //{
            //    string[] mm = Regex.Split(currentLine1, "\\s+", RegexOptions.IgnoreCase);//以空格分割
            //    rst.Add(new shiwCFDPt(double.Parse(mm[3]), double.Parse(mm[4]), double.Parse(mm[5]), double.Parse(mm[6]), int.Parse(mm[1]), int.Parse(mm[2])));
            //}

            return rst;
        }


        //输出CFD的xyz坐标
        public static void exportXYZ_txt(string filename, Point3dCollection p3d)
        {
            StreamWriter sw = new StreamWriter(filename, false, System.Text.Encoding.Default); //false是覆盖，true是续写

            foreach (Point3d pt in p3d)
            {
                sw.WriteLine(pt.X.ToString() + "," + pt.X.ToString() + "," + pt.Z.ToString());
            }
            sw.Flush();
            sw.Close();
        }

        public static void exportXYZ_txt(string filename, List<shiwCFDPt> p3d, bool addToCurrentFile, int startNo)
        {

            using (StreamWriter sw = new StreamWriter(filename, addToCurrentFile, System.Text.Encoding.Default))//false是覆盖，true是续写
            {
                int ipt = startNo;
                foreach (shiwCFDPt pt in p3d)
                {
                    sw.WriteLine(pt.X.ToString() + " " + pt.Y.ToString() + " " + pt.U.ToString() + " " + pt.V.ToString() + " " + ipt.ToString());
                    ipt++;
                }
                sw.Flush();
                sw.Close();
            }
        }

        public static void exportXYZ_Lagrange_txt(string filename, List<shiwCFDPt> p3d)
        {

            using (StreamWriter sw = new StreamWriter(filename, false, System.Text.Encoding.Default))//false是覆盖，true是续写
            {
                int ipt = 0;
                foreach (shiwCFDPt pt in p3d)
                {
                    sw.WriteLine(pt.X.ToString() + " " + pt.Y.ToString() + " " + pt.U.ToString() + " " + pt.V.ToString() + " " + pt.I.ToString());
                    ipt++;
                }
                sw.Flush();
                sw.Close();
            }




        }



        //读取lvl文件
        public static SurfaceAnalysisElevationData[] read_surfer_lvl(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            TextReader reader1 = File.OpenText(path);
            string currentLine1;

            //【1】获取总的行数
            int nLine = 0;
            List<double> eleList = new List<double>(); //高程数据

            while ((currentLine1 = reader1.ReadLine()) != null)
            {
                nLine = nLine + 1;

                if (nLine > 2)
                {
                    string[] mm = Regex.Split(currentLine1.Trim().Replace('"', ' '), "\\s+", RegexOptions.IgnoreCase);                  
                    double ele = double.Parse(mm[0]);
                    eleList.Add(ele);
                }
            }
            reader1.Close();



            //【2】重新读取有效数据
            int nEle = nLine - 2;
            if (nEle <= 0) return null;
             
            SurfaceAnalysisElevationData[] rst = new SurfaceAnalysisElevationData[nEle-1];


            reader1 = File.OpenText(path);
            currentLine1 = reader1.ReadLine();
            currentLine1 = reader1.ReadLine();
            for (int i = 0; i < nEle-1; i = i+1)
            {
                currentLine1 = reader1.ReadLine();

                MatchCollection ms = Regex.Matches(currentLine1, "\"([^\"]*)\"");
                string[] color = Regex.Split(ms[3].ToString(), "\\s+", RegexOptions.IgnoreCase);

                int R = int.Parse(color[0].Remove(0, 3));
                int G = int.Parse(color[1].Remove(0, 1));
                int B = int.Parse(color[2].Remove(0, 1));
                Color s = Color.FromRgb((byte)R, (byte)G, (byte)B);

                rst[i] = new SurfaceAnalysisElevationData(eleList[i], eleList[i+1], s);
            }
            reader1.Close();




            return rst;
        }



        //导出横断面图JPG-到指定路径（可能有多个路线，适用于用户多选）主要接口
        public static void export_SectionView_JPG(Autodesk.AutoCAD.ApplicationServices.Document doc,
                                                  cadDB.Database db,
                                                  Editor ed,
                                                  cadDB.ObjectId[] ids,
                                                  string sectionPicsPath)
        {
            if (ids == null) return;
            if (ids.Length == 0) return;

            System.IO.Directory.CreateDirectory(sectionPicsPath);

            //MDI分辨率，即当前子窗口的大小（单位pixel）
            //Point2d screenSize = (Point2d)Autodesk.AutoCAD.ApplicationServices.Application.GetSystemVariable("SCREENSIZE");
            //System.Drawing.Point upperLeft = new System.Drawing.Point(0, 0);
            //System.Drawing.Point lowerRight = new System.Drawing.Point((int)screenSize.X, (int)screenSize.Y);
            //Point3d upperLeftWorld = ed.PointToWorld(upperLeft, 0);
            //Point3d lowerRightWorld = ed.PointToWorld(lowerRight, 0);
            //ed.WriteMessage("\n worldPoint测试，screensize左上角" + upperLeft.ToString());
            //ed.WriteMessage("\n worldPoint测试，screensize右下角" + lowerRight.ToString());
            //ed.WriteMessage("\nMDI左上角点:" + doc.Window.DeviceIndependentLocation.ToString());
            //ed.WriteMessage("\nMDI大小:" + doc.Window.DeviceIndependentSize.ToString());

            //遍历每个横断面图
            int n = 0;
            using (cadDB.Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (cadDB.ObjectId id in ids)
                {
                    //获取当前横断面图的核心信息-section
                    SectionView iSectionView = commandHandler.GetWriteObject<SectionView>(db, id);
                    if (iSectionView == null) continue;

                    SectionOverrideCollection s = iSectionView.GraphOverrides;
                    //Extents3d extends = iSectionView.GeometricExtents;
                    Autodesk.Civil.DatabaseServices.Section sect = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Section>(db, s[0].SectionId);

                    //放大http://help.autodesk.com/view/ACD/2016/ENU/?guid=GUID-FAC1A5EB-2D9E-497B-8FD9-E11D2FF87B93
                    geomHandler.Draw_zoom(doc, db, iSectionView.Bounds.Value.MinPoint, iSectionView.Bounds.Value.MaxPoint);

                    //获取道路（模型）名称
                    string corridorName = "";
                    SampleLine sapl = commandHandler.GetWriteObject<SampleLine>(db, sect.SampleLineId);
                    SampleLineGroup sapg = commandHandler.GetWriteObject<SampleLineGroup>(db, sapl.GroupId);
                    int source_number_of_Corridor = 0;
                    foreach (SectionSource secSource in sapg.GetSectionSources())
                    {
                        if (secSource.SourceType == SectionSourceType.Corridor && secSource.IsSampled == true)
                        {
                            //TinSurface=0
                            //Grading=1
                            //Corridor= 2
                            //CorridorSurface=3
                            //PipeNetwork=4
                            //Material=5
                            //GridSurface=6
                            Corridor cord = commandHandler.GetWriteObject<Corridor>(db, secSource.SourceId);
                            corridorName = cord.Name;
                            source_number_of_Corridor = source_number_of_Corridor + 1;
                        }
                    }

                    double station = sect.Station;
                    if (source_number_of_Corridor > 1) ed.WriteMessage("\n横断面图-" + station.ToString("0+000.00") + "-不止一个corridor数据源，截图名称取第一个corridor");
                    if (string.IsNullOrEmpty(corridorName))
                        continue;
                    else
                        System.IO.Directory.CreateDirectory(sectionPicsPath + "\\" + corridorName.ToString());

                    //string fileName = sectionPicsPath + "\\"+ corridorName.ToString() + "#" + station.ToString("0+000.00") + ".jpg";
                    string fileName = sectionPicsPath + "\\" + corridorName.ToString() + "\\" + station.ToString("0+000.00") + ".jpg";

                    //按MDI窗口保存
                    if (geomHandler.captureCurrentMDI(doc, fileName))
                        n = n + 1;

                    //按局部位置保存
                    //if (saveSectionPics(iSectionView.Bounds.Value.MinPoint, iSectionView.Bounds.Value.MaxPoint, fileName))
                    //    n = n + 1;
                }
                tr.Commit();
            }

            if (n > 0)
            {
                ed.WriteMessage("\n共截取" + n.ToString() + "个横断面图");
                System.Diagnostics.Process.Start(sectionPicsPath);
            }
            else
            {
                ed.WriteMessage("\n未能截取任何图片！");
            }
        }
        
        //导出横断面图JPG-到指定路径（只有一条路线，适用于BIM切片.brf） 次要接口
        public static void export_SectionView_JPG(Autodesk.AutoCAD.ApplicationServices.Document doc,
                                                  cadDB.Database db,
                                                  Editor ed,
                                                  cadDB.ObjectIdCollection ids,
                                                  string BIMSectionPath)
        {
            if (ids == null) return;
            if (ids.Count == 0) return;

            string sectionPicsPath = BIMSectionPath + "\\" + "断面JPG";
            System.IO.Directory.CreateDirectory(sectionPicsPath);

            //遍历每个横断面图
            int n = 1;
            using (cadDB.Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (cadDB.ObjectId id in ids)
                {
                    //获取当前横断面图的核心信息-section
                    SectionView iSectionView = commandHandler.GetWriteObject<SectionView>(db, id);
                    if (iSectionView == null) continue;

                    SectionOverrideCollection s = iSectionView.GraphOverrides;
                    //Extents3d extends = iSectionView.GeometricExtents;
                    Autodesk.Civil.DatabaseServices.Section sect = commandHandler.GetOpenObject<Autodesk.Civil.DatabaseServices.Section>(db, s[0].SectionId);

                    //放大http://help.autodesk.com/view/ACD/2016/ENU/?guid=GUID-FAC1A5EB-2D9E-497B-8FD9-E11D2FF87B93
                    geomHandler.Draw_zoom(doc, db, iSectionView.Bounds.Value.MinPoint, iSectionView.Bounds.Value.MaxPoint);

                    //获取道路（模型）名称
                    string corridorName = "";
                    SampleLine sapl = commandHandler.GetWriteObject<SampleLine>(db, sect.SampleLineId);
                    SampleLineGroup sapg = commandHandler.GetWriteObject<SampleLineGroup>(db, sapl.GroupId);
                    int source_number_of_Corridor = 0;
                    foreach (SectionSource secSource in sapg.GetSectionSources())
                    {
                        if (secSource.SourceType == SectionSourceType.Corridor && secSource.IsSampled == true)
                        {
                            //TinSurface=0
                            //Grading=1
                            //Corridor= 2
                            //CorridorSurface=3
                            //PipeNetwork=4
                            //Material=5
                            //GridSurface=6
                            Corridor cord = commandHandler.GetWriteObject<Corridor>(db, secSource.SourceId);
                            corridorName = cord.Name;
                            source_number_of_Corridor = source_number_of_Corridor + 1;
                        }
                    }

                    double station = sect.Station;
                    //if (source_number_of_Corridor > 1) ed.WriteMessage("\n横断面图-" + station.ToString("0+000.00") + "-不止一个corridor数据源，截图名称取第一个corridor");
                    if (string.IsNullOrEmpty(corridorName))
                        continue;

                    string fileName = sectionPicsPath + "\\" + corridorName.ToString() + "#" +n.ToString()+ "#" + station.ToString("0+000.00") + ".jpg";

                    //按MDI窗口保存
                    if (geomHandler.captureCurrentMDI(doc, fileName))
                        n = n + 1;

                    //按局部位置保存
                    //if (saveSectionPics(iSectionView.Bounds.Value.MinPoint, iSectionView.Bounds.Value.MaxPoint, fileName))
                    //    n = n + 1;
                }
                tr.Commit();
            }

            if (n > 1)
            {
                ed.WriteMessage("\n共截取" + (n-1).ToString() + "个横断面图");
            }
            else
            {
                ed.WriteMessage("\n未能截取任何图片！");
            }
        }
        private bool saveSectionPics(Autodesk.AutoCAD.ApplicationServices.Document doc, cadDB.Database db, Editor ed, Point3d first, Point3d second, string filePath)
        {
            // http://help.autodesk.com/view/ACD/2016/ENU/?url=http://help.autodesk.com/cloudhelp/2016/ENU/AutoCAD-NET/files/GUID-F0906774-90AD-4AD2-9894-E37ACEF8035A.htm
            //【1】获取desktop屏幕点
            System.Windows.Point pt1, pt2;
            int vp = System.Convert.ToInt32(Autodesk.AutoCAD.ApplicationServices.Application.GetSystemVariable("CVPORT"));
            Matrix3d ucsMat = ed.CurrentUserCoordinateSystem;
            IntPtr hWnd = doc.Window.Handle;

            Point3d first_ucsPt = first.TransformBy(ucsMat);
            System.Windows.Point first_p2scr = ed.PointToScreen(first_ucsPt, 2);
            pt1 = ScreenFromDrawingPoint(ed, ucsMat, hWnd, first, vp);
            pt2 = ScreenFromDrawingPoint(ed, ucsMat, hWnd, second, vp);
            //ed.WriteMessage("\nCAD坐标1:" + first.ToString() + ",clienttoScreen转换坐标后：" + pt1.ToString() +"\n");
            //ed.WriteMessage("\nCAD坐标2:"+ second.ToString() + ",clienttoScreen转换坐标后：" + pt2.ToString()+"\n");

            //【2】根据屏幕点进行保存
            return ScreenShotToFile(pt1, pt2, filePath, true);
        }
        //把CAD的点转换为Win桌面的点
        private System.Windows.Point ScreenFromDrawingPoint(Editor ed, Matrix3d ucsMat, IntPtr hWnd, Point3d ucsPt, int vpNum)
        {
            Point3d wcsPt = ucsPt.TransformBy(ucsMat);
            System.Windows.Point res;
            res = ed.PointToScreen(wcsPt, vpNum);
            //ed.WriteMessage("\n点——pointToScreen:" + res.ToString());
            commands.ClientToScreen(hWnd, ref res);
            return res;
        }
        //确定大小
        private bool ScreenShotToFile(System.Windows.Point pt1, System.Windows.Point pt2, string filename, bool clipboard)
        {
            //左上角点
            System.Windows.Point pt = new System.Windows.Point(Math.Min(pt1.X, pt2.X), Math.Min(pt1.Y, pt2.Y));

            //确定大小
            System.Drawing.Size sz = new System.Drawing.Size((int)Math.Abs(pt1.X - pt2.X), (int)Math.Abs(pt1.Y - pt2.Y));
            return SaveScreenPortion(pt, sz, filename, clipboard);
        }
        //保存局部
        private bool SaveScreenPortion(System.Windows.Point pt, System.Drawing.Size sz, string filename, bool clipboard)
        {
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(sz.Width, sz.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (bmp)
            {
                using (System.Drawing.Graphics gfx = System.Drawing.Graphics.FromImage(bmp))
                {
                    gfx.CopyFromScreen((int)pt.X, (int)pt.Y, 0, 0, sz, System.Drawing.CopyPixelOperation.SourceCopy);
                    if (filename != null && filename != "")
                        bmp.Save(filename, System.Drawing.Imaging.ImageFormat.Jpeg);

                    if (clipboard)
                        System.Windows.Forms.Clipboard.SetImage(bmp);

                    return true;
                }
            }
        }

    }
}//namespace

