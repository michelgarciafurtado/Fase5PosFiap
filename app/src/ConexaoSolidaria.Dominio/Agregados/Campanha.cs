using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.Validacoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Agregados;

public class Campanha
{
    public Guid Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public decimal MetaFinanceira { get; set; }
    public decimal ValorArrecadado => CalcularValorArrecadado();
    public StatusCampanhaEnum StatusCampanha { get; set; }
    private List<Doacao> _doacoes = new List<Doacao>();
    public IReadOnlyCollection<Doacao> Doacoes => _doacoes.AsReadOnly();

    public static Campanha CriarCampanha(string titulo, string descricao, DateTime dataInicio, DateTime dataFim, decimal metaFinanceira)
    {
        ValidaCampanha.ValidarDatas(dataInicio, dataFim);
        ValidaCampanha.ValidarMetaFinanceira(metaFinanceira);

        Campanha campanha = new Campanha
        {
            Id = Guid.NewGuid(),
            Titulo = titulo,
            Descricao = descricao,
            DataInicio = dataInicio,
            DataFim = dataFim,
            MetaFinanceira = metaFinanceira,
            StatusCampanha = StatusCampanhaEnum.Ativa
        };

        return campanha;
    }

    public Campanha(string titulo, string descricao, DateTime dataInicio, DateTime dataFim, decimal metaFinanceira)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Descricao = descricao;
        DataInicio = dataInicio;
        DataFim = dataFim;
        MetaFinanceira = metaFinanceira;
        StatusCampanha = StatusCampanhaEnum.Ativa;
       
    }

    public Campanha()
    {
    }

    public void AdicionarDoacao(Doacao doacao)
    {
        if (doacao == null)
            throw new ArgumentNullException(nameof(doacao));

        ValidaDoacao.ValidarValor(doacao.Valor);

        if(this.StatusCampanha == StatusCampanhaEnum.Concluida || this.StatusCampanha == StatusCampanhaEnum.Cancelada)
            throw new InvalidOperationException("Não é possível adicionar doações a campanhas concluídas ou canceladas.");

        _doacoes.Add(doacao);
    }

    public void Atualizar(string titulo, string descricao, DateTime dataInicio, DateTime dataFim, decimal metaFinanceira, StatusCampanhaEnum statusCampanha)
    {
        ValidaCampanha.ValidarDatas(dataInicio, dataFim);
        ValidaCampanha.ValidarMetaFinanceira(metaFinanceira);
        Titulo = titulo;
        Descricao = descricao;
        DataInicio = dataInicio;
        DataFim = dataFim;
        MetaFinanceira = metaFinanceira;
        StatusCampanha = statusCampanha;
    }

    private decimal CalcularValorArrecadado()
    {
       return _doacoes.Sum(d => d.Valor);
    }

}

public enum StatusCampanhaEnum
{
    Ativa,
    Concluida,
    Cancelada
}
