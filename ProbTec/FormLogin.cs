using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProbTec.ucGerenciarChamados;

namespace ProbTec
{
    public partial class FormLogin : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private const string StoredProcedureName = "PPSelValidarLoginChamado";
        private (List<int> Permissoes, int IdUsuario) ObterDadosLoginResult;


        public FormLogin()
        {
            InitializeComponent();
            txtSenha.UseSystemPasswordChar = true;
            this.AcceptButton = btnEntrar;
        }
   

        // BOTÃO ENTRAR
        private void button6_Click(object sender, EventArgs e)
        {
            string nome = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha o nome de usuário e a senha.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            (List<int> permissoes, int idUsuarioLogado) = ObterDadosLogin(nome, senha);

            if (idUsuarioLogado > 0)
            {         
                SessaoUsuario.IniciarSessao(idUsuarioLogado, nome);
                Home formPrincipal = new Home();
                formPrincipal.DefinirNomeUsuario(nome);
                formPrincipal.AplicarPermissoes(permissoes);

                this.Hide();
                formPrincipal.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Nome de usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // MÉTODO PARA OBTER DADOS DE LOGIN
        private (List<int> Permissoes, int IdUsuarioLogado) ObterDadosLogin(string nome, string senha)
        {          
            List<int> permissoes = new List<int>();
            int idUsuarioLogado = 0;

            using (SqlConnection conn = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand(StoredProcedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nome", nome);
                    cmd.Parameters.AddWithValue("@Senha", senha);

                    try
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                int idUsuarioOrdinal = reader.GetOrdinal("IdUsuario");
                                int idAplicacoesOrdinal = reader.GetOrdinal("IdAplicacoes");

                                while (reader.Read())
                                {
                                    // 1. Tenta obter o ID do usuário (apenas uma vez)
                                    if (idUsuarioLogado == 0 && !reader.IsDBNull(idUsuarioOrdinal))
                                    {
                                        idUsuarioLogado = reader.GetInt32(idUsuarioOrdinal);
                                    }

                                    // 2. Coleta as permissões
                                    if (!reader.IsDBNull(idAplicacoesOrdinal))
                                    {
                                        permissoes.Add(reader.GetInt32(idAplicacoesOrdinal));
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao tentar conectar ou executar o Stored Procedure: {ex.Message}", "Erro de Conexão/SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        permissoes.Clear();
                        idUsuarioLogado = 0;
                    }
                }
            }
 
            return (permissoes, idUsuarioLogado);
        }


        //BOTÃO SAIR
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
             "Deseja realmente sair?",
             "Confirmação",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

