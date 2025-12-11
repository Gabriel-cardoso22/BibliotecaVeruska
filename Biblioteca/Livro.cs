using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca
{
    public class Livro
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        public string Autor { get; set; }

        [Required]
        public string ISBN { get; set; } // unique será configurado no Fluent API

        public int QuantidadeDisponivel { get; set; }

        // Relação: um livro -> vários empréstimos
        public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    }
}
