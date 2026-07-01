using GameConsoleCatalog.Model;

namespace GameConsoleCatalog.Stub
{
    // GameConsoleRepositoryStub - заглушка для хранилища игровых консолей
    public class GameConsoleRepositoryStub : IGameConsoleRepository
    {
        private static List<GameConsole> gameConsoles = new List<GameConsole>()
        {
            new GameConsole()
            {
                Header = new GameConsoleHeader() {Id = 1, Title = "Play Station 5", ProducerCountryName = "China", Price = 30000, ReleaseYear = 2015},
                Brand = new Brand() {Name = "PlayStation", WebSiteUrl = "https://www.playstation.com/ru-ua/"},
                Properties = new GameConsoleProperties()
                {
                    RAM = 16196,
                    ConsoleType = ConsoleType.Stationary,
                    DiskSize = 825,
                    Weight = 4500
                }
            },
             new GameConsole()
            {
                Header = new GameConsoleHeader() {Id = 2, Title = "PlayStation Portable", ProducerCountryName = "China", Price = 14800, ReleaseYear = 2007},
                Brand = new Brand() {Name = "PlayStation", WebSiteUrl = "https://www.playstation.com/ru-ua/"},
                Properties = new GameConsoleProperties()
                {
                    RAM = 512,
                    ConsoleType = ConsoleType.Portable,
                    DiskSize = 16,
                    Weight = 560
                }
            },
        };
        private static int nextId = 3;

        public async Task<List<GameConsoleHeader>> FetchAllAsync()
        {
            return await Task.FromResult(gameConsoles.Select(gc => gc.Header).ToList());
        }

        public async Task<GameConsole?> FetchByIdAsync(int id)
        {
            return await Task.FromResult(gameConsoles.FirstOrDefault(gc => gc.Header.Id == id));
        }

        public async Task RemoveAsync(int id)
        {
            GameConsole? removed = await FetchByIdAsync(id);
            if (removed != null)
            {
                gameConsoles.Remove(removed);
            }
        }

        public async Task<GameConsoleHeader> SaveAsync(GameConsole gameConsole)
        {
            gameConsole.Header.Id = nextId++;
            gameConsoles.Add(gameConsole);
            return await Task.FromResult(gameConsole.Header);
        }
    }
}
