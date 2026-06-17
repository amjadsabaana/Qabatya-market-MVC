namespace Qabatya_market.Models
{
    public class Category
    {

        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        List<Product> Products { get; set; }


    }
}
