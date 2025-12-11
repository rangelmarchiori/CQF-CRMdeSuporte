namespace CRM.Models
{
    public class Etapa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int JornadaId { get; set; }

        public Jornada Jornada { get; set; }
        public List<Atividade> Atividades { get; set; } = new();
        // Relação N:N com Cliente
        public List<Cliente> Clientes { get; set; } = new();
    }
}
