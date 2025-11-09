using Main.Services.Data;
using Main.Services.Data.Entities;
using Main.Services.IServices;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Services
{
	public class ApplicationCachingService : IApplicationCachingService
	{
		private readonly MainDbContext _context;
		private readonly IMemoryCache _memoryCache;
		private IApplicationService _applicationService;

		public  Task<List<Application>> Applications => Get();

        public ApplicationCachingService(MainDbContext context, IMemoryCache memoryCache, IApplicationService applicationService)
		{
			_applicationService = applicationService;
			_context = context;
			_memoryCache = memoryCache;
		}

		public async Task<List<Application>> Get()
		{
			_memoryCache.TryGetValue("Application", out List<Application> setting);
			if (setting == null)
			{
				var Application = _applicationService.PostApi(null, "Applications");
				var Applications = (List<Application>)Newtonsoft.Json.JsonConvert.DeserializeObject(await Application, typeof(List<Application>));
				setting = Applications;
				_memoryCache.Set("Application", setting);
			}
			return setting;
		}

		public void Clear()
		{
			_memoryCache.Remove("Application");
		}
	}
}
