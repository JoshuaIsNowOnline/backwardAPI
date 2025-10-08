using 水果練習.Model;

namespace 水果練習.Dto
{
    public class CartListDto
    {
        public string FruitId { get; set; } = null!;

        public int Quantity { get; set; }

        public string Name { get; set; } = null!;

        public int Price { get; set; }
    }
}
