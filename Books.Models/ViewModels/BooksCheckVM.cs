using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Models.ViewModels
{
    public class BooksCheckVM
    {

        [ValidateNever]
        public Book Book { get; set; }

        public BooksCheck BookCheck { get; set; } = new BooksCheck();

        public bool IsChecked { get; set; }

    }
}
