namespace GameConsoleCatalog.Model
{
    // GameConsoleScenarios - сценарии операций работы с игровыми консолями
    public class GameConsoleScenarios
    {
        private readonly IGameConsoleRepository _gameConsoles;

        public GameConsoleScenarios(IGameConsoleRepository gameConsoles)
        {
            _gameConsoles = gameConsoles;
        }

        // ListAllAsync - метод получения информации о всех игровых консолях в виде списка
        // вход: -
        // выход: список объектов GameConsoleHeader
        public async Task<List<GameConsoleHeader>> ListAllAsync()
        {
            return await _gameConsoles.FetchAllAsync();
        }

        // GetByIdAsync - метод получения данных об игровой консоли
        // вход: числовой id игровой консоли
        // выход: полная информация об игровой консоли
        // исключения: GameConsoleNotFoundException
        public async Task<GameConsole> GetByIdAsync(int id)
        {
            GameConsole? gameConsole = await _gameConsoles.FetchByIdAsync(id);
            if (gameConsole == null)
            {
                throw new GameConsoleNotFoundException(id);
            }
            return gameConsole;
        }

        // AddAsync - метод добавления новой игровой консоли в каталог
        // вход: собранный объект игровой консоли
        // выход: GameConsoleHeader с установленным id
        // исключения: GameConsoleValidationException
        public async Task<GameConsoleHeader> AddAsync(GameConsole console)
        {
            if(console.Header.Id != 0)
            {
                throw new GameConsoleValidationException("not empty id for new game console");
            }
            if (!console.IsValid())
            {
                // консоль не валидная 
                throw new GameConsoleValidationException("invalid console data");
            }
            return await _gameConsoles.SaveAsync(console);
        }

        // RemoveByIdAsync - метод удаления данных об игровой консоли
        // вход: числовой id удаляемой игровой консоли
        // выход: -
        // исключения: GameConsoleNotFoundException
        public async Task RemoveByIdAsync(int id)
        {
            GameConsole? removed = await _gameConsoles.FetchByIdAsync(id);
            if (removed == null)
            {
                throw new GameConsoleNotFoundException(id);
            }
            await _gameConsoles.RemoveAsync(id);
        }
    }
}
