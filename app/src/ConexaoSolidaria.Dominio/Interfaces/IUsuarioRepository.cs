using ConexaoSolidaria.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<bool> CriarUsuarioAsync(Usuario usuario);
        Task<bool> ExisteCpfAsync(string cpf);
        Task<bool> ExisteEmailAsync(string email);
        Task<Usuario> ObterUsuarioAsync(string cpf, string senha);
    }
}
