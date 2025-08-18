using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Supervisor
    {
        [Display(Name = "Employee")]
        [Required(ErrorMessage = "An employee is required.")]
        public int EmplNo { get; set; }

        private string _fullName;

        [Display(Name = "Full Name")]
        public string FullName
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
    }
}
