using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class VehiclesDecisionCivilCommittee
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "رقم الطلب")]
        [ForeignKey("VehicleRequestMaster")]
        public long VehicleRequestMasterID { get; set; }


        [Display(Name = "رقم عضو اللجنة")]
        [ForeignKey("VehiclesCivilCommittees")]
        public long VehiclesCivilCommitteeID { get; set; }

        [Display(Name = "قبول")]
        public bool Approved { get; set; }

        [Display(Name = "رفض")]
        public bool Reject { get; set; }

        [Display(Name = "تحويل الطلب للجهاز الرئيسي")]
        public string ReasonReject { get; set; }
          
        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }


        public VehicleRequestMaster VehicleRequestMaster { get; set; }
        public VehiclesCivilCommittee VehiclesCivilCommittees { get; set; }
    }
}
