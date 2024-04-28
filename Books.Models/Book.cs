using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Books.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [DisplayName("Book Name")]
        public string BookName { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [DisplayName("Publish Year")]
        public int PublishYear { get; set; }

        [Required]
        public int BookQuantity { get; set; }

        public int CategoryId { get; set; }

        [ValidateNever]
        public Category Category { get; set; }

        [ValidateNever]
        public string Image { get; set; }

    }
}
