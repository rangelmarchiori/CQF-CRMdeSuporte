using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;
using System.Linq;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class ClienteShowViewModel
    {
        private ClienteDAO clienteDAO = new ClienteDAO();
        private HistoricoEtapaDAO historicoEtapaDAO = new HistoricoEtapaDAO();

        public Cliente Cliente { get; set; }
        public ObservableCollection<Etapa> EtapasHistorico { get; set; }

        public ClienteShowViewModel(Cliente cliente)
        {
            Cliente = cliente;
            EtapasHistorico = new ObservableCollection<Etapa>(
                historicoEtapaDAO.GetEtapasPorCliente(cliente.Id_cliente)
                .OrderByDescending(e => e.DataInicio)
            );
        }

        public void ConcluirEtapa(Etapa etapa)
        {
            historicoEtapaDAO.ConcluirEtapa(Cliente, etapa);
            EtapasHistorico = new ObservableCollection<Etapa>(
                historicoEtapaDAO.GetEtapasPorCliente(Cliente.Id_cliente)
                .OrderByDescending(e => e.DataInicio)
            );
        }
    }
}
