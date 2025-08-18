using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Card
    {
        [Display(Name = "Card #")]
        [Required(ErrorMessage = "Card number is required.")]
        [Range(1, 65536, ErrorMessage = "Card number must be between 1 and 65536.")]
        public int? CardNumber { get; set; }

        [Display(Name = "Employee")]
        [Required(ErrorMessage = "Employee is required.")]
        public int? EmployeeID { get; set; }

        private string _fullName;

        [Display(Name = "Employee")]
        public string EmployeeName
        {
            get
            {
                return _fullName?.Replace(",", ", ");
            }
            set
            {
                _fullName = value;
            }
        }

        [Display(Name = "Facility")]
        [DisplayFormat(NullDisplayText = "N/A")]
        [Range(1, 255, ErrorMessage = "Facility must be between 1 and 255.")]
        public int? Facility { get; set; }
    }
}
