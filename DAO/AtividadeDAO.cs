using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.Interfaces;
using Conexao.Utilitarios;
using Npgsql;
using System;
using System.Collections.Generic;


namespace CQF_CRMdeSuporte.DAO
{
    internal class AtividadeDAO : IDao<Atividade>
    {
        public void Create(Atividade atividade)
        {
            try
            {
                string sql = @"INSERT INTO atividade (nome, etapa_id)
                               VALUES (@nome, @etapa_id)";

                using (var con = Conexao.Conectar())
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nome", atividade.Nome);
                    cmd.Parameters.AddWithValue("@etapa_id", atividade.EtapaId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar atividade: " + ex.Message);
            }
        }

        public void Update(Atividade atividade)
        {
            try
            {
                string sql = @"UPDATE atividade
                               SET nome = @nome
                               WHERE id = @id";

                using (var con = Conexao.Conectar())
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nome", atividade.Nome);                    cmd.Parameters.AddWithValue("@id", atividade.Id);

                    int linhas = cmd.ExecuteNonQuery();
                    if (linhas == 0)
                        throw new Exception("Nenhuma atividade encontrada com esse ID.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar atividade: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                string sql = @"DELETE FROM atividade WHERE id = @id";

                using (var con = Conexao.Conectar())
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int linhas = cmd.ExecuteNonQuery();
                    if (linhas == 0)
                        throw new Exception("Nenhuma atividade encontrada com esse ID.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar atividade: " + ex.Message);
            }
        }

        public List<Atividade> GetAll()
        {
            List<Atividade> lista = new List<Atividade>();

            try
            {
                string sql = @"SELECT * FROM atividade ORDER BY nome";

                using (var con = Conexao.Conectar())
                using (var cmd = new NpgsqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var atividade = new Atividade()
                        {
                            Id = dr.GetInt32(dr.GetOrdinal("id")),
                            Nome = dr.GetString(dr.GetOrdinal("nome")),
                            EtapaId = dr.GetInt32(dr.GetOrdinal("etapa_id"))
                        };

                        lista.Add(atividade);
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao carregar atividades: " + ex.Message);
            }
        }

        public List<Atividade> GetByEtapa(int etapaId)
        {
            List<Atividade> lista = new List<Atividade>();

            try
            {
                string sql = @"SELECT * FROM atividade 
                               WHERE etapa_id = @etapa_id
                               ORDER BY nome";

                using (var con = Conexao.Conectar())
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@etapa_id", etapaId);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Atividade
                            {
                                Id = dr.GetInt32(dr.GetOrdinal("id")),
                                Nome = dr.GetString(dr.GetOrdinal("nome")),
                                EtapaId = dr.GetInt32(dr.GetOrdinal("etapa_id"))
                            });
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar atividades da etapa: " + ex.Message);
            }
        }
    }
}
