using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Account
    {
        [Display(Name = "Acc. #")]
        public int AccountID { get; set; }

        [Required]
        public string Username { get; set; }
        public string Password { get; set; }

        [Required]
        public int LocationID { get; set; }

        [Display(Name = "Location")]
        public string LocationName { get; set; }

        [Required]
        public UserRole Role { get; set; }

        [Display(Name = "Last Logged In")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public DateTime? LastLoggedIn { get; set; }
    }
}
