using CQF_CRMdeSuporte.Models;
using Conexao.Utilitarios;
using Npgsql;
using System;
using System.Collections.Generic;


namespace CQF_CRMdeSuporte.DAO
{
    internal class JornadaDAO
    {
        public void Create(Jornada jornada)
        {
            string sql = @"INSERT INTO jornada (nome) VALUES (@nome)";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@nome", jornada.Nome);
            cmd.ExecuteNonQuery();
        }

        public void Update(Jornada jornada)
        {
            string sql = @"UPDATE jornada SET nome=@nome WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@nome", jornada.Nome);
            cmd.Parameters.AddWithValue("@id", jornada.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            string sql = @"DELETE FROM jornada WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Jornada> GetAll()
        {
            List<Jornada> lista = new List<Jornada>();
            string sql = @"SELECT * FROM jornada ORDER BY id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var j = new Jornada();
                j.Id = dr.GetInt32(dr.GetOrdinal("id"));
                j.Nome = dr.GetString(dr.GetOrdinal("nome"));
                lista.Add(j);
            }
            return lista;
        }

        public Jornada GetById(int id)
        {
            string sql = @"SELECT * FROM jornada WHERE id=@id";
            using var c = Conexao.Conectar();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();

            if (!dr.Read()) return null;

            var j = new Jornada();
            j.Id = dr.GetInt32(dr.GetOrdinal("id"));
            j.Nome = dr.GetString(dr.GetOrdinal("nome"));
            return j;
        }
    }
}
