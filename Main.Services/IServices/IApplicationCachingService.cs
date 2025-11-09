using Main.Services.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Main.Services.IServices
{
	public interface IApplicationCachingService
	{
		Task<List<Application>> Applications { get; }
	}
}
