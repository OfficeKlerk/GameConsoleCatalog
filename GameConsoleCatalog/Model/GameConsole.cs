namespace GameConsoleCatalog.Model
{
    // GameConsole - класс, описывающий игровую консоль
    public class GameConsole
    {
        // Header - заголовок с информацией об игровой консоли
        public GameConsoleHeader Header { get; set; } = new();

        // Brand - производитель (NOT NULL)
        public Brand Brand { get; set; } = new();

        // GameConsoleProperties - характеристики игровой консоли
        public GameConsoleProperties Properties { get; set; } = new();

        public GameConsole() { }

        // IsValid - метод валидации игровой консоли
        public bool IsValid()
        {
            return Header.IsValid() && Brand.IsValid() && Properties.IsValid();
        }
    }
}
