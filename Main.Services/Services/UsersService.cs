using Dapper;
using Main.Services.Common;
using Main.Services.IServices;
using Main.Services.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.Services
{
    public class UsersService : IUsersService
    {
        List<UsersModel> _UsersModels = new List<UsersModel>();
        List<NotificationModel> _notificationModels = new List<NotificationModel>();
        UsersModel _UsersModel = new UsersModel();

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
        public List<UsersModel> Get()
        {
            _UsersModels = new List<UsersModel>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var oUsers = con.Query<UsersModel>("Select * from UsersView").ToList();
                if (oUsers != null && oUsers.Count() > 0)
                {
                    _UsersModels = oUsers;
                }
            }
            return _UsersModels;
        }
        public UsersModel GetUserDate(string Id)
        {
            _UsersModel = new UsersModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var oUsers = con.Query<UsersModel>("Select * from UsersView where Id = '" + Id + "' ").FirstOrDefault();
                if (oUsers != null)
                {
                    _UsersModel = oUsers;
                }
            }
            return _UsersModel;
        }
        public UsersModel GetUserByUserName(string UserName)
        {
            _UsersModel = new UsersModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var oUsers = con.Query<UsersModel>("Select * from UsersView where UserName = '" + UserName + "' ").FirstOrDefault();
                if (oUsers != null)
                {
                    _UsersModel = oUsers;
                }
            }
            return _UsersModel;
        }
        public bool ActiveUser(string UserId)
        {
            bool Update = false;
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                con.Query<bool>("Update AspNetUsers set IsActive = (case when IsActive = 0 then 1 else 0 end)  where Id =  '" + UserId + "' ").FirstOrDefault();
                Update = true;
            }
            return Update;
        }
        public UsersModel SaveUserProfile(UsersModel usersModel)
        {
            _UsersModel = new UsersModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oUsers = con.Query<UsersModel>("Sp_UserProfileInsert", this.SetParamenters(usersModel), commandType: CommandType.StoredProcedure).ToList();
                }
                catch(Exception ex)
                {

                }
            }
            return _UsersModel;
        }

        public UsersModel UpdateUserProfile(string SettingName, string OptionId, string UserID)
        {
            _UsersModel = new UsersModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                if (SettingName == "DarkTheme")
                  con.Query<UsersModel>("Update UserProfile set DarkTheme = '"+ OptionId + "' Where UserId = '"+ UserID + "'");
                if (SettingName == "NavbarBackgrounds")
                    con.Query<UsersModel>("Update UserProfile set NavbarBackgrounds = '" + OptionId + "' Where UserId = '" + UserID + "'");               
                if (SettingName == "LogoBackgrounds")
                    con.Query<UsersModel>("Update UserProfile set LogoBackgrounds = '" + OptionId + "' Where UserId = '" + UserID + "'");                
                if (SettingName == "SidebarBackgrounds")
                    con.Query<UsersModel>("Update UserProfile set SidebarBackgrounds = '" + OptionId + "' Where UserId = '" + UserID + "'");
            }
            return _UsersModel;
        }

        private DynamicParameters SetParamenters(UsersModel usersModel)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", usersModel.UserId);
            parameters.Add("@FullName", usersModel.FullName);
            parameters.Add("@NationalId", usersModel.NationalId);
            parameters.Add("@EmployeeNumber", usersModel.EmployeeNumber);
            parameters.Add("@CreatedBy", usersModel.CreatedBy);
            parameters.Add("@UserImage", usersModel.UserImage, DbType.Binary);
            return parameters;
        }

    }
}
