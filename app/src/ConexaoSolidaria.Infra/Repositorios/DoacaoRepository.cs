using ConexaoSolidaria.Aplicacao.Excecoes;
using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.Interfaces;
using ConexaoSolidaria.Infra.Conexao;
using Microsoft.EntityFrameworkCore;

namespace ConexaoSolidaria.Infra.Repositorios;

public class DoacaoRepository(AppDbConexao conexao) : IDoacaoRepository
{
    private readonly AppDbConexao _conexao = conexao;

    public async Task<Doacao> AdicionarDoacaoAsync(Doacao doacao)
    {
        ArgumentNullException.ThrowIfNull(doacao);

        await _conexao.Doacoes.AddAsync(doacao);
        await _conexao.SaveChangesAsync();

        return doacao;
    }

    public async Task<Doacao> ObterDoacaoPorId(Guid doacaoId)
    {
        if (doacaoId == Guid.Empty)
            throw new NaoEncontradoException($"O Id da doação é obrigatório doacao");

        return await _conexao.Doacoes
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == doacaoId)
            ?? throw new NaoEncontradoException($"Doação com Id {doacaoId} não foi encontrada.");
    }

    public async Task<IEnumerable<Doacao>> ObterDoacoesPorCampanhaAsync(Guid campanhaId)
    {
        if (campanhaId == Guid.Empty)
            throw new ValidacaoException("O Id da campanha é obrigatório.");

        return await _conexao.Doacoes
            .AsNoTracking()
            .Where(d => d.CampanhaId == campanhaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Doacao>> ObterDoacoesPorUsuarioAsync(Guid id)
    {
        if(id == Guid.Empty)
            throw new ValidacaoException("O Id do usuário é obrigatório.");

        return await _conexao.Doacoes
            .AsNoTracking()
            .Where(d => d.DoadorId == id)
            .ToListAsync();
    }
}
