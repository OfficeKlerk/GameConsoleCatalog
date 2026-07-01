namespace GameConsoleCatalog.Model
{
    // Классы исключений модели

    // GameConsoleNotFoundException - исключение не найденного объекта игровой консоли
    public class GameConsoleNotFoundException : ApplicationException
    {
        public GameConsoleNotFoundException(int id) : base($"console with id '{id}' not found") { }
    }

    // GameConsoleValidationException - ошибка валидации объекта игровой консоли
    public class GameConsoleValidationException : ApplicationException
    {
        public GameConsoleValidationException(string details) : base($"game console is invalid: {details}") { }
    }
}
