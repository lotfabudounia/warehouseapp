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
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;
using static Main.Services.Common.Paging;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace Main.Services.Services
{
    public class ApplicationService : IApplicationService
    {
        List<SettingModel> _SettingModels = new List<SettingModel>();
        SettingModel _SettingModel = new SettingModel();
        List<ApplicationModels> _ApplicationModels = new List<ApplicationModels>();
        ApplicationModels _ApplicationModel = new ApplicationModels();
        ClientModel _ClientModel = new ClientModel();
        List<SitesModel> _SitesModel = new List<SitesModel>();
        private readonly IOptions<MainAppSettings> appSettings;
        public ApplicationService(IOptions<MainAppSettings> options)
        {
            appSettings = options;
        }
        public List<ApplicationModels> Get(String UserID)
        {
            _ApplicationModels = new List<ApplicationModels>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                sql = "Select * from Applications where Id in ";
                sql += "(SELECT ApplicationId from [dbo].Modules m join ";
                sql += "[dbo].[Permissions] p ON m.Id = p.ModuleId join ";
                sql += "[dbo].[AspNetRolePermission] rp ON rp.PermissionId = p.Id join ";
                sql += "[dbo].[AspNetUserRoles] ur ON ur.RoleId = rp.RoleId ";
                sql += "WHERE ur.UserId = '" + UserID + "')";

                if (con.State == ConnectionState.Closed) con.Open();
                var oApplication = con.Query<ApplicationModels>(sql).ToList();
                if (oApplication != null && oApplication.Count() > 0)
                {
                    _ApplicationModels = oApplication;
                }
            }
            return _ApplicationModels;
        }
        public List<ApplicationModels> GetApps()
        {
            _ApplicationModels = new List<ApplicationModels>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                sql = " Select * from Applications";
                if (con.State == ConnectionState.Closed) con.Open();
                var oApplication = con.Query<ApplicationModels>(sql).ToList();
                if (oApplication != null && oApplication.Count() > 0)
                {
                    _ApplicationModels = oApplication;
                }
            }
            return _ApplicationModels;
        }

        public string GetPeriod(string StartDate , string EndDate)
        {
            string Period =null;
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                if (con.State == ConnectionState.Closed) con.Open();
                string Periosd = con.QueryFirstOrDefault<string>("select Irteqaa.dbo.GetPeriodBetweenTwoHijriDates('" + StartDate + "'  ,'"+ EndDate + "') as Period");
                if (Periosd != null && Periosd!="")
                {
                    Period = Periosd;
                }
            }
            return Period;
        }

        public async Task<bool> AttachmentsFunc(string FileName, string Paths , IFormFile Files)
        {
            using (var client = new HttpClient())
            {
                byte[] Bytes;
                using (var content = new MultipartFormDataContent())
                {
                    MemoryStream target = new MemoryStream();
                    using (var memoryStream = new MemoryStream())
                    {
                        Files.OpenReadStream().CopyTo(memoryStream);
                        Bytes = memoryStream.ToArray();
                    }

                    var fileContent = new ByteArrayContent(Bytes);
                    fileContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") { FileName = Files.FileName };
                    content.Add(fileContent);
                    content.Add(new StringContent(FileName), "FileName");
                    content.Add(new StringContent(Paths), "Paths");
                    var requestUri = "http://app2:219/api/AttachmentsFunc";
                    var result = client.PostAsync(requestUri, content).Result;
                    if (result.StatusCode == System.Net.HttpStatusCode.Created)
                    {
                        return true;
                    }
                    else
                    {
                    }
                }
            }
            return false;
            }
        public async Task<bool> SendMessageList(string MassegeBody, string[] PhoneNumbers)
        { 
            // server Ip : 10.20.110.21
            const string baseUrl = "http://app2:219/api/SmsMessage";
            using (var client = new HttpClient())
            {
                SMSParameters sMSParameters = new SMSParameters();
                sMSParameters.MessageBody = MassegeBody;
                sMSParameters.PhoneNumbers = PhoneNumbers;
                sMSParameters.PhoneNumber = "0";
                string body = JsonSerializer.Serialize(sMSParameters);
                client.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue("application/json"));  //ACCEPT header
                HttpContent Content = new StringContent(body,
                                                    Encoding.UTF8,
                                                    "application/json");//CONTENT-TYPE header
                using (var response = await client.PostAsync(baseUrl, Content))
                {
                    return true;
                }
            }
            return false;
        }
        public async Task<bool> SendMessage(string MassegeBody, string PhoneNumbers)
        {
            // server Ip : 10.20.110.21
            const string baseUrl = "http://app2:219/api/SmsMessage";
            using (var client = new HttpClient())
            {

                SMSParameters sMSParameters = new SMSParameters();
                sMSParameters.MessageBody = MassegeBody;
                sMSParameters.PhoneNumbers = new string[0];
                sMSParameters.PhoneNumber =  appSettings.Value.IsTest =="1"? appSettings.Value.MobileTest: PhoneNumbers;
                string body = JsonSerializer.Serialize(sMSParameters);
                client.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue("application/json"));  //ACCEPT header
                HttpContent Content = new StringContent(body,
                                                    Encoding.UTF8,
                                                    "application/json");//CONTENT-TYPE header
                using (var response = await client.PostAsync(baseUrl, Content))
                {
                    return true;
                }
            }
            return false;
        }
        public async Task<string> PostApi(object Paramter, string Actions)
        {
            // server Ip : 10.20.110.21
            string baseUrl = appSettings.Value.ApiUrl + Actions;
            using (var client = new HttpClient())
            {
                string body = JsonSerializer.Serialize(Paramter);
                client.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue("application/json"));  //ACCEPT header
                HttpContent Content = new StringContent(body,
                                                    Encoding.UTF8,
                                                    "application/json");//CONTENT-TYPE header
                using (var response = await client.PostAsync(baseUrl, Content))
                {
                    var returnValue = await response.Content.ReadAsStringAsync();
                    return returnValue;
                }
            }
            return "";
        }
        List<ClientModel> _ClientModels = new List<ClientModel>();

        public List<ClientModel> GetMsg()
        {
            _ClientModels = new List<ClientModel>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                sql = "Select * from MsgView";
                if (con.State == ConnectionState.Closed) con.Open();
                var clientModel = con.Query<ClientModel>(sql).ToList();
                if (clientModel != null)
                {
                    _ClientModels = clientModel;
                }
            }
            return _ClientModels;
        }
        public ClientModel GetClient()
        {
            _ClientModel = new ClientModel();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                sql = " Select * from Client where id =1";
                if (con.State == ConnectionState.Closed) con.Open();
                var clientModel = con.Query<ClientModel>(sql).FirstOrDefault();
                if (clientModel != null)
                {
                    _ClientModel = clientModel;
                }
            }
            return _ClientModel;
        }
        public List<SettingModel> GetSetting()
        {
            _SettingModels = new List<SettingModel>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                string sql;
                sql = " Select * from SystemsSettings";
                if (con.State == ConnectionState.Closed) con.Open();
                var oSetting = con.Query<SettingModel>(sql).ToList();
                if (oSetting != null && oSetting.Count() > 0)
                {
                    _SettingModels = oSetting;
                }
            }
            return _SettingModels;
        }
        public SettingModel UpdateSetting(string Keys, string Value)
        {
            _SettingModel = new SettingModel();
            try
            {
                using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
                {
                    String query = "Update SystemsSettings Set Value ='" + Value + "' where Keys = '" + Keys + "'";
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oSettings = con.Query<SettingModel>(query);
                    if (oSettings != null && oSettings.Count() > 0)
                    {
                        _SettingModel = oSettings.FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {

                //_patientViewModel.Messages = ex.Message;
            }

            return _SettingModel;
        }
        List<PermissionViewModel> _PermissionModels = new List<PermissionViewModel>();
        public List<PermissionViewModel> GetPermissionTree()
        {
            _PermissionModels = new List<PermissionViewModel>();
            using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                var Notification = con.Query<PermissionViewModel>("Select * from PermissionView").ToList();
                if (Notification != null && Notification.Count() > 0)
                {
                    _PermissionModels = Notification;
                }
            }
            return _PermissionModels;
        }
        public List<SitesModel> GetSites()
        {
            _SitesModel = new List<SitesModel>();
            try
            {
                using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oSettings = con.Query<SitesModel>("GetSite_NewMyPGD", commandType: CommandType.StoredProcedure);
                    if (oSettings != null && oSettings.Count() > 0)
                    {
                        _SitesModel = oSettings.ToList();
                    }
                }
            }
            catch (Exception ex)
            {

                //_patientViewModel.Messages = ex.Message;
            }

            return _SitesModel;
        }

        public List<ApplicationModels> GetAll()
        {
            _ApplicationModels = new List<ApplicationModels>();
            _ApplicationModel.Name = "شوؤن الموظفين";
            _ApplicationModel.Value = "1";
            _ApplicationModel.Appkey = "hr-Key-Erp@1";
            _ApplicationModel.AreaName = "HumanResources";
            _ApplicationModel.Descrption = "الدخول الى نظام شؤون الموظفين";
            _ApplicationModel.UrlLink = "Home/Index";
            _ApplicationModels.Add(_ApplicationModel);

            _ApplicationModel = new ApplicationModels();
            _ApplicationModel.Name = "التأدية و الرواتب";
            _ApplicationModel.Value = "2";
            _ApplicationModel.Appkey = "Payroll-Key-Erp@2";
            _ApplicationModel.AreaName = "Payroll";
            _ApplicationModel.Descrption = "الدخول الى نظام التأدية و الرواتب";
            _ApplicationModel.UrlLink = "Payroll/Payroll";
            _ApplicationModels.Add(_ApplicationModel);

            _ApplicationModel = new ApplicationModels();
            _ApplicationModel.Name = "الاتصالات الادارية";
            _ApplicationModel.Value = "3";
            _ApplicationModel.Appkey = "Communications-Key-Erp@3";
            _ApplicationModel.AreaName = "Communications";
            _ApplicationModel.Descrption = "الدخول الى نظام الاتصالات الادارية";
            _ApplicationModel.UrlLink = "Communications/CommunicationsHome";
            _ApplicationModels.Add(_ApplicationModel);

            _ApplicationModel = new ApplicationModels();
            _ApplicationModel.Name = "الارشفة الالكترونية";
            _ApplicationModel.Value = "4";
            _ApplicationModel.Appkey = "Archiving-Key-Erp@4";
            _ApplicationModel.AreaName = "Archiving";
            _ApplicationModel.Descrption = "الدخول الى نظام الارشفة الالكترونية";
            _ApplicationModel.UrlLink = "Archiving/Dashboard";
            _ApplicationModels.Add(_ApplicationModel);

            _ApplicationModel = new ApplicationModels();
            _ApplicationModel.Name = "البطاقات";
            _ApplicationModel.Value = "5";
            _ApplicationModel.Appkey = "Cards-Key-Erp@3";
            _ApplicationModel.AreaName = "Cards";
            _ApplicationModel.Descrption = "الدخول الى نظام البطاقات";
            _ApplicationModel.UrlLink = "Cards/EmployeeCards";
            _ApplicationModels.Add(_ApplicationModel);

            return _ApplicationModels;
        }

        public ApplicationModels Save(ApplicationModels applicationModels)
        {
            _ApplicationModel = new ApplicationModels();
            try
            {
                using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
                {
                    String query = "INSERT INTO dbo.Applications (Name,Value,Appkey,ActiveBy,ActiveAt,Descrption,Guid,AreaName,UrlLink) VALUES (@Name,@Value,@Appkey,@ActiveBy, @ActiveAt,@Descrption,@Guid,@AreaName,@UrlLink)";
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oApplication = con.Query<ApplicationModels>(query, this.SetParamenters(applicationModels));
                    if (oApplication != null && oApplication.Count() > 0)
                    {
                        _ApplicationModel = oApplication.FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {

                //_patientViewModel.Messages = ex.Message;
            }

            return _ApplicationModel;
        }
        public bool Delete(int Id)
        {
            _ApplicationModel = new ApplicationModels();
            try
            {
                using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
                {
                    String query = "Delete From Applications where Id ='" + Id + "'";
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oApplication = con.Query<ApplicationModels>(query);
                }
            }
            catch (Exception ex)
            {

                return false;
            }

            return true;
        }
        private DynamicParameters SetParamenters(ApplicationModels applicationModels)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Name", applicationModels.Name);
            parameters.Add("@Value", applicationModels.Value);
            parameters.Add("@Appkey", applicationModels.Appkey);
            parameters.Add("@ActiveBy", applicationModels.ActiveBy);
            parameters.Add("@ActiveAt", applicationModels.ActiveAt);
            parameters.Add("@Descrption", applicationModels.Descrption);
            parameters.Add("@Guid", applicationModels.Guid);
            parameters.Add("@AreaName", applicationModels.AreaName);
            parameters.Add("@UrlLink", applicationModels.UrlLink);
            return parameters;
        }
    }
}
