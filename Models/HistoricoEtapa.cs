namespace CQF_CRMdeSuporte.Models
{
    public class HistoricoEtapa
    {
        public int Id { get; set; }          
        public int ClienteId { get; set; }  

        // Cliente (belongsTo)
        public Cliente Cliente { get; set; }

        // Etapas relacionadas (hasMany)
        public List<Etapa> Etapas { get; set; } = new();
    }
}
