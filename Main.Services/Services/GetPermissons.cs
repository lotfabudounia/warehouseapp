using Dapper;
using Main.Services.Common;
using Main.Services.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Services
{
  public  class GetPermissons
    {
        public bool GetUserPermission(String PageName, string Permission, string UserId)
        {
            RolesPermissionModel _rolesPermissionModel = new RolesPermissionModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("PageName", PageName);
                parameters.Add("UserID", UserId);
                if (con.State == ConnectionState.Closed) con.Open();
                var oRolesPermission = con.Query<RolesPermissionModel>("GetUserPermission", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                if (oRolesPermission != null)
                {
                    _rolesPermissionModel = oRolesPermission;
                    if (_rolesPermissionModel.IsAdmin)
                        return true;
                    if (Permission == "Save")
                    {
                        if (_rolesPermissionModel.AllowSave)
                            return true;
                        else
                            return false;
                    }
                    if (Permission == "Edit")
                    {
                        if (_rolesPermissionModel.AllowEdit)
                            return true;
                        else
                            return false;
                    }
                    if (Permission == "Delete")
                    {
                        if (_rolesPermissionModel.AllowDelete)
                            return true;
                        else
                            return false;
                    }
                    if (Permission == "Query")
                    {
                        if (_rolesPermissionModel.AllowQuery)
                            return true;
                        else
                            return false;
                    }
                }
            }
            return false;
        }

        public bool GetUserPermission(string Permission, string UserId, bool IsExpired)
        {
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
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
