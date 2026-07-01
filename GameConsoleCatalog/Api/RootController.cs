using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameConsoleCatalog.Api
{
    [Route("api")]
    [ApiController]
    public class RootController : ControllerBase
    {
        // GET /api
        [HttpGet]
        public StringMessage Index() {
            return new StringMessage(Message: $"server is running on {HttpContext.Request.Host}");
        }

        // GET /api/ping
        [HttpGet("ping")]
        public StringMessage Ping()
        {
            return new StringMessage(Message: "pong");
        }
    }
}
