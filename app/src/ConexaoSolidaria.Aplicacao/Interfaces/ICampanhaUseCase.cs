using ConexaoSolidaria.Aplicacao.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface ICampanhaUseCase
{
    Task<bool> AtualizarCampanhaAsync(Guid id, AtualizarCampanhaDto campanha);
    Task<bool> CriarCampanhaAsync(NovaCampanhaDto campanha);
    Task<CampanhaDoacoesDto> ObterCampanhaPorIdAsync(Guid id);
    Task<IEnumerable<CampanhaDto>> ObterCampanhasAtivasAsync();
    Task<IEnumerable<CampanhaDto>> ObterTodasCampanhasAsync();
}
