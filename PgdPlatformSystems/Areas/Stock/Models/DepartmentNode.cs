namespace PgdPlatformSystems.Areas.Stock.Models
{
    public class DepartmentNode
    {

        public long DepartmentID { get; set; } // رقم الإدارة
        public string DepartmentName { get; set; } // اسم الإدارة
        public int? ParentID { get; set; } // معرف الأب
        public string lvl { get; set; } // مستوى الادارة   
        public int? HR_MJR_ST_ID { get; set; } // مستوى الادارة  
    }
}
