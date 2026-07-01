using GameConsoleCatalog.Model;

namespace GameConsoleCatalog.Rdb
{
    // DbGameConsole - сущность, отображающая таблицу игровых консолей
    public class DbGameConsole
    {
        // Id - первичный ключ с автоинкрементом
        public int Id { get; set; }

        // Title - наименование игровой консоли
        public string Title { get; set; } = string.Empty;

        // ProducerCountryName - наименование страны-производителя
        public string ProducerCountryName { get; set; } = string.Empty;

        // Price - стоимость игровой консоли
        public decimal Price { get; set; }

        // ReleaseYear - год релиза
        public int ReleaseYear { get; set; }

        // BrandName - наименование производителя (уникальное)
        public string BrandName { get; set; } = string.Empty;

        // BrandWebSiteUrl - ссылка на сайт производителя
        public string? BrandWebSiteUrl { get; set; }

        // RAM - объем ОЗУ в МБ
        public int RAM { get; set; }

        // ConsoleType - тип приставки
        public int ConsoleType { get; set; }

        // DiskSize - объем встроенной памяти в ГБ
        public int DiskSize { get; set; }

        // Weight - вес в г
        public int Weight { get; set; }

        public DbGameConsole() { }
    }
}
