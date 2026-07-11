namespace GamerStore2.Models
{
    public class Product
    {
        public int Id { get; set; }

        // Име (напр. "Logitech G Pro")
        public string Name { get; set; }

        // Категория ("Мишки", "Клавиатури", "Слушалки", "Падове")
        public string Category { get; set; }

        // Цена
        public decimal Price { get; set; }

        // Характеристики (напр. "16000 DPI" или "Червени суичове")
        public string? Description { get; set; }

        // Снимка в сайта
        public string? ImageUrl { get; set; }
    }
}
