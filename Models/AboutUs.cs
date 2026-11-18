using System.ComponentModel.DataAnnotations;

namespace LavazemArayeshi.Models
{
    // جدول درباره ما
    public class AboutUs
    {
        [Key]
        public int AboutUsId { get; set; }

        [Required(ErrorMessage = "وارد کردن شماره تلفن الزامی است")]
        [Display(Name = "تلفن ثابت")]
        public long Tell { get; set; }

        [Required(ErrorMessage = "وارد کردن آدرس الزامی است")]
        [StringLength(300)]
        [Display(Name = "آدرس")]
        public string Address { get; set; }

        [Display(Name = "متن درباره ما")]
        public string Description { get; set; }
    }
}
