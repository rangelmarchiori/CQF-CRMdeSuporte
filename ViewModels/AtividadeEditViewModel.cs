using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class AtividadeEditViewModel
    {
        private AtividadeDAO atividadeDAO = new AtividadeDAO();
        public Atividade Atividade { get; set; }
        public Etapa Etapa { get; set; }

        public AtividadeEditViewModel(Etapa etapa, Atividade atividade)
        {
            Etapa = etapa;
            Atividade = atividade;
        }

        public void Save()
        {
            Atividade.EtapaId = Etapa.Id;
            atividadeDAO.Update(Atividade);
        }
    }
}
