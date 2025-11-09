using Main.Services.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.IServices
{
    public interface IApplicationService
    {
        Task<string> PostApi(object Paramter, string baseUrl);
        List<ClientModel> GetMsg();
        List<PermissionViewModel> GetPermissionTree();
        List<SitesModel> GetSites();
        public List<ApplicationModels> Get(String UserID);
        ApplicationModels Save(ApplicationModels applicationModels);
        List<ApplicationModels> GetApps();
        List<ApplicationModels> GetAll();
        bool Delete(int Id);
        List<SettingModel> GetSetting();
        ClientModel GetClient();
        SettingModel UpdateSetting(string Keys, string Value);
        Task<bool> SendMessage(string MassegeBody, string PhoneNumbers);
        Task<bool> SendMessageList(string MassegeBody, string[] PhoneNumbers);
        Task<bool> AttachmentsFunc(string FileName, string Paths, IFormFile Files);
        string GetPeriod(string StartDate, string EndDate);
    }
}
