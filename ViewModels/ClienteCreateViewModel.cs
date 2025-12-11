using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.DAO;
using System;
using System.Collections.ObjectModel;

namespace CQF_CRMdeSuporte.ViewModels
{
    internal class ClienteCreateViewModel
    {
        private ClienteDAO clienteDAO = new ClienteDAO();

        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public string Contexto { get; set; }
        public int? JornadaId { get; set; }
        public ObservableCollection<Jornada> Jornadas { get; set; }

        private JornadaDAO jornadaDAO = new JornadaDAO();

        public ClienteCreateViewModel()
        {
            Jornadas = new ObservableCollection<Jornada>(jornadaDAO.GetAll());
        }

        public void Salvar()
        {
            Cliente cliente = new Cliente
            {
                Nome = Nome,
                Cnpj = Cnpj,
                Contexto = Contexto,
                JornadaId = JornadaId
            };
            clienteDAO.Create(cliente);
        }
    }
}
