using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System;
using System.ComponentModel;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class JornadaCreateViewModel : INotifyPropertyChanged
    {
        private JornadaDAO jornadaDAO = new JornadaDAO();
        public Jornada Jornada { get; set; } = new Jornada();
        public event PropertyChangedEventHandler PropertyChanged;

        public void Salvar()
        {
            if (string.IsNullOrWhiteSpace(Jornada.Nome))
                throw new Exception("O nome da jornada não pode estar vazio.");

            jornadaDAO.Create(Jornada);
        }
    }
}
