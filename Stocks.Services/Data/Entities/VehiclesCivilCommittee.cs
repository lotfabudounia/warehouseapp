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
    public class VehiclesCivilCommittee
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "هوية مقدم الطلب")]
        public string NationalID { get; set; }

        [Display(Name = "إسم مقدم الطلب")]
        public string FullName { get; set; }

        [Display(Name = "رتبة مقدم الطلب")]
        public int LevelID { get; set; }

        [Display(Name = "وظيفة عضو اللجنة")]
        [ForeignKey("VehiclesCivilCommitteeFrom")]
        public int VehiclesCivilCommitteeFromID { get; set; }

        [Display(Name = "رتبة مقدم الطلب")]
        public string LevelName { get; set; }

        [Display(Name = "المنطقة")]
        public int MJR_ST_ID { get; set; }

        [Display(Name = "المنطقة")]
        public string MJR_ST_NAME { get; set; }

        [Display(Name = "فعال")]
        public bool Active { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }


        public VehiclesCivilCommitteeFrom VehiclesCivilCommitteeFrom { get; set; }
    }
}
