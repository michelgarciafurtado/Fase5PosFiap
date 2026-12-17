using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConexaoSolidaria.WebApi.Controllers
{
    [Route("api/doacoes/[controller]")]
    [Authorize(Roles = "Doador, GestorONG")]
    [ApiController]
    public class DoacoesController (IDoacaoUseCase doacaoUseCase): ControllerBase
    {
        private readonly IDoacaoUseCase _doacaoUseCase = doacaoUseCase;

        [HttpGet("porcampanha/{id}")]
        [Authorize(Roles = "GestorONG")]
        public async Task<IActionResult> ObterDoacoesPorCampanha(Guid id)
        {
            var doacoes = await _doacaoUseCase.ObterDoacoesPorCampanhaAsync(id);
            return Ok(doacoes);
        }

        [HttpGet("porusuario/{id}")]
        [Authorize(Roles = "GestorONG")]
        public async Task<IActionResult> ObterDoacoesPorUsuario(Guid id)
        {
            var doacoes = await _doacaoUseCase.ObterDoacoesPorUsuarioAsync(id);
            return Ok(doacoes);
        }

        [HttpGet("minhasdoacoes")]
        [Authorize(Roles = "Doador, GestorONG")]
        public async Task<IActionResult> ObterMinhasDoacoes()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doacoes = await _doacaoUseCase.ObterDoacoesPorUsuarioAsync(Guid.Parse(userId));
            return Ok(doacoes);
        }

        [HttpPost]
        [Authorize(Roles = "Doador, GestorONG")]
        public async Task<IActionResult> CriarDoacao([FromBody] CadastrarDoacaoDto doacao)
        {
            var sucesso = await _doacaoUseCase.CriarDoacaoAsync(doacao);
            return Ok();
        }
    }
}
