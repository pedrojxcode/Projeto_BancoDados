using MySql.Data.MySqlClient;
using Projeto_BancoDados.Models;
using Projeto_BancoDados.Repository.Contract;
using System.Data;

namespace Projeto_BancoDados.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _conexaoMySQL;

        public UsuarioRepository(IConfiguration conf)
        {
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
        }

        public void CadastrarUsuario(Usuario usuario)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO usuario(nomeUsu, Cargo, DataNasc) VALUES (@nomeUsu, @Cargo, @DataNasc)",
                    conexao);

                cmd.Parameters.Add("@nomeUsu", MySqlDbType.VarChar).Value = usuario.nomeUsu;
                cmd.Parameters.Add("@Cargo", MySqlDbType.VarChar).Value = usuario.cargo;
                cmd.Parameters.Add("@DataNasc", MySqlDbType.VarChar).Value =
                    usuario.dataNasc.ToString("yyyy/MM/dd");

                cmd.ExecuteNonQuery();
            }
        }

        public void AtualizarUsuario(Usuario usuario)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE usuario SET nomeUsu=@nomeUsu, Cargo=@Cargo, DataNasc=@DataNasc WHERE IdUsu=@IdUsu",
                    conexao);

                cmd.Parameters.Add("@nomeUsu", MySqlDbType.VarChar).Value = usuario.nomeUsu;
                cmd.Parameters.Add("@Cargo", MySqlDbType.VarChar).Value = usuario.cargo;
                cmd.Parameters.Add("@DataNasc", MySqlDbType.VarChar).Value =
                    usuario.dataNasc.ToString("yyyy/MM/dd");
                cmd.Parameters.Add("@IdUsu", MySqlDbType.Int32).Value = usuario.idUsu;

                cmd.ExecuteNonQuery();
            }
        }

        public void ExcluirUsuario(int id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM usuario WHERE IdUsu=@IdUsu",
                    conexao);

                cmd.Parameters.AddWithValue("@IdUsu", id);

                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<Usuario> ObterTodosUsuarios()
        {
            List<Usuario> UsuarioList = new List<Usuario>();

            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT * FROM usuario",
                    conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    UsuarioList.Add(
                        new Usuario
                        {
                            idUsu = Convert.ToInt32(dr["IdUsu"]),
                            nomeUsu = dr["nomeUsu"].ToString(),
                            cargo = dr["Cargo"].ToString(),
                            dataNasc = Convert.ToDateTime(dr["DataNasc"])
                        });
                }
            }

            return UsuarioList;
        }

        public Usuario ObterUsuario(int id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT * FROM usuario WHERE IdUsu=@IdUsu",
                    conexao);

                cmd.Parameters.AddWithValue("@IdUsu", id);

                MySqlDataReader dr =
                    cmd.ExecuteReader(CommandBehavior.CloseConnection);

                Usuario usuario = new Usuario();

                while (dr.Read())
                {
                    usuario.idUsu = Convert.ToInt32(dr["IdUsu"]);
                    usuario.nomeUsu = dr["nomeUsu"].ToString();
                    usuario.cargo = dr["Cargo"].ToString();
                    usuario.dataNasc = Convert.ToDateTime(dr["DataNasc"]);
                }

                return usuario;
            }
        }
    }
}