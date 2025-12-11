using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class EtapaEditViewModel
    {
        private EtapaDAO etapaDAO = new EtapaDAO();
        public Etapa Etapa { get; set; }
        public Jornada Jornada { get; set; }

        public EtapaEditViewModel(Jornada jornada, Etapa etapa)
        {
            Jornada = jornada;
            Etapa = etapa;
        }

        public void Save()
        {
            etapaDAO.Update(Etapa);
        }
    }
}
