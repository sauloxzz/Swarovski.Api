using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swarovski.Api.Services;

namespace Swarovski.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultoriaController : ControllerBase
    {
        private readonly ConsultoriaService _consultoriaService;

        public ConsultoriaController(ConsultoriaService consultoriaService)
        {
            _consultoriaService = consultoriaService;
        }

        [HttpPost]
        public async Task<IActionResult> ConsultarConsultoria([FromBody] string pergunta)
        {
            try
            {
                // Aqui você pode chamar o serviço de consultoria para obter a resposta
                // Por exemplo:
                var resposta = await _consultoriaService.ConsultarConsultoriaAsync(pergunta);
                // var resposta =  "Resposta de exemplo para a pergunta: " + pergunta; // Substitua isso pela lógica real
                return Ok(resposta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro ao consultar a consultoria", erro = ex.Message });
            }
        }
    }
}
