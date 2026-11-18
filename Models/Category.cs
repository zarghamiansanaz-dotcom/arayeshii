using System.ComponentModel.DataAnnotations;

namespace LavazemArayeshi.Models
{
    // جدول گروه محصول
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "وارد کردن عنوان دسته بندی الزامی است")]
        [StringLength(250)]
        [Display(Name = "عنوان دسته بندی")]
        public string CategoryTitle { get; set; }

        // ارتباط یک به چند با محصول
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
