using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Project_ITI.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [DisplayName("Category Name")]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
