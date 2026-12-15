using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record NovoUsuarioDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; init; }
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; init; }
    [Required(ErrorMessage = "O CPF é obrigatório.")]
    public string Cpf { get; init; }
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    public string Senha { get; init; }
    [Required(ErrorMessage = "A confirmação da senha é obrigatória.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    public string ConfirmarSenha { get; init; }
    public int Role { get; set; }
}
