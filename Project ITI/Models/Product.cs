using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_ITI.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [DisplayName("Product Title")]//in ui 
        public string Title { get; set; }//[column]in db

        [Required]
        [Range(1, 100000)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        [Range(0, 1000)]
        public int Quantity { get; set; }

        public string? ImagePath { get; set; }

        [ForeignKey(nameof(Category))]
        [DisplayName("Category")]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }//m/1 //nav prop
    }
}
