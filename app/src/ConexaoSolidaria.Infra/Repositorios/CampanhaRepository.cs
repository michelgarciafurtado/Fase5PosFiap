using ConexaoSolidaria.Dominio.Agregados;
using ConexaoSolidaria.Dominio.Interfaces;
using ConexaoSolidaria.Infra.Conexao;
using Microsoft.EntityFrameworkCore;

namespace ConexaoSolidaria.Infra.Repositorios;

public class CampanhaRepository(AppDbConexao conexao) : ICampanhaRepository
{
    private readonly AppDbConexao _conexao = conexao;

    public async Task<Campanha> AdicionarCampanhaAsync(Campanha campanha)
    {
        ArgumentNullException.ThrowIfNull(campanha);

        await _conexao.Campanhas.AddAsync(campanha);
        await _conexao.SaveChangesAsync();

        return campanha;
    }

    public async Task<Campanha> AtualizarCampanhaAsync(Campanha campanha)
    {
        ArgumentNullException.ThrowIfNull(campanha);

        var existeCampanha = await _conexao.Campanhas
            .AsNoTracking()
            .AnyAsync(c => c.Id == campanha.Id);

        if (!existeCampanha)
            throw new KeyNotFoundException($"Campanha com Id {campanha.Id} não foi encontrada.");

        _conexao.Campanhas.Update(campanha);
        await _conexao.SaveChangesAsync();

        return campanha;
    }

    public async Task<Campanha> ObterCampanhaPorIdAsync(Guid campanhaId)
    {
        if (campanhaId == Guid.Empty)
            throw new ArgumentException("O Id da campanha é obrigatório.", nameof(campanhaId));

        return await _conexao.Campanhas
            .AsNoTracking()
            .Include(c => c.Doacoes)
            .FirstOrDefaultAsync(c => c.Id == campanhaId)
            ?? throw new KeyNotFoundException($"Campanha com Id {campanhaId} não foi encontrada.");
    }

    public async Task<IEnumerable<Campanha>> ObterCampanhasPorStatusAsync(StatusCampanhaEnum status)
    {
        return await _conexao.Campanhas
            .AsNoTracking()
            .Include(c => c.Doacoes)
            .Where(c => c.StatusCampanha == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<Campanha>> ObterTodasCampanhasAsync()
    {
        return await _conexao.Campanhas
            .AsNoTracking()
            .Include(c => c.Doacoes)
            .ToListAsync();
    }
}
