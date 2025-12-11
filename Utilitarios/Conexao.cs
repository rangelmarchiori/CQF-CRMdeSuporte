using Npgsql;

namespace CQF_CRMdeSuporte.Utilitarios
{
    internal class Conexao
    {
        private const string strConexao =
            "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=cqf";

        public static NpgsqlConnection Conectar()
        {
            var conectar = new NpgsqlConnection(strConexao);
            try
            {
                conectar.Open();
                return conectar;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
