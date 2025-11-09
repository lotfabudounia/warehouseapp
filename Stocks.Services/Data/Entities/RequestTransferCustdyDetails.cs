using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stocks.Services.Data.Entities
{
    public class RequestTransferCustdyDetails
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("RequestTransferCustdyMaster")]
        [Display(Name = "")]
        public int MasterID { get; set; }

        [Required]
        [ForeignKey("RequestTransferCustdyDetailsStatus")]
        [Display(Name = "حالة الصنف")]
        public int StatusID { get; set; }

        [Required]
        [ForeignKey("Custdy")]
        [Display(Name = "العهدة")]
        public int CustdyID { get; set; }

        [Required]
        [ForeignKey("ReasonsTransfer")]
        [Display(Name = "سبب نقل العهدة")]
        public int ReasonsTransferID { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }

        [Display(Name = "ModifiedDate")]
        public DateTime ModifiedDate { get; set; }

        [StringLength(50)]
        [Display(Name = "ModifiedBy")]
        public string ModifiedBy { get; set; }


        public RequestTransferCustdyMaster RequestTransferCustdyMaster { get; set; }
        public ReasonsTransfer ReasonsTransfer { get; set; }
        public Custdy Custdy { get; set; }
        public RequestTransferCustdyDetailsStatus RequestTransferCustdyDetailsStatus { get; set; }
    }
}
