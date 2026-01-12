namespace MVC_SHOP.Models
{
    public class Card : BaseModel
    {
        public string ImageURL { get; set; }
        public string Title { get; set; }
        public int NewPrice { get; set; }
        public int OldPrice { get; set; }
    }
}
