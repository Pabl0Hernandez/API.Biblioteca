namespace API.Biblioteca.Models
{
    public class EmprestimoLivro
    {
        public Guid EmprestimoLivroId { get; set; }
        public Guid EmprestimoId { get; set; } // Chave estrangeira para o empréstimo
        public Emprestimo? Emprestimo { get; set; } // Propriedade de navegação para o empréstimo
        public Guid LivroId { get; set; } // Chave estrangeira para o livro
        public Livro? Livro { get; set; } // Propriedade de navegação para o livro
    }
}
