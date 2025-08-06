using Microsoft.AspNetCore.Mvc;

namespace DevFreela.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            // Lógica para retornar skills
            return Ok(new { message = "Skills listadas com sucesso!" });
        }
    }
}
