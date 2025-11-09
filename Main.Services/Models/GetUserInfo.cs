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
  public  class GetUserInfo
    {
        UsersModel _usersModel = new UsersModel();

        List<NotificationModel> _notificationModels = new List<NotificationModel>();
        public List<NotificationModel> Getnotification()
        {
            _notificationModels = new List<NotificationModel>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var Notification = con.Query<NotificationModel>("Select * from NotificationView").ToList();
                if (Notification != null && Notification.Count() > 0)
                {
                    _notificationModels = Notification;
                }
            }
            return _notificationModels;
        }
        public UsersModel GetUserDate(string Id)
        {
            _usersModel = new UsersModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var oUsers = con.Query<UsersModel>("Select * from UsersView where Id = '" + Id + "' ").FirstOrDefault();
                if (oUsers != null)
                {
                    _usersModel = oUsers;
                }
            }
            return _usersModel;
        }
    }
}
