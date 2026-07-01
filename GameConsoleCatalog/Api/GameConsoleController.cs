using GameConsoleCatalog.Model;
using Microsoft.AspNetCore.Mvc;

namespace GameConsoleCatalog.Api
{
    [Route("api/game-console")]
    [ApiController]
    public class GameConsoleController : ControllerBase
    {
        private readonly GameConsoleScenarios _gameConsoleScenarios;

        public GameConsoleController(GameConsoleScenarios gameConsoleScenarios)
        {
            _gameConsoleScenarios = gameConsoleScenarios;
        }

        // GET /api/game-console
        [HttpGet]
        public async Task<List<GameConsoleHeader>> ListAllAsync()
        {
            return await _gameConsoleScenarios.ListAllAsync();
        }

        // GET /api/game-console/{id}
        [HttpGet("{id:int}")]
        public async Task GetAsync(int id)
        {
            try
            {
                GameConsole gameConsole = await _gameConsoleScenarios.GetByIdAsync(id);
                // вернем успешный результат (200)
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                await HttpContext.Response.WriteAsJsonAsync(gameConsole);
            }
            catch (GameConsoleNotFoundException ex)
            {
                // вернуть сообщение с ошибкой не найденной консоли (404)
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                ErrorMessage error = new ErrorMessage(Type: ex.GetType().Name, Message: ex.Message);
                await HttpContext.Response.WriteAsJsonAsync(error);
            }
        }

        // POST /api/game-console
        [HttpPost]
        public async Task AddAsync(GameConsole gameConsole)
        {
            try
            {
                GameConsoleHeader consoleHeader = await _gameConsoleScenarios.AddAsync(gameConsole);
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                await HttpContext.Response.WriteAsJsonAsync(consoleHeader);
            }
            catch (GameConsoleValidationException ex)
            {
                // вернуть сообщение с ошибкой невалидной консоли (400)
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                ErrorMessage error = new ErrorMessage(Type: ex.GetType().Name, Message: ex.Message);
                await HttpContext.Response.WriteAsJsonAsync(error);
            }
        }

        // DELETE /api/game-console/{id}
        [HttpDelete("{id:int}")]
        public async Task RemoveAsync(int id)
        {
            try
            {
                await _gameConsoleScenarios.RemoveByIdAsync(id);
                HttpContext.Response.StatusCode = StatusCodes.Status204NoContent;
            }
            catch (GameConsoleNotFoundException ex)
            {
                // вернуть сообщение с ошибкой не найденной консоли (404)
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                ErrorMessage error = new ErrorMessage(Type: ex.GetType().Name, Message: ex.Message);
                await HttpContext.Response.WriteAsJsonAsync(error);
            }
        }
    }
}