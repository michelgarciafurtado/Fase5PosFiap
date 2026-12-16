using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConexaoSolidaria.WebApi.Controllers
{
    [Route("api/doacoes/[controller]")]
    [ApiController]
    public class DoacoesController (IDoacaoUseCase doacaoUseCase): ControllerBase
    {
        private readonly IDoacaoUseCase _doacaoUseCase = doacaoUseCase;

        [HttpGet("porcampanha/{id}")]
        public async Task<IActionResult> ObterDoacoesPorCampanha(Guid id)
        {
            var doacoes = await _doacaoUseCase.ObterDoacoesPorCampanhaAsync(id);
            return Ok();
        }

        [HttpGet("porusuario/{id}")]
        public async Task<IActionResult> ObterDoacoesPorUsuario(Guid id)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CriarDoacao([FromBody] CadastrarDoacaoDto doacao)
        {
            return Ok();
        }
    }
}
