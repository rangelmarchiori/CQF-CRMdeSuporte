using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class AtividadeCreateViewModel
    {
        private AtividadeDAO atividadeDAO = new AtividadeDAO();
        public Atividade Atividade { get; set; } = new Atividade();
        public Etapa Etapa { get; set; }

        public AtividadeCreateViewModel(Etapa etapa)
        {
            Etapa = etapa;
        }

        public void Save()
        {
            Atividade.EtapaId = Etapa.Id;
            atividadeDAO.Create(Atividade);
        }
    }
}
