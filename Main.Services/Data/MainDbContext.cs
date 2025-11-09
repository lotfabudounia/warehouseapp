using Main.Services.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Main.Services.Data
{
    public class MainDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public MainDbContext(DbContextOptions<MainDbContext> options)
            : base(options)
        {
        }

        public DbSet<FAQ> FAQs { get; set; }
        public DbSet<SupportContact> SupportContacts { get; set; }
        public DbSet<Job> Jobs { get; set; }
		public DbSet<HierarchyItem> HierarchyItems { get; set; }
		public DbSet<MenuItem> MenuItems { get; set; }
		public DbSet<LKUnit> LKUnits { get; set; }
		public DbSet<LKExternalUnit> LKExternalUnits { get; set; }
		public DbSet<Permission> Permissions { get; set; }
		public DbSet<Module> Modules { get; set; }
		public DbSet<Application> Applications { get; set; }
		public DbSet<RolePermission> AspNetRolePermission { get; set; }
       //public DbSet<ApplicationUserRole> ApplicationUserRoles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AuditCategory> AuditCategorys { get; set; }
        public DbSet<Verify> Verifys { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            this.SeedLookups(builder);
        }

        private void SeedLookups(ModelBuilder builder)
        {
            List<LKUnit> lKunits = new List<LKUnit>();
            lKunits.Add(new LKUnit { Id = 1, Name = "الادارة العامة", NameEn = "الادارة العامة", Order = 1 });
            lKunits.Add(new LKUnit { Id = 2, Name = "الإدارة العامة للسجون", NameEn = "الإدارة العامة للسجون", Order = 2 });
            lKunits.Add(new LKUnit { Id = 3, Name = "الإدارة العامة للشرطة", NameEn = "الإدارة العامة للشرطة", Order = 3 });
            builder.Entity<LKUnit>().HasData(lKunits);


            List<HierarchyItem> lKHierarchyItems = new List<HierarchyItem>();
            lKHierarchyItems.Add(new HierarchyItem { Id = 1, Name = "القيادة العامة", NameEn = "General Command", IsActive = true, ParantId = 0, TypeId = 1 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 2, Name = "ادارة المصنفات", NameEn = "Workbook Management", IsActive = true, ParantId = 1, TypeId = 1 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 3, Name = "ادارة النظم", NameEn = "Systems Management", IsActive = true, ParantId = 1, TypeId = 1 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 4, Name = "ادارة الافراد", NameEn = "Department of Human Resources", IsActive = true, ParantId = 1, TypeId = 1 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 5, Name = "فرع تقنية المعلومات", NameEn = "Information Technology Branch", IsActive = true, ParantId = 3, TypeId = 1 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 6, Name = "فرع التعبئه", NameEn = "Packing Branch", IsActive = true, ParantId = 0, TypeId = 4 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 7, Name = "فرع المصنفات", NameEn = "Works branch", IsActive = true, ParantId = 0, TypeId = 2 });
            lKHierarchyItems.Add(new HierarchyItem { Id = 8, Name = "فرع رقم 3", NameEn = "Branch No. 3", IsActive = true, ParantId = 0, TypeId = 2 });
            builder.Entity<HierarchyItem>().HasData(lKHierarchyItems);


            List<LKExternalUnit> lKExternalunits = new List<LKExternalUnit>();
            lKExternalunits.Add(new LKExternalUnit { Id = 1, Name = "الدفاع المدني", NameEn = "Civil Defense", Order = 1 });
            lKExternalunits.Add(new LKExternalUnit { Id = 2, Name = "الاسعاف", NameEn = "Ambulance", Order = 2 });
            lKExternalunits.Add(new LKExternalUnit { Id = 3, Name = "الشرطة", NameEn = "Police", Order = 3 });
            builder.Entity<LKExternalUnit>().HasData(lKExternalunits);

            List<AuditCategory> AuditCategorys = new List<AuditCategory>();
            AuditCategorys.Add(new AuditCategory { ID = 1, ActionName = "اضافة معاملة", TableName = "dbo.Treatment", ActionNameEn = "Add Treatment", ActionCode = "AddTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 2, ActionName = "تعديل معاملة", TableName = "dbo.Treatment", ActionNameEn = "Edit Treatment", ActionCode = "EditTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 3, ActionName = "حذف معاملة", TableName = "dbo.Treatment", ActionNameEn = "Delete Treatment", ActionCode = "DeleteTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 4, ActionName = "اضافة مرفق", TableName = "dbo.Attachment", ActionNameEn = "Add Treatment Attachment", ActionCode = "AddTreatmentAttachment" });
            AuditCategorys.Add(new AuditCategory { ID = 5, ActionName = "تعديل مرفق", TableName = "dbo.Attachment", ActionNameEn = "Edit Treatment Attachment", ActionCode = "EditTreatmentAttachment" });
            AuditCategorys.Add(new AuditCategory { ID = 6, ActionName = "حذف مرفق", TableName = "dbo.Attachment", ActionNameEn = "Delete Treatment Attachment", ActionCode = "DeleteTreatmentAttachment" });
            AuditCategorys.Add(new AuditCategory { ID = 7, ActionName = "دخول مستخدم", TableName = null, ActionNameEn = "User Login", ActionCode = "UserLogin" });
            AuditCategorys.Add(new AuditCategory { ID = 8, ActionName = "خروج مستخدم", TableName = null, ActionNameEn = "User Logout", ActionCode = "UserLogout" });
            AuditCategorys.Add(new AuditCategory { ID = 9, ActionName = "عرض تفاصيل معاملة", TableName = "dbo.Treatment", ActionNameEn = "View Treatment Details", ActionCode = "ViewTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 10, ActionName = "مراجعة معاملة", TableName = "dbo.Treatment", ActionNameEn = "Treatment Review", ActionCode = "ViewTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 11, ActionName = "اعتماد معاملة", TableName = "dbo.Treatment", ActionNameEn = "Treatment Approval", ActionCode = "ViewTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 12, ActionName = "رفض معاملة", TableName = "dbo.Treatment", ActionNameEn = "Treatment Rejection", ActionCode = "ViewTreatment" });
            AuditCategorys.Add(new AuditCategory { ID = 13, ActionName = "طلب تعديل بيانات معاملة", TableName = "dbo.Treatment", ActionNameEn = "Treatment Update Request", ActionCode = "ViewTreatment" });
            builder.Entity<AuditCategory>().HasData(AuditCategorys);
        }
    }
}
