using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System.Collections.ObjectModel;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class ClienteEditViewModel
    {
        private ClienteDAO clienteDAO = new ClienteDAO();
        private JornadaDAO jornadaDAO = new JornadaDAO();

        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public string Contexto { get; set; }
        public int? JornadaId { get; set; }
        public ObservableCollection<Jornada> Jornadas { get; set; }

        public ClienteEditViewModel(Cliente cliente)
        {
            Id = cliente.Id_cliente;
            Nome = cliente.Nome;
            Cnpj = cliente.Cnpj;
            Contexto = cliente.Contexto;
            JornadaId = cliente.JornadaId;
            Jornadas = new ObservableCollection<Jornada>(jornadaDAO.GetAll());
        }

        public void Salvar()
        {
            Cliente cliente = new Cliente
            {
                Id_cliente = Id,
                Nome = Nome,
                Cnpj = Cnpj,
                Contexto = Contexto,
                JornadaId = JornadaId
            };
            clienteDAO.Update(cliente);
        }
    }
}
