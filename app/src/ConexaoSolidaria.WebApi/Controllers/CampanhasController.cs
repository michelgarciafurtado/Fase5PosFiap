using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConexaoSolidaria.WebApi.Controllers;

[Route("api/gestao/[controller]")]
[Authorize(Roles = "GestorONG")]
[ApiController]
public class CampanhasController(ICampanhaUseCase campanhaUseCase) : ControllerBase
{
    private readonly ICampanhaUseCase _campanhaUseCase = campanhaUseCase;

    [HttpGet("campanhas-ativas")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterCampanhasAtivas()
    {
        var campanhasAtivas = await _campanhaUseCase.ObterCampanhasAtivasAsync();
        return Ok(campanhasAtivas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterCampanhaPorId(Guid id)
    {
       var campanha = await _campanhaUseCase.ObterCampanhaPorIdAsync(id);
       return Ok(campanha);
    }

    [HttpGet("todas")]
    public async Task<IActionResult> ObterTodasCampanhas()
    {
        var campanhas = await _campanhaUseCase.ObterTodasCampanhasAsync();
        return Ok(campanhas);
    }

    [HttpPost]
    public async Task<IActionResult> CriarCampanha([FromBody] NovaCampanhaDto campanha)
    {
        var sucesso = await _campanhaUseCase.CriarCampanhaAsync(campanha);
        return Ok(sucesso);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarCampanha(Guid id, [FromBody] AtualizarCampanhaDto campanha)
    {
       var sucesso = await _campanhaUseCase.AtualizarCampanhaAsync(id, campanha);
        return Ok();
    }
}
