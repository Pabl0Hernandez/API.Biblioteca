namespace API.Biblioteca.Models
{
    public class Devolucao
    {
        public Guid DevolucaoId { get; set; }
        public DateTime? DataDevolucao { get; set; } = DateTime.Now;
        public Guid EmprestimoId { get; set; } // Chave estrangeira para o empréstimo
        public Emprestimo? Emprestimo { get; set; } // Propriedade de navegação para o empréstimo

        public bool Atrasado { get; set; } = false; // Indica se a devolução foi feita após a data de devolução prevista
    }
}
