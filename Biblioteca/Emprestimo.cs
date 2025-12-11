using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca
{
    public class Emprestimo
    {
        public int Id { get; set; }

        // chaves estrangeiras:
        [Required]
        public int IdAluno { get; set; }

        [Required]
        public int IdLivro { get; set; }

        [Required]
        public DateTime DataEmprestimo { get; set; }

        public DateTime? DataDevolucao { get; set; }

        // navegação
        public Aluno Aluno { get; set; }
        public Livro Livro { get; set; }
    }
}
