namespace API.Biblioteca.Models
{
    public class Emprestimo
    {
        public Guid EmprestimoId { get; set; }
        public DateTime? DataEmprestimo { get; set; } = DateTime.Now;
        public DateTime? DataDevolucao { get; set; } = DateTime.Now.AddDays(7); // Definindo a data de devolução para 7 dias após o empréstimo

        public bool Devolvido { get; set; } = false; // Indica se o livro foi devolvido ou não

        public Guid ClienteId { get; set; } // Chave estrangeira para o cliente
        public Cliente? Cliente { get; set; } // Propriedade de navegação para o cliente
    }
}
