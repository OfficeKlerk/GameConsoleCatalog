namespace GameConsoleCatalog.Model
{
    // GameConsoleHeader - класс, описывающий заголовок (краткая информация) игровой консоли
    public class GameConsoleHeader
    {
        // Id - уникальный идентификатор игровой консоли в системе
        // значение для новых записей присваивается хранилищем
        public int Id { get; set; }

        // Title - наименование игровой консоли
        public string Title { get; set; } = string.Empty;

        // ProducerCountryName - наименование страны-производителя
        public string ProducerCountryName { get; set; } = string.Empty;

        // Price - стоимость игровой консоли
        public decimal Price  { get; set; }

        // ReleaseYear - год релиза
        public int ReleaseYear { get; set; }

        public GameConsoleHeader() { }

        public bool IsValid()
        {
            // валидация id
            if (Id < 0)
            {
                return false;
            }
            // наименование игровой консоли
            if (string.IsNullOrEmpty(Title))
            {
                return false;
            }
            // наименование страны производителя
            if (string.IsNullOrEmpty(ProducerCountryName))
            {
                return false;
            }
            //  цена
            if (Price < 0)
            {
                return false;
            }
            // год релиза
            if (ReleaseYear <= 1900)
            {
                return false;
            }
            return true;
        }
    }
}
