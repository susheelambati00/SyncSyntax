using System.ComponentModel.DataAnnotations;

namespace SyncySntax.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "The category is Required")]
        [MaxLength(100, ErrorMessage = "Category name cannont be exceed 100 characters")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public ICollection<Post> Posts { get; set; }

    }
}
