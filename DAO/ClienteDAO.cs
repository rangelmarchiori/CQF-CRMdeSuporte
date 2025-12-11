using System;
using System.Collections.Generic;
using Npgsql;
using Conexao.Utilitarios;
using CQF_CRMdeSuporte.Models;


namespace CQF_CRMdeSuporte.DAO
{
    public class ClienteDAO
    {
        public void Create(Cliente c)
        {
            string sql = @"INSERT INTO cliente (nome, cnpj, contexto, jornada_id)
                           VALUES (@nome, @cnpj, @contexto, @jornada_id)";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nome", c.Nome);
                cmd.Parameters.AddWithValue("@cnpj", c.Cnpj);
                cmd.Parameters.AddWithValue("@contexto", c.Contexto);
                cmd.Parameters.AddWithValue("@jornada_id", c.JornadaId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Cliente c)
        {
            string sql = @"UPDATE cliente 
                           SET nome=@nome, cnpj=@cnpj, contexto=@contexto, jornada_id=@jornada_id
                           WHERE id=@id";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nome", c.Nome);
                cmd.Parameters.AddWithValue("@cnpj", c.Cnpj);
                cmd.Parameters.AddWithValue("@contexto", c.Contexto);
                cmd.Parameters.AddWithValue("@jornada_id", c.JornadaId);
                cmd.Parameters.AddWithValue("@id", c.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM cliente WHERE id=@id";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public Cliente GetById(int id)
        {
            Cliente c = null;

            string sql = "SELECT * FROM cliente WHERE id=@id";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        c = new Cliente
                        {
                            Id = dr.GetInt32(dr.GetOrdinal("id")),
                            Nome = dr.GetString(dr.GetOrdinal("nome")),
                            Cnpj = dr.GetString(dr.GetOrdinal("cnpj")),
                            Contexto = dr.GetString(dr.GetOrdinal("contexto")),
                            JornadaId = dr.IsDBNull(dr.GetOrdinal("jornada_id")) ? null : dr.GetInt32(dr.GetOrdinal("jornada_id"))
                        };
                    }
                }
            }

            return c;
        }

        public List<Cliente> GetAll()
        {
            List<Cliente> lista = new List<Cliente>();

            string sql = "SELECT * FROM cliente ORDER BY nome";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    var c = new Cliente
                    {
                        Id = dr.GetInt32(dr.GetOrdinal("id")),
                        Nome = dr.GetString(dr.GetOrdinal("nome")),
                        Cnpj = dr.GetString(dr.GetOrdinal("cnpj")),
                        Contexto = dr.GetString(dr.GetOrdinal("contexto")),
                        JornadaId = dr.IsDBNull(dr.GetOrdinal("jornada_id")) ? null : dr.GetInt32(dr.GetOrdinal("jornada_id"))
                    };

                    lista.Add(c);
                }
            }

            return lista;
        }

        public void DefinirJornada(int clienteId, int jornadaId)
        {
            string sql = "UPDATE cliente SET jornada_id=@jornadaId WHERE id=@clienteId";

            using (var con = Conexao.Conectar())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@jornadaId", jornadaId);
                cmd.Parameters.AddWithValue("@clienteId", clienteId);
                cmd.ExecuteNonQuery();
            }
        }

        public Etapa GetEtapaAtiva(int clienteId)
        {
            return null;
        }

        public void AvancarEtapa(int clienteId)
        {
        }

        public void FinalizarAtividade(int historicoAtividadeId)
        {
        }

        public void ToggleAtividade(int historicoAtividadeId)
        {
        }
    }
}
