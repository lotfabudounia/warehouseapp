using Dapper;
using Main.Services.Common;
using Main.Services.Data.Entities;
using Main.Services.IServices;
using Main.Services.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Main.Services.Services
{
	public class TreeServices : ITreeServices
	{
		private bool IsArabic
		{
			get
			{
				return Convert.ToBoolean(Thread.CurrentThread.CurrentCulture.Name.Contains("ar"));
			}
		}

		List<AppTreeModelView> _AppTreeModels = new List<AppTreeModelView>();
		public List<AppTreeModelView> GetAppTree()
		{
			_AppTreeModels = new List<AppTreeModelView>();
			using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
			{
				if (con.State == ConnectionState.Closed) con.Open();
				var Notification = con.Query<AppTreeModelView>("Select * from AppTreeView").ToList();
				if (Notification != null && Notification.Count() > 0)
				{
					_AppTreeModels = Notification;
				}
			}
			return _AppTreeModels;
		}



		List<UserRolesModels> _UserRolesModels = new List<UserRolesModels>();
		public List<UserRolesModels> GetUserRoles(string userID)
		{
			_UserRolesModels = new List<UserRolesModels>();
			using (IDbConnection con = new SqlConnection(SettingGlobal.ConnectionString))
			{
				if (con.State == ConnectionState.Closed) con.Open();
				var UserRoles = con.Query<UserRolesModels>("Select * from AspNetUserRoles where userID ='"+ userID + "'").ToList();
				if (UserRoles != null && UserRoles.Count() > 0)
				{
					_UserRolesModels = UserRoles;
				}
			}
			return _UserRolesModels;
		}
		public List<TreeItem> GetTree(List<HierarchyItem> hierarchyItems)
		{
			var isArabic = IsArabic;
			List<TreeItem> treeItems = new List<TreeItem>();
			var noParentItems = hierarchyItems.Where(i => i.ParantId is null || i.ParantId == 0).ToList();
			if (!noParentItems.Any()) return null;
			foreach (var item in noParentItems)
			{
				treeItems.Add(new TreeItem
				{
					id = item.Id.ToString(),
					text = isArabic ? item.Name : item.NameEn,
					nodes = GetChilds(item.Id, hierarchyItems,isArabic)
				});
			}
			return treeItems;
		}

		private List<TreeItem> GetChilds(int id, List<HierarchyItem> hierarchyItems,bool isArabic)
		{
			var items = hierarchyItems.Where(i => i.ParantId == id);
			if (!items.Any()) return null;
			List<TreeItem> treeItems = new List<TreeItem>();
			foreach (var item in items)
			{
				treeItems.Add(new TreeItem
				{
					id = item.Id.ToString(),
					text = isArabic ? item.Name : item.NameEn,
					nodes = GetChilds(item.Id, hierarchyItems,isArabic)
				});
			}
			return treeItems;
		}



		public string GetHtmlTree(List<HierarchyItem> hierarchyItems,string name,string ids = null, int? currentId = null)
		{
			var isArabic = IsArabic;
			string result = "<ul id='treeList'>";
			var noParentItems = hierarchyItems.Where(i => i.ParantId is null || i.ParantId == 0).ToList();
			if (!noParentItems.Any()) return null;
			foreach (var item in noParentItems)
			{
				string isChecked = ids?.Contains(item.Id + ",") == true ? "checked" : "";
				string disabled = currentId == item.Id ? "disabled" : "";
				var childs = GetHtmlChilds(item.Id, hierarchyItems,name, isArabic, ids,currentId);
				if(childs != null)
				{
					result += $"<li ><span class='caret'></span> <input class='form-check-input' type = 'checkbox' id='{name}_{item.Id}' name ='{name}' {isChecked} {disabled} value = '{item.Id}' />  <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label>";
					result += childs;
					result += "</ li >";
				}
				else
				{
					result += $"<li><input class='form-check-input' type = 'checkbox' id='{name}_{item.Id}' name ='{name}' {isChecked} {disabled} value = '{item.Id}' />  <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> </ li >";
				}
			}
			result += "</ul>";
			return result;
		}

		private string GetHtmlChilds(int id, List<HierarchyItem> hierarchyItems,string name,bool isArabic, string ids = null, int? currentId = null)
		{
			string result = "<ul class='nested'>";
			var items = hierarchyItems.Where(i => i.ParantId == id);
			if (!items.Any()) return null;
			foreach (var item in items)
			{
				string isChecked = ids?.Contains(item.Id + ",") == true ? "checked" : "";
				string disabled = currentId == item.Id ? "disabled" : "";
				var childs = GetHtmlChilds(item.Id, hierarchyItems,name, isArabic);
				if (childs != null)
				{
					result += $"<li ><span class='caret'></span> <input class='form-check-input' type = 'checkbox' id='{name}_{item.Id}' name ='{name}' {isChecked} {disabled} value = '{item.Id}' /> <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> ";
					result += childs;
					result += "</ li >";
				}
				else
				{
					result += $"<li><input class='form-check-input' type = 'checkbox' id='{name}_{item.Id}' name ='{name}' {isChecked} {disabled} value = '{item.Id}' /> <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label>  </ li >";
				}
			}
			result += "</ul>";
			return result;
		}

		public string GetHtmlTreeSingle(List<HierarchyItem> hierarchyItems, string name, int? selected = null, int? currentId = null)
		{
			var isArabic = IsArabic;
			string result = "<ul id='treeList'>";
			var noParentItems = hierarchyItems.Where(i => i.ParantId is null || i.ParantId == 0).ToList();
			if (!noParentItems.Any()) return null;
			foreach (var item in noParentItems)
			{
				string isChecked = selected.HasValue && selected > 0 && selected == item.Id ? "checked" : "";
				string disabled = currentId == item.Id ? "disabled" : "";
				var childs = GetHtmlTreeSingle(item.Id, hierarchyItems, name, isArabic , selected, currentId);
				if (childs != null)
				{
					result += $"<li ><span class='caret'></span> <input class='form-check-input' type = 'radio' name = '{name}' id='{name}_{item.Id}' {isChecked} {disabled} value = '{item.Id}' />  <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> ";
					result += childs;
					result += "</ li >";
				}
				else
				{
					result += $"<li><input class='form-check-input' type = 'radio' name = '{name}'  id='{name}_{item.Id}' {isChecked} {disabled} value = '{item.Id}' /> <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> </ li >";
				}
			}
			result += "</ul>";
			return result;
		}

		private string GetHtmlTreeSingle(int id, List<HierarchyItem> hierarchyItems, string name,bool isArabic, int? selected = null, int? currentId = null)
		{
			string result = "<ul class='nested'>";
			var items = hierarchyItems.Where(i => i.ParantId == id);
			if (!items.Any()) return null;
			foreach (var item in items)
			{
				string isChecked = selected.HasValue && selected > 0 && selected == item.Id ? "checked" : "";
				string disabled = currentId == item.Id ? "disabled" : "";
				var childs = GetHtmlTreeSingle(item.Id, hierarchyItems, name, isArabic, selected);
				if (childs != null)
				{
					result += $"<li ><span class='caret'></span> <input class='form-check-input' type = 'radio' name = '{name}' id='{name}_{item.Id}' {isChecked} {disabled} value = '{item.Id}' /> <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> ";
					result += childs;
					result += "</ li >";
				}
				else
				{
					result += $"<li><input class='form-check-input' type = 'radio' name = '{name}' id='{name}_{item.Id}' {isChecked} {disabled} value = '{item.Id}' /> <label class='form-check-label' for='{name}_{item.Id}'>{(isArabic ? item.Name : item.NameEn)}</label> </ li >";
				}
			}
			result += "</ul>";
			return result;
		}
	}
}
