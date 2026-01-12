using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
    public class DashboardRepository
    {
        public Dashboard getDashboard()
        {
            DataSet ds = new DataSet();
            Dashboard objDashboard = new Dashboard();
            string constr = "";
            using (var objDataContext = new DataContext())
            {
                constr = ((System.Data.SqlClient.SqlConnection)objDataContext.Database.Connection).ConnectionString.ToString();
            }
            try
            {
                SqlConnection Conn = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = Conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Dashboard";
                Conn.Open();
                SqlDataAdapter objDA = new SqlDataAdapter(cmd);

                objDA.Fill(ds, "Dashboard");
            }
            catch (Exception ie)
            {

            }
            if (ds.Tables.Contains("Dashboard") == true && ds.Tables["Dashboard"].Rows.Count > 0)
            {
                 foreach (DataRow objRow in ds.Tables["Dashboard"].Rows)
                {
                    objDashboard.BlockBorrowers = ToNullableInt(objRow["BlockBorrowers"]);
                    objDashboard.StaticBorrowers = ToNullableInt(objRow["StaticBorrowers"]);
                    objDashboard.TotalBorrowers = ToNullableInt(objRow["TotalBorrowers"]);
                    objDashboard.BlockProperty = ToNullableInt(objRow["BlockProperty"]);
                    objDashboard.StaticProperty = ToNullableInt(objRow["StaticProperty"]);
                    objDashboard.TotalProperty = ToNullableInt(objRow["TotalProperty"]);
                }
            }
            return objDashboard;
        }

        #region "Private Function"
        private string returnValue(Object vals)
        {
            if (vals == null || vals == String.Empty || string.IsNullOrEmpty(vals.ToString()))
                return null;
            else
                return vals.ToString();
        }
        private decimal? ToNullableDecimal(object val)
        {
            if (val is DBNull || val == null)
            {
                return null;
            }
            if (val is string && ((string)val).Length == 0)
            {
                return null;
            }
            decimal num = 0m;
            var flag = decimal.TryParse(val.ToString(), out num);
            if (flag == false)
                return null;

            return Convert.ToDecimal(val);
        }
        private int? ToNullableInt(object val)
        {
            if (val is DBNull ||
                val == null)
            {
                return null;
            }
            if (val is string &&
                ((string)val).Length == 0)
            {
                return null;
            }
            decimal num = 0m;
            var flag = decimal.TryParse(val.ToString(), out num);
            if (flag == false)
                return null;
            return Convert.ToInt32(val);
        }
        #endregion
    }
}
