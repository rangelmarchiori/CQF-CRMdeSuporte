using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class ClienteIndexViewModel
    {
        private ClienteDAO clienteDAO = new ClienteDAO();
        private JornadaDAO jornadaDAO = new JornadaDAO();
        public ObservableCollection<Cliente> Clientes { get; set; }
        public ObservableCollection<Jornada> Jornadas { get; set; }

        public ClienteIndexViewModel()
        {
            Clientes = new ObservableCollection<Cliente>(clienteDAO.GetAll());
            Jornadas = new ObservableCollection<Jornada>(jornadaDAO.GetAll());
        }

        public void AtualizarJornada(Cliente cliente, Jornada jornada)
        {
            cliente.JornadaId = jornada.Id_jornada;
            clienteDAO.Update(cliente);
            Clientes = new ObservableCollection<Cliente>(clienteDAO.GetAll());
        }

        public void DeletarCliente(Cliente cliente)
        {
            clienteDAO.Delete(cliente.Id_cliente);
            Clientes.Remove(cliente);
        }
    }
}
