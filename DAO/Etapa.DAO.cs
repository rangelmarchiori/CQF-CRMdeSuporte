using CQF_CRMdeSuporte.Models;
using Conexao.Utilitarios;
using Npgsql;
using System;
using System.Collections.Generic;


namespace CQF_CRMdeSuporte.DAO
{
    internal class EtapaDAO
    {
        public void Create(Etapa etapa)
        {
            string sql = @"INSERT INTO etapa (nome, jornada_id) 
                           VALUES (@nome, @jornada_id)";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@nome", etapa.Nome);
            cmd.Parameters.AddWithValue("@jornada_id", etapa.JornadaId);
            cmd.ExecuteNonQuery();
        }

        public void Update(Etapa etapa)
        {
            string sql = @"UPDATE etapa 
                           SET nome=@nome 
                           WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@nome", etapa.Nome);
            cmd.Parameters.AddWithValue("@id", etapa.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            string sql = @"DELETE FROM etapa 
                           WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Etapa> GetByJornada(int jornadaId)
        {
            List<Etapa> lista = new List<Etapa>();
            string sql = @"SELECT * FROM etapa 
                           WHERE jornada_id=@jornada_id
                           ORDER BY id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@jornada_id", jornadaId);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var e = new Etapa();
                e.Id = dr.GetInt32(dr.GetOrdinal("id"));
                e.Nome = dr.GetString(dr.GetOrdinal("nome"));
                e.JornadaId = dr.GetInt32(dr.GetOrdinal("jornada_id"));
                lista.Add(e);
            }
            return lista;
        }

        public Etapa GetById(int id)
        {
            string sql = @"SELECT * FROM etapa WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@id", id);

            using var dr = cmd.ExecuteReader();
            if (!dr.Read()) return null;

            var e = new Etapa();
            e.Id = dr.GetInt32(dr.GetOrdinal("id"));
            e.Nome = dr.GetString(dr.GetOrdinal("nome"));
            e.JornadaId = dr.GetInt32(dr.GetOrdinal("jornada_id"));
            return e;
        }
    }
}
