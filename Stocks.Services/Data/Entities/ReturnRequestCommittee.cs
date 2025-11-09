using System; 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace Stocks.Services.Data.Entities
{
    public class ReturnRequestCommittee
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "الإسم")]
        public string Name { get; set; }

        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }

        [Display(Name = "رقم الجوال")]
        public string Mobail { get; set; }

        [ForeignKey("ReturnRequestMasters")]
        public int ReturnRequestMastersID { get; set; }

        [Display(Name = "موافقة")]
        public Boolean Approved { get; set; }

        [Display(Name = "رفض")]
        public Boolean Rejected { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonRejected { get; set; }

        [Display(Name = "ActionDate")]
        public DateTime ActionDate { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }


        public ReturnRequestMaster ReturnRequestMasters { get; set; } 
    }
}
