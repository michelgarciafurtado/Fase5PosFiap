using ConexaoSolidaria.Dominio.Excecoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Entidades;

public class Doacao
{
    public Guid Id { get; set; }
    public Guid CampanhaId { get; set; }
    public Guid DoadorId { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataDoacao { get; set; }

    public Doacao() { }


    public Doacao(Guid campanhaId, Guid doadorId, decimal valor, DateTime? dataDoacao = null)
    {
        if(valor <= 0)
        {
            throw new RegraNegocioException("O valor da doação deve ser maior que zero.");
        }
        Id = Guid.NewGuid();
        CampanhaId = campanhaId;
        DoadorId = doadorId;
        Valor = valor;
        DataDoacao = dataDoacao ?? DateTime.Today;
    }
}
