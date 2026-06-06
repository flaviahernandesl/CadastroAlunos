using System;
using System.ComponentModel.DataAnnotations;

namespace CadastroAlunoMVC.Models
{
    public class Aluno
    {
        [Required(ErrorMessage = "Nome obrigatório")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Email obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "RA obrigatório")]
        public string RA { get; set; }

        [Required(ErrorMessage = "Curso obrigatório")]
        public string Curso { get; set; }

        [Required(ErrorMessage = "Data de nascimento obrigatória")]
        public DateTime DataNascimento { get; set; }
    }
}