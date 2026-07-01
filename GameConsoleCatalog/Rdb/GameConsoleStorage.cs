using GameConsoleCatalog.Model;
using Microsoft.EntityFrameworkCore;

namespace GameConsoleCatalog.Rdb
{
    // GameConsoleStorage - rdb-хранилище игровых консолей
    public class GameConsoleStorage : IGameConsoleRepository
    {
        private readonly ApplicationDbContext _db;

        public GameConsoleStorage(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<GameConsoleHeader>> FetchAllAsync()
        {
            List<DbGameConsole> dbGameConsoles = await _db.GameConsoles.ToListAsync();
            return dbGameConsoles.Select(BuildGameConsoleHeader).ToList();
        }

        public async Task<GameConsole?> FetchByIdAsync(int id)
        {
            DbGameConsole? dbGameConsole = await _db.GameConsoles.FirstOrDefaultAsync(gc => gc.Id == id);
            if (dbGameConsole == null)
            {
                return null;
            }
            return BuildGameConsole(dbGameConsole);
        }

        public async Task RemoveAsync(int id)
        {
            DbGameConsole? removed = await _db.GameConsoles.FirstOrDefaultAsync(gc => gc.Id == id);
            if (removed != null)
            {
                _db.GameConsoles.Remove(removed);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<GameConsoleHeader> SaveAsync(GameConsole gameConsole)
        {
            DbGameConsole dbGameConsole = UnpackGameConsole(gameConsole);
            await _db.GameConsoles.AddAsync(dbGameConsole);
            await _db.SaveChangesAsync();
            return BuildGameConsoleHeader(dbGameConsole);
        }

        // вспомогательные методы для маппинга сущностей модели и сущности БД
        private DbGameConsole UnpackGameConsole(GameConsole gameConsole)
        {
            return new DbGameConsole()
            {
                Id = gameConsole.Header.Id,
                Title = gameConsole.Header.Title,
                ProducerCountryName = gameConsole.Header.ProducerCountryName,
                Price = gameConsole.Header.Price,
                ReleaseYear = gameConsole.Header.ReleaseYear,
                BrandName = gameConsole.Brand.Name,
                BrandWebSiteUrl = gameConsole.Brand.WebSiteUrl,
                RAM = gameConsole.Properties.RAM,
                ConsoleType = (int)gameConsole.Properties.ConsoleType,
                DiskSize = gameConsole.Properties.DiskSize,
                Weight = gameConsole.Properties.Weight
            };
        }

        private GameConsole BuildGameConsole(DbGameConsole dbGameConsole)
        {
            return new GameConsole()
            {
                Header = BuildGameConsoleHeader(dbGameConsole),
                Brand = BuildGameConsoleBrand(dbGameConsole),
                Properties = BuildGameConsoleProperties(dbGameConsole)
            };
        }

        private GameConsoleHeader BuildGameConsoleHeader(DbGameConsole dbGameConsole)
        {
            return new GameConsoleHeader()
            {
                Id = dbGameConsole.Id,
                Title = dbGameConsole.Title,
                ProducerCountryName = dbGameConsole.ProducerCountryName,
                Price = dbGameConsole.Price,
                ReleaseYear = dbGameConsole.ReleaseYear
            };
        }

        private Brand BuildGameConsoleBrand(DbGameConsole dbGameConsole)
        {
            return new Brand()
            {
                Name = dbGameConsole.BrandName,
                WebSiteUrl = dbGameConsole.BrandWebSiteUrl
            };
        }

        private GameConsoleProperties BuildGameConsoleProperties(DbGameConsole dbGameConsole)
        {
            return new GameConsoleProperties()
            {
                RAM = dbGameConsole.RAM,
                ConsoleType = (ConsoleType)dbGameConsole.ConsoleType,
                DiskSize = dbGameConsole.DiskSize,
                Weight = dbGameConsole.Weight
            };
        }
    }
}
