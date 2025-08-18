using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public enum UserRole
    {
        [Display(Name = "Admin")]
        Admin = 1,
        [Display(Name = "Read / Write")]
        ReadWrite = 2,
        [Display(Name = "Read Only")]
        ReadOnly = 3
    }
}
