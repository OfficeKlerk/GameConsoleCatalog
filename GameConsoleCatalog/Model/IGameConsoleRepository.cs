namespace GameConsoleCatalog.Model
{
    // IGameConsoleRepository - интерфейс репозитория для игровых консолей
    public interface IGameConsoleRepository
    {
        // FetchAllAsync - получение списка игровых консолей
        Task<List<GameConsoleHeader>> FetchAllAsync();

        // FetchByIdAsync - получение игровой консоли по id
        // вход: id консоли
        // выход: объект полученной консоли или null, если консоли с таким id нету
        Task<GameConsole?> FetchByIdAsync(int id);

        // SaveAsync - сохранение новой игровой консоли
        // вход: объект добавляемой консоли
        // выход: заголовок добавленной консоли
        Task<GameConsoleHeader> SaveAsync(GameConsole gameConsole);

        // RemoveAsync - удаление игровой консоли по id
        Task RemoveAsync(int id);
    }
}
