using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Location
    {
        [Display(Name = "Location #")]
        public int LocationID { get; set; }

        [Display(Name = "Location Name")]
        [Required(ErrorMessage = "Location name is required.")]
        [MaxLength(20, ErrorMessage = "Location name must be 20 characters or less.")]
        public string LocationName { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(20, ErrorMessage = "Description must be 100 characters or less.")]
        public string Description { get; set; }
    }
}
