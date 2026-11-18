using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavazemArayeshi.Models
{
    // جدول محصول
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "انتخاب دسته بندی الزامی است")]
        [Display(Name = "دسته بندی")]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        [Required(ErrorMessage = "وارد کردن عنوان محصول الزامی است")]
        [StringLength(250)]
        [Display(Name = "عنوان محصول")]
        public string Title { get; set; }

        [Required(ErrorMessage = "وارد کردن توضیح کوتاه الزامی است")]
        [StringLength(250)]
        [Display(Name = "توضیح کوتاه")]
        public string ShortDescription { get; set; }

        [Required(ErrorMessage = "وارد کردن توضیحات کامل الزامی است")]
        [Display(Name = "توضیحات کامل")]
        public string Text { get; set; }

        [Display(Name = "تعداد بازدید")]
        public int Visit { get; set; } = 0;

        [Required(ErrorMessage = "وارد کردن قیمت الزامی است")]
        [Display(Name = "قیمت (تومان)")]
        [Range(0, int.MaxValue, ErrorMessage = "قیمت نمی تواند منفی باشد")]
        public int Price { get; set; }

        [Required(ErrorMessage = "وارد کردن موجودی الزامی است")]
        [Display(Name = "موجودی انبار")]
        [Range(0, int.MaxValue, ErrorMessage = "موجودی نمی تواند منفی باشد")]
        public int Count { get; set; }

        [StringLength(250)]
        [Display(Name = "تصویر محصول")]
        public string Image { get; set; }

        [Display(Name = "نمایش در اسلایدر")]
        public bool ShowSlider { get; set; }

        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        // ارتباط یک به چند با نظرات
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}
