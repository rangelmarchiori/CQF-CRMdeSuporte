namespace CRM.Models
{
    public class Atividade
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Status { get; set; }

        // Relação 1 Atividade → 1 Etapa
        public int EtapaId { get; set; }
        public Etapa Etapa { get; set; }
    }
}
