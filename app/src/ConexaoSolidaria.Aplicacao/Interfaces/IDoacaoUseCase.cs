using ConexaoSolidaria.Aplicacao.Dto;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IDoacaoUseCase
{
    Task<bool> CriarDoacaoAsync(CadastrarDoacaoDto doacao);
    Task<IEnumerable<DoacaoDto>> ObterDoacoesPorCampanhaAsync(Guid id);
    Task<IEnumerable<DoacaoDto>> ObterDoacoesPorUsuarioAsync(Guid id);
}
