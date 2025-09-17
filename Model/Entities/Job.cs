using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Job
    {
        [Required(ErrorMessage = "A Job # is required.")]
        [Display(Name = "Job #")]
        public int JobID { get; set; }

        [Required(ErrorMessage = "A description is required.")]
        [MaxLength(20, ErrorMessage = "Description must be 20 characters or less.")]
        public string Description { get; set; }

        [Display(Name = "Enabled?")]
        [UIHint("Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "A department is required.")]
        public int? DepartmentNo { get; set; }

        public string Department { get; set; }

        public string ClockList { get; set; }

        public string UpdateList { get; set; }

        [Display(Name = "Job Key Number")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? FKeyNo { get; set; }

        [Display(Name = "Location")]
        [Required(ErrorMessage = "A location is required.")]
        public int? LocationId { get; set; }

        public string Location { get; set; }
    }
}
