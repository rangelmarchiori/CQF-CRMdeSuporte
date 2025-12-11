using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System;
using System.ComponentModel;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class JornadaEditViewModel : INotifyPropertyChanged
    {
        private JornadaDAO jornadaDAO = new JornadaDAO();
        public Jornada Jornada { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

        public JornadaEditViewModel(Jornada jornada)
        {
            Jornada = jornada;
        }

        public void Salvar()
        {
            if (string.IsNullOrWhiteSpace(Jornada.Nome))
                throw new Exception("O nome da jornada não pode estar vazio.");

            jornadaDAO.Update(Jornada);
        }
    }
}
