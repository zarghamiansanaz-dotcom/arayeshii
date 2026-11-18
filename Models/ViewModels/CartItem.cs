namespace LavazemArayeshi.Models.ViewModels
{
    // یک ردیف از سبد خرید (فقط در Session نگه داری می‌شود)
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }

        public int TotalPrice => Price * Quantity;
    }
}
