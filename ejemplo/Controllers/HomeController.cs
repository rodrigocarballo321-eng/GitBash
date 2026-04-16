using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiSaludo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaludoController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Hola, bienvenido a mi primera Web API en C#";
        }
    }
}