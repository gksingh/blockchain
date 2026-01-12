using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BlockchainModels.Common
{
    public class ExcelUtility
    {
        public string getConnectionString(string extension, string[] validFileTypes, string sPath, ref string ErrorMsg, string dPath, HttpPostedFileBase objFile)
        {
            DataTable dt = new DataTable();
            if (!Directory.Exists(sPath))
                Directory.CreateDirectory(dPath);

            if (validFileTypes.Contains(extension))
            {
                if (System.IO.File.Exists(sPath))
                    System.IO.File.Delete(sPath);
                objFile.SaveAs(sPath);
                if (extension == ".csv")
                    return null;
                else if (extension.Trim() == ".xls") //Connection String to Excel Workbook
                    return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + sPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
                else if (extension.Trim() == ".xlsx")
                    return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + sPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                else
                {
                    ErrorMsg = "Please Upload Files in .xls, .xlsx or .csv format";
                    return ErrorMsg;
                }
            }
            else
            {
                ErrorMsg = "Please Upload Files in .xls, .xlsx or .csv format";
                return ErrorMsg;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="excelFile"></param>
        /// <returns></returns>
        public string[] getExcelSheetNames(string connString)
        {
            OleDbConnection objConn = new OleDbConnection(connString); ;
            System.Data.DataTable dt = null;
            try
            {
                // Open connection with the database.
                objConn.Open();
                // Get the data table containg the schema guid.
                dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                if (dt == null)
                {
                    return null;
                }
                String[] excelSheets = new String[dt.Rows.Count];
                int i = 0;
                // Add the sheet name to the string array.
                foreach (DataRow row in dt.Rows)
                {
                    excelSheets[i] = row["TABLE_NAME"].ToString();
                    i++;
                }
                return excelSheets;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                // Clean up.
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
                if (dt != null)
                {
                    dt.Dispose();
                }
            }
        }
        /// <summary>
        /// Pass file csv file path to this function & get output in DataTable format
        /// </summary>
        /// <param name="strFilePath"></param>
        /// <returns></returns>
        public DataSet convCSVtoDataTable(string strFilePath)
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            using (StreamReader sr = new StreamReader(strFilePath))
            {
                string[] headers = sr.ReadLine().Split(',');
                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }
                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine().Split(',');
                    if (rows.Length > 1)
                    {
                        DataRow dr = dt.NewRow();
                        for (int i = 0; i < headers.Length; i++)
                        {
                            dr[i] = rows[i].Trim();
                        }
                        dt.Rows.Add(dr);
                    }
                }

            }
            ds.Tables.Add(dt);
            return ds;
        }

        /// <summary>
        /// /// Pass file .xls/.xlsx file path to this function & get output in DataTable format
        /// </summary>
        /// <param name="strFilePath"></param>
        /// <param name="connString"></param>
        /// <returns></returns>
        public DataSet convExceltoDataTable(string tableName, string connString)
        {
            string[] lstSheet = null;
            if (tableName == null)
                lstSheet = getExcelSheetNames(connString);

            OleDbConnection oledbConn = new OleDbConnection(connString);
            DataSet objDataSet = new DataSet();
            try
            {
                oledbConn.Open();
                if (tableName != null)
                {
                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + tableName + "$]", oledbConn))
                    {
                        OleDbDataAdapter oleda = new OleDbDataAdapter();
                        oleda.SelectCommand = cmd;
                        oleda.Fill(objDataSet, tableName);
                        objDataSet.Tables.Add(tableName);
                    }
                }
                else
                {
                    foreach (string sheetName in lstSheet.Where(x => !x.Contains("#")))
                    {
                        using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + sheetName + "]", oledbConn))
                        {
                            OleDbDataAdapter oleda = new OleDbDataAdapter();
                            oleda.SelectCommand = cmd;

                            oleda.Fill(objDataSet, sheetName);
                            objDataSet.Tables.Add(tableName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (oledbConn != null)
                {
                    oledbConn.Close();
                    oledbConn.Dispose();
                }
            }
            return objDataSet;
        }
    }
}