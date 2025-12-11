using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;
using Avalonia.Controls;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class JornadaIndexViewModel
    {
        private JornadaDAO jornadaDAO = new JornadaDAO();
        public ObservableCollection<Jornada> Jornadas { get; set; }

        public JornadaIndexViewModel()
        {
            Jornadas = new ObservableCollection<Jornada>(jornadaDAO.GetAll());
        }

        public void DeletarJornada(Jornada jornada)
        {
            jornadaDAO.Delete(jornada.Id_jornada);
            Jornadas.Remove(jornada);
        }
    }
}
