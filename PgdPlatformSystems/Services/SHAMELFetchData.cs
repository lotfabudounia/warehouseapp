using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class SHAMELFetchData
    {
        const string BaseUrl = "http://193.194.122.24:8443/";
        RestClient client;
        GetToken _getToken;
        public SHAMELFetchData(GetToken getToken)
        {
            client = new(BaseUrl);
            _getToken = getToken;
        }

        string GetToken()
        {
            RestRequest request = new("/api/auth", Method.Post);
            request.AddBody(_getToken);
            var resposne = client.Execute<GetTokenResponse>(request);

            if (resposne.StatusCode == System.Net.HttpStatusCode.Unauthorized
                || !resposne.IsSuccessStatusCode)
                return string.Empty;

            return resposne.Data.Token;
        }

        public List<WareHouse> GetWarehouses()
        {
            RestRequest request = new("/api/data/warehouses", Method.Get);
            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            var resposne = client.Execute<List<WareHouse>>(request);
            return resposne.Data;
        }
        public bool? AddWareHouse(WareHouse wareHouse)
        {
            RestRequest request = new("/api/data/warehouses", Method.Post);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            List<WareHouse> WareHouses = new()
            {
                wareHouse
            };

            request.AddBody(WareHouses);
            var resposne = client.Execute(request);

            return resposne.StatusCode == System.Net.HttpStatusCode.OK;
        }

        public List<ItemsSHAMEL> GetItems()
        {
            RestRequest request = new("/api/data/items", Method.Get);
            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            var resposne = client.Execute<List<ItemsSHAMEL>>(request);
            return resposne.Data;
        }
        public bool? AddItems(ItemsSHAMEL item)
        {
            RestRequest request = new("/api/data/items", Method.Post);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            List<ItemsSHAMEL> Item = new()
            {
                item
            };

            request.AddBody(Item);
            var resposne = client.Execute(request);

            return resposne.StatusCode == System.Net.HttpStatusCode.OK;
        }

        public List<Categories> GetCategories()
        {
            RestRequest request = new("/api/data/categories", Method.Get);
            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            var resposne = client.Execute<List<Categories>>(request);
            return resposne.Data;
        }
        public bool? AddCategories(Categories Categorie)
        {
            RestRequest request = new("/api/data/categories", Method.Post);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");
            List<Categories> categorie = new()
            {
                Categorie
            };

            request.AddBody(categorie);
            var resposne = client.Execute(request);

            return resposne.StatusCode == System.Net.HttpStatusCode.OK;
        }


        public List<InspectionType> GetInspectionTypes()
        {
            RestRequest request = new("/api/data/inspection-types", Method.Get);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");

            var resposne = client.Execute<List<InspectionType>>(request);
            return resposne.Data;
        }

        public List<InspectionType> GetWarehouseTypes()
        {
            RestRequest request = new("/api/data/warehouse-types", Method.Get);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");

            var resposne = client.Execute<List<InspectionType>>(request);
            return resposne.Data;
        }

        public bool SendForm1(SHAMELForm1 sHAMELForm1)
        { 
            MultipartFormDataContent content = new MultipartFormDataContent();

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return false;
             
            List<SHAMELForm1> SHAMELform1 = new()
            {
                sHAMELForm1
            };

            JArray data = JArray.FromObject(new List<object> { sHAMELForm1 });
            var json = JsonConvert.SerializeObject(SHAMELform1, Formatting.Indented);
            content.Add(new StringContent(data.ToString()), "data");

            HttpClient clt = new HttpClient { BaseAddress = new Uri(BaseUrl) };

            clt.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetToken()}");

            HttpResponseMessage Form1 = clt.PostAsync($"/api/template/" + 6, content).Result;

            string result = Form1.Content.ReadAsStringAsync().Result;

            return Form1.StatusCode == System.Net.HttpStatusCode.OK;
        }

        public List<SHAMELForm1> GetForm1()
        {
            RestRequest request = new("/api/template/list", Method.Get);

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            request.AddHeader("Authorization", $"Bearer {GetToken()}");

            var resposne = client.Execute<List<SHAMELForm1>>(request);
            return resposne.Data;
        }

        public bool SendForm2(SHAMELForm2 sHAMELForm2)
        {  
            MultipartFormDataContent content = new MultipartFormDataContent();

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return false;
             
            List<SHAMELForm2> SHAMELform2 = new()
            {
                sHAMELForm2
            };

            JArray data = JArray.FromObject(new List<object> { sHAMELForm2 });
            var json = JsonConvert.SerializeObject(SHAMELform2, Formatting.Indented);
            content.Add(new StringContent(data.ToString()), "data");

            HttpClient clt = new HttpClient { BaseAddress = new Uri(BaseUrl) };

            clt.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetToken()}");

            HttpResponseMessage Form2 = clt.PostAsync($"/api/template/" + 8, content).Result;
             
            string result = Form2.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            return Form2.StatusCode == System.Net.HttpStatusCode.OK;
        }

        public bool SendForm6(SHAMELForm6 sHAMELForm6)
        {  
            MultipartFormDataContent content = new MultipartFormDataContent();

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return false;
             
            List<SHAMELForm6> SHAMELform6 = new()
            {
                sHAMELForm6
            };

            JArray data = JArray.FromObject(new List<object> { sHAMELForm6 });
            var json = JsonConvert.SerializeObject(SHAMELform6, Formatting.Indented);
            content.Add(new StringContent(data.ToString()), "data");

            HttpClient clt = new HttpClient { BaseAddress = new Uri(BaseUrl) };

            clt.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetToken()}");

            HttpResponseMessage Form6 = clt.PostAsync($"/api/template/" + 1, content).Result;

            string result = Form6.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            return Form6.StatusCode == System.Net.HttpStatusCode.OK;
        }


        public bool SendForm7(SHAMELForm7 sHAMELForm7)
        {
            MultipartFormDataContent content = new MultipartFormDataContent();

            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return false;

            List<SHAMELForm7> SHAMELform7 = new()
            {
                sHAMELForm7
            };

            JArray data = JArray.FromObject(new List<object> { sHAMELForm7 });
            var json = JsonConvert.SerializeObject(SHAMELform7, Formatting.Indented);
            content.Add(new StringContent(data.ToString()), "data");

            HttpClient clt = new HttpClient { BaseAddress = new Uri(BaseUrl) };

            clt.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetToken()}");

            HttpResponseMessage Form7 = clt.PostAsync($"/api/template/" + 2, content).Result;

            string result = Form7.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            return Form7.StatusCode == System.Net.HttpStatusCode.OK;
        }

    }
}
