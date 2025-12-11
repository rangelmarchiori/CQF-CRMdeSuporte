using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class EtapaCreateViewModel
    {
        private EtapaDAO etapaDAO = new EtapaDAO();
        public Etapa Etapa { get; set; } = new Etapa();
        public Jornada Jornada { get; set; }

        public EtapaCreateViewModel(Jornada jornada)
        {
            Jornada = jornada;
        }

        public void Save()
        {
            Etapa.JornadaId = Jornada.Id;
            etapaDAO.Create(Etapa);
        }
    }
}
