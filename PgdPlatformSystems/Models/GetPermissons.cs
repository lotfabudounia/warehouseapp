using Dapper;

using Main.Services.Models;
using PgdPlatformSystems.Commn;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Models
{
  public  class GetPermissons
    {

        public bool GetUserPermission(string Permission, string UserId)
        {
            using (IDbConnection con = new SqlConnection(Global.ConnectionString))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Permission", Permission);
                parameters.Add("UserID", UserId);
                if (con.State == ConnectionState.Closed) con.Open();
                var result = con.Query<bool>("GetPermission", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return result;
            }
            return false;
        }
    }
}
