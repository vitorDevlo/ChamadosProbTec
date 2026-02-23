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
        private const string StoredProcedureContratosAcesso = "PPSelPermissaoContratos";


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

            (List<int> permissoes, int idUsuarioLogado, List<int> contratos) = ObterDadosLogin(nome, senha);

            if (idUsuarioLogado > 0)
            {
                if (senha == "1234")
                {
                    MessageBox.Show("Este é o seu primeiro acesso. Por segurança, você deve alterar sua senha.", "Primeiro Acesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    string novaSenha = AbrirDialogoNovaSenha();

                    if (!string.IsNullOrEmpty(novaSenha))
                    {
                        if (AtualizarSenhaNoBanco(idUsuarioLogado, novaSenha))
                        {
                            MessageBox.Show("Senha atualizada com sucesso! Use a nova senha no próximo login.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            return; 
                        }
                    }
                    else
                    {
                        MessageBox.Show("A alteração de senha é obrigatória no primeiro acesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                SessaoUsuario.IniciarSessao(idUsuarioLogado, nome, contratos);
                Home formPrincipal = new Home();
                formPrincipal.AplicarPermissoes(permissoes);

                this.Hide();
                formPrincipal.ShowDialog();
                this.Show();

                txtSenha.Clear();         
                txtUsuario.Clear();
            }
            else
            {
                MessageBox.Show("Nome de usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string AbrirDialogoNovaSenha()
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 300;
                prompt.Height = 180;
                prompt.Text = "Cadastrar Nova Senha";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;

                Label textLabel = new Label() { Left = 20, Top = 20, Text = "Digite a nova senha:", Width = 250 };
                TextBox textBox = new TextBox() { Left = 20, Top = 45, Width = 240, UseSystemPasswordChar = true };
                Button confirmation = new Button() { Text = "Salvar", Left = 160, Width = 100, Top = 85, DialogResult = DialogResult.OK };

                prompt.Controls.Add(textBox);
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }

        // MÉTODO PARA SALVAR A NOVA SENHA NO BANCO
        private bool AtualizarSenhaNoBanco(int idUsuario, string novaSenha)
        {
            if (novaSenha == "1234")
            {
                MessageBox.Show("A nova senha não pode ser '1234'.");
                return false;
            }

            using (SqlConnection conn = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand("PPUpdSenhaUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@NovaSenha", novaSenha);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao atualizar senha: {ex.Message}");
                        return false;
                    }
                }
            }
        }


    
        // MÉTODO PARA OBTER DADOS DE LOGIN
        private (List<int> Permissoes, int IdUsuarioLogado, List<int> contratos) ObterDadosLogin(string nome, string senha)
        {          
            List<int> permissoes = new List<int>();
            int idUsuarioLogado = 0;
            List<int> contratos = new List<int>();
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
                                    if (idUsuarioLogado == 0 && !reader.IsDBNull(idUsuarioOrdinal))
                                    {
                                        idUsuarioLogado = reader.GetInt32(idUsuarioOrdinal);
                                    }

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

            using (SqlConnection conn = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand(StoredProcedureContratosAcesso, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioLogado);

                    try
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    contratos.Add(reader.GetInt32(reader.GetOrdinal("ContratoAcesso")));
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
 
            return (permissoes, idUsuarioLogado, contratos);
        }



        //BOTÃO SAIR
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ckAlterarSenha_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

