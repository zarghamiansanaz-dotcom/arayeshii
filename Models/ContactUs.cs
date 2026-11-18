using System.ComponentModel.DataAnnotations;

namespace LavazemArayeshi.Models
{
    // جدول تماس با ما
    public class ContactUs
    {
        [Key]
        public int ContactId { get; set; }

        [Required(ErrorMessage = "وارد کردن شماره تلفن الزامی است")]
        [Display(Name = "تلفن ثابت")]
        public long Tell { get; set; }

        [Required(ErrorMessage = "وارد کردن شماره موبایل الزامی است")]
        [StringLength(20)]
        [Display(Name = "موبایل")]
        public string Mobile { get; set; }
    }
}
