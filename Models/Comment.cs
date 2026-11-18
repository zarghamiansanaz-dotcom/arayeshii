using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavazemArayeshi.Models
{
    // جدول نظرات
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }

        [Required]
        [Display(Name = "محصول")]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; }

        [Required(ErrorMessage = "وارد کردن نام الزامی است")]
        [StringLength(150)]
        [Display(Name = "نام")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن ایمیل الزامی است")]
        [StringLength(200)]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Required(ErrorMessage = "متن دیدگاه نمی تواند خالی باشد")]
        [StringLength(500)]
        [Display(Name = "متن دیدگاه")]
        public string CommentText { get; set; }

        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        [Display(Name = "تایید شده")]
        public bool IsConfirmed { get; set; } = false;
    }
}
