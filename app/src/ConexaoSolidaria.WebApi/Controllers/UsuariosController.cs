using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConexaoSolidaria.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioUseCase _usuarioUseCase;

    public UsuariosController(IUsuarioUseCase usuarioUseCase)
    {
        _usuarioUseCase = usuarioUseCase;
    }


    [HttpPost("cadastrar-doador")]
    public async Task<IActionResult> CadastrarDoador([FromBody] NovoUsuarioDto novodoador)
    {
        novodoador.Role = 1;
       var sucesso = await _usuarioUseCase.CriarUsuarioAsync(novodoador);
        if (!sucesso)
        {
            return BadRequest("Não foi possível criar o usuário.");
        }
        return Created();
    }

    [HttpPost("cadastrar-gestor")]
    public async Task<IActionResult> CadastrarGestor([FromBody] NovoUsuarioDto novogestor)
    {
        novogestor.Role = 2;
       var sucesso = await _usuarioUseCase.CriarUsuarioAsync(novogestor);
        if(!sucesso)
        {
            return BadRequest("Não foi possível criar o usuário.");
        }
        return Created();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var usuario = await _usuarioUseCase.LogarAsync(loginDto.Cpf, loginDto.Senha);
        return Ok(usuario);
    }
}
