using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class VehicleRequestDetails
    {
        [Key]
        public long Id { get; set; }
         
        [ForeignKey("VehicleRequestMaster")]
        public long VehicleRequestMasterId { get; set; }

        [Display(Name = "النوع")]
        [ForeignKey("CategoryCars")]
        public int CategoryCarsId { get; set; }

        [Display(Name = "النوع")]
        [ForeignKey("CarsCompany")]
        public int CarCompanyId { get; set; }


        [Display(Name = "السيارة")]
        [ForeignKey("Items")]
        public long? ItemId { get; set; }

        [Display(Name = "السيارة")]
        [ForeignKey("Cars")]
        public int? CarId { get; set; }



        [Display(Name = "الكمية")]  
        public long Quantity { get; set; }

        [Display(Name = "الكمية الموافق عليها")]
        public long QuantityApproved { get; set; }

        [Display(Name = "الحالة")]
        [ForeignKey("RequestStatusDetails")]
        public int VehicleRequestDetailsStatusID { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [Display(Name = "المستلم")]
        public long? NationalIDRecipient { get; set; }
        [Display(Name = "النوع")]
        [ForeignKey("VehicleUseTypes")]
        public int? TypeOfUseID { get; set; }



        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

        public VehicleRequestMaster VehicleRequestMaster { get; set; }
        public CategoryCars CategoryCars { get; set; }
        public CarsCompany CarsCompany { get; set; }
        public Cars Cars { get; set; }
        public Items Items { get; set; }
        public RequestStatusDetail RequestStatusDetails { get; set; }
        public VehicleUseType VehicleUseTypes { get; set; }

    }
}
