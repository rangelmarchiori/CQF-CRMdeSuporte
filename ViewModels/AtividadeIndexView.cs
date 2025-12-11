using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class AtividadeIndexViewModel
    {
        private AtividadeDAO atividadeDAO = new AtividadeDAO();
        public Etapa Etapa { get; set; }
        public ObservableCollection<Atividade> Atividades { get; set; }

        public AtividadeIndexViewModel(Etapa etapa)
        {
            Etapa = etapa;
            Atividades = new ObservableCollection<Atividade>(atividadeDAO.GetByEtapa(etapa.Id));
        }

        public void DeleteAtividade(Atividade atividade)
        {
            atividadeDAO.Delete(atividade.Id);
            Atividades.Remove(atividade);
        }
    }
}
