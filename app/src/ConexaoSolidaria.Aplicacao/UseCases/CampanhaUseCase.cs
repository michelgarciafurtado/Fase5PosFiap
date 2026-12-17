using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Excecoes;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Agregados;
using ConexaoSolidaria.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.UseCases;

public class CampanhaUseCase(ICampanhaRepository campanhaRepository) : ICampanhaUseCase
{
    private readonly ICampanhaRepository _campanhaRepository = campanhaRepository;

    public async Task<bool> AtualizarCampanhaAsync(Guid id, AtualizarCampanhaDto campanha)
    {
        var campanhaExistente = await _campanhaRepository.ObterCampanhaPorIdAsync(id);
        if (campanhaExistente == null)
            throw new NaoEncontradoException("Campanha não encontrada.");

        campanhaExistente.Atualizar(
            campanha.Titulo,
            campanha.Descricao,
            campanha.DataInicio,
            campanha.DataFim,
            campanha.MetaFinanceira,
            campanha.StatusCampanha
        );

        var sucesso = await _campanhaRepository.AtualizarCampanhaAsync(campanhaExistente);
        return sucesso != null;
    }

    public async Task<bool> CriarCampanhaAsync(NovaCampanhaDto campanha)
    {
        Campanha novaCampanha = Campanha.CriarCampanha
        (
            campanha.Titulo,
            campanha.Descricao,
            campanha.DataInicio,
            campanha.DataFim,
            campanha.MetaFinanceira
        );
        var sucesso = await _campanhaRepository.AdicionarCampanhaAsync(novaCampanha);
        return sucesso != null;
    }

    public async Task<CampanhaDoacoesDto> ObterCampanhaPorIdAsync(Guid id)
    {
        var campanha = await _campanhaRepository.ObterCampanhaPorIdAsync(id);
        if(campanha == null)
            throw new NaoEncontradoException("Campanha não encontrada.");

        return new CampanhaDoacoesDto
        {
            Id = campanha.Id,
            Titulo = campanha.Titulo,
            Descricao = campanha.Descricao,
            DataInicio = campanha.DataInicio,
            DataFim = campanha.DataFim,
            MetaFinanceira = campanha.MetaFinanceira,
            ValorArrecadado = campanha.ValorArrecadado,
            StatusCampanha = campanha.StatusCampanha.ToString(),
            Doacoes = campanha.Doacoes.Select(d => new DoacaoDto
            {
                CampanhaId = d.CampanhaId,
                DoadorId = d.DoadorId,
                Valor = d.Valor,
                DataDoacao = d.DataDoacao
            }).ToList()
        };
    }

    public async Task<IEnumerable<CampanhaDto>> ObterCampanhasAtivasAsync()
    {
        var campanhasAtivas = await _campanhaRepository.ObterCampanhasPorStatusAsync(StatusCampanhaEnum.Ativa);
        if (campanhasAtivas == null || !campanhasAtivas.Any())
            throw new NaoEncontradoException("Nenhuma campanha ativa encontrada.");
        return campanhasAtivas.Select(c => new CampanhaDto
        {
            Id = c.Id,
            Titulo = c.Titulo,
            Descricao = c.Descricao,
            DataInicio = c.DataInicio,
            DataFim = c.DataFim,
            MetaFinanceira = c.MetaFinanceira,
            ValorArrecadado = c.ValorArrecadado
        });
    }

    public async Task<IEnumerable<CampanhaDto>> ObterTodasCampanhasAsync()
    {
        var campanhas = await _campanhaRepository.ObterTodasCampanhasAsync();
        if (campanhas == null || !campanhas.Any())
            throw new NaoEncontradoException("Nenhuma campanha cadastrada");
        return campanhas.Select(c => new CampanhaDto
        {
            Id = c.Id,
            Titulo = c.Titulo,
            Descricao = c.Descricao,
            DataInicio = c.DataInicio,
            DataFim = c.DataFim,
            MetaFinanceira = c.MetaFinanceira,
            ValorArrecadado = c.ValorArrecadado,
            StatusCampanha = c.StatusCampanha.ToString()
        });
    }
}
