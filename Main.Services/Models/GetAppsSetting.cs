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

namespace Main.Services
{
  public  class GetAppsSetting
    {
        SettingModel _settingModel = new SettingModel();
        public bool Getsetting(string Key)
        {
            
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var oSystemsSetting = con.Query<SettingModel>("Select * from SystemsSettings where Keys = '"+Key+"'").FirstOrDefault();
                if (oSystemsSetting.Value != "0")
                {
                    return true;
                }
            }
            return false;
        }
    }
}
