namespace CRM.Models
{
    public class HistoricoAtividade
    {
        public int Id { get; set; }

        public int AtividadeId { get; set; }
        public Atividade Atividade { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public bool Status { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
