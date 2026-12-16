using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IDoacaoUseCase
{
    Task<IEnumerable<DoacaoDto>> ObterDoacoesPorCampanhaAsync(Guid id);
}
