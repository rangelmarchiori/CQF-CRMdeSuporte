namespace CQF_CRMdeSuporte.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int JornadaId { get; set; }

        // Relacionamentos diretos
        public Jornada Jornada { get; set; }

        // Relacionamentos carregados manualmente
        public List<Etapa> Etapas { get; set; } = new();
        public List<Plano> Planos { get; set; } = new();
        public List<HistoricoAtividade> HistoricoAtividades { get; set; } = new();

        // ========= MÉTODOS QUE DEPENDEM DOS DADOS CARREGADOS =========

        public Etapa GetEtapaAtiva()
        {
            return Etapas
                .OrderByDescending(e => e.CreatedAt)
                .FirstOrDefault();
        }

        public List<HistoricoAtividade> GetAtividadesAtuais()
        {
            var etapa = GetEtapaAtiva();
            if (etapa == null) return new();

            return HistoricoAtividades
                .Where(h => h.Atividade.EtapaId == etapa.Id)
                .ToList();
        }

        public List<HistoricoAtividade> GetAtividadesHistorico()
        {
            return HistoricoAtividades
                .Where(h => h.Status == true)
                .ToList();
        }
    }
}
