using Main.Services.Data.Entities;
using Main.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.IServices
{
	public interface ITreeServices
	{
		List<UserRolesModels> GetUserRoles(string userID);
		List<AppTreeModelView> GetAppTree();
		public List<TreeItem> GetTree(List<HierarchyItem> hierarchyItems);
		public string GetHtmlTree(List<HierarchyItem> hierarchyItems, string name, string ids = null,int? currentId = null);
		public string GetHtmlTreeSingle(List<HierarchyItem> hierarchyItems, string name, int? selected = null, int? currentId = null);
	}
}
