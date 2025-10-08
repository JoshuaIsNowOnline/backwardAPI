namespace 水果練習.Dto
{
    public class FruitCreateDto
    {
        public string Id { get; set; } = null!;

        public string Name { get; set; } = null!;

        public int Price { get; set; }

        public int Quantity { get; set; }
    }
}
