using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PayRate
    {
        [Display(Name = "Pay Code")]
        [Required(ErrorMessage = "A pay code is required.")]
        [StringLength(6, ErrorMessage = "Pay code must be 6 characters or less.")]
        public string PayCode { get; set; }

        public string DisplayName { get; set; }

        [Required(ErrorMessage = "A wage is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Wage must be a positive number.")]
        public decimal Wage { get; set; }

        [Display(Name = "Enabled?")]
        [UIHint("Enabled")]
        public bool Enabled { get; set; }
    }
}
