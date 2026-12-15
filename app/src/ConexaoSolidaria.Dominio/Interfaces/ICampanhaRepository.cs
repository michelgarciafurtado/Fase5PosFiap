using ConexaoSolidaria.Dominio.Agregados;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Interfaces;

public interface ICampanhaRepository
{
    Task<Campanha> AdicionarCampanhaAsync(Campanha campanha);
    Task<Campanha> AtualizarCampanhaAsync(Campanha campanha);
    Task<Campanha> ObterCampanhaPorIdAsync(Guid campanhaId);
    Task<IEnumerable<Campanha>> ObterTodasCampanhasAsync();
    Task<IEnumerable<Campanha>> ObterCampanhasPorStatusAsync(StatusCampanhaEnum status);
}
