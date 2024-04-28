using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Models.ViewModels
{
    public class AccountVM
    {

        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; } = new ApplicationUser();

        public Password Password { get; set; } = new Password();

    }
}
