using Microsoft.Identity.Client;
using Swarovski.Api.Interfaces;
using Swarovski.Api.Service;

namespace Swarovski.Api.Services
{
    public class ConsultoriaService
    {
        private readonly ContentSafetyService _contentSafetyService;

        public ConsultoriaService(ContentSafetyService contentSafetyService)
        {
            _contentSafetyService = contentSafetyService;
        }
           public async Task<string> ConsultarConsultoriaAsync(string pergunta)
        {
            return await _contentSafetyService.ValidateTextAsync(pergunta);
        } 
    }
}
