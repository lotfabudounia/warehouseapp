using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PgdPlatformSystems.Areas.Stock.Models;
using RestSharp;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PgdPlatformSystems.Services
{
    public class OdooData
    { 
        private readonly HttpClient _httpClient ;
         
          
        
      
        public OdooData()
        {             
            _httpClient = new HttpClient();
        }
      

        public async Task<Datum[]> GetApiResponseAsync(string id)
        {
            // Configure request headers
            string BaseUrl = "https://tsodoweb.fsf.gov.sa/fsf/api/GetAllEmployees?identificationId=" + id;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Add("ClientId", "J5VMK1yuAIBweLdL5eXnU4akvszcZl");
            _httpClient.DefaultRequestHeaders.Add("ClientSecret", "1ZBWR696Y8q4aUj6KsDBNbI3xkLkOu");
            _httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", "Cmy1DoQFAZptt1vD4iOxegLDXeFgZ3");

            // Call the API HttpResponseMessage
            var response = await _httpClient.GetAsync(BaseUrl);
            if (response.IsSuccessStatusCode)
            {
                // Read the response content and deserialize it
                string content = await response.Content.ReadAsStringAsync();
                var result = System.Text.Json.JsonSerializer.Deserialize<GetAllEmpAPI>(content);
                return result.data;
            }
            else { throw new HttpRequestException($"Request failed with status code {response.StatusCode}"); }
        }


        public async Task<JsonResult> GetEmployeeInfo(string ID)
        { 
             var Data = await GetApiResponseAsync(ID);
            return Json(Data.FirstOrDefault());
        }

        private JsonResult Json(Datum datum)
        {
            throw new NotImplementedException();
        }
    }
}
