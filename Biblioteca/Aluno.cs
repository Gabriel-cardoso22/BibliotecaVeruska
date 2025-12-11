using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca
{
    public class Aluno
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        public string Matricula { get; set; } // unique será configurado no Fluent API

        public DateTime? DataNascimento { get; set; }

        // Relação: um aluno -> vários empréstimos
        public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    }
}
