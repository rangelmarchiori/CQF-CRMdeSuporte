using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;
using System;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class EtapaIndexViewModel
    {
        private EtapaDAO etapaDAO = new EtapaDAO();
        public ObservableCollection<Etapa> Etapas { get; set; } = new ObservableCollection<Etapa>();
        public Jornada Jornada { get; set; }

        public EtapaIndexViewModel(Jornada jornada)
        {
            Jornada = jornada;
            foreach (var etapa in etapaDAO.GetByJornada(jornada.Id))
                Etapas.Add(etapa);
        }

        public void DeleteEtapa(Etapa etapa)
        {
            etapaDAO.Delete(etapa.Id);
            Etapas.Remove(etapa);
        }
    }
}
