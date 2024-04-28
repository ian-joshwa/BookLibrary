using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Models
{
    public class BooksCheck
    {

        [Key]
        public int Id { get; set; }

        public int BookId { get; set; }

        [ValidateNever]
        public Book Book { get; set; }


        [ValidateNever]
        public string ApplicationUserId { get; set; }

        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        [ValidateNever]
        public int CheckedInDate { get; set; }

        [ValidateNever]
        public int ExpectedCheckoutDate { get; set; }

        public int? ActualCheckoutDate { get; set; }


    }
}
