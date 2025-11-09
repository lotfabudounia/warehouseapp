using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
   public class FAQ
    {
        [Key]
        public int Id { get; set; }
        [Display(Name ="QuestionAr")]
        public string QuestionAr { get; set; }
        [Display(Name = "QuestionEn")]
        public string QuestionEn { get; set; }
        [Display(Name = "AnswerAr")]
        public string AnswerAr { get; set; }
        [Display(Name = "AnswerEn")]
        public string AnswerEn { get; set; }
        [Display(Name = "IsActive")]
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }

        [Display(Name = "ApplicationId")]
        [ForeignKey("Applications")]
        public int ApplicationId { get; set; }

        public Nullable<System.DateTime> UpdatedOn { get; set; }

        public Application Applications { get; set; }
    }
}
