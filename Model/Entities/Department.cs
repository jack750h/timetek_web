using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Department
    {
        [Display(Name = "Dep. #")]
        public int DepartmentNo { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "A description is required.")]
        [MaxLength(20, ErrorMessage = "Description must be 20 characters or less.")]
        public string Descript { get; set; }

        [Display(Name = "Enabled?")]
        [UIHint("Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Job Key #")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? FKeyNo { get; set; }
    }
}
