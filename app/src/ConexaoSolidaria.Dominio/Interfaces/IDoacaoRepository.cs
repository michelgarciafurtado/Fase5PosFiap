using ConexaoSolidaria.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Interfaces;

public interface IDoacaoRepository
{
    Task<Doacao> AdicionarDoacaoAsync(Doacao doacao);
    Task<IEnumerable<Doacao>> ObterDoacoesPorCampanhaAsync(Guid campanhaId);
    Task<Doacao> ObterDoacaoPorId(Guid doacaoId);
    Task<IEnumerable<Doacao>> ObterDoacoesPorUsuarioAsync(Guid id);
}
