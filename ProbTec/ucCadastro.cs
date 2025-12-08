using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ucCadastro : UserControl
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public ucCadastro()
        {
            InitializeComponent();
            CarregarSetores();
            CarregarFuncao();
            CarregarUsuarios();
            SalvarPermissoesUsuario();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        // CARREGAR SETORES 
        private void CarregarSetores()
        {

            string procedureName = "PPSelChamadoSetor";

            DataTable setores = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(setores);
                        }
                    }
                }

                cmbSetor.DataSource = setores;
                cmbSetor.DisplayMember = "NomSetor";
                cmbSetor.ValueMember = "IdSetor";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CARREGAR FUNÇÃO
        private void CarregarFuncao()
        {

            string procedureName = "PPSelChamadoFuncao";

            DataTable funcoes = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(funcoes);
                        }
                    }
                }

                cmbFuncao.DataSource = funcoes;
                cmbFuncao.DisplayMember = "NomFuncao";
                cmbFuncao.ValueMember = "IdFuncao";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÃO CADASTRO AO USUÁRIO
        private void iconButton1_Click_1(object sender, EventArgs e)
        {
            string procedureName = "PPInsUserChamado";
            const string padraoSenhaNumerica = @"^\d{4}$";

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmarSenha.Text) ||
                cmbSetor.SelectedIndex == -1 ||
                cmbFuncao.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(txtSenha.Text, padraoSenhaNumerica))
            {
                MessageBox.Show("A senha deve conter exatamente 4 dígitos numéricos.", "Erro de Senha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Clear();
                txtConfirmarSenha.Clear();
                txtSenha.Focus();
                return;
            }

            if (txtSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("A senha e a confirmação de senha não coincidem.", "Erro de Senha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Clear();
                txtConfirmarSenha.Clear();
                txtSenha.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexao))
            {
                using (SqlCommand command = new SqlCommand(procedureName, conn))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Nome", txtNome.Text);
                    command.Parameters.AddWithValue("@Senha", txtSenha.Text);
                    command.Parameters.AddWithValue("@Setor", cmbSetor.Text);
                    command.Parameters.AddWithValue("@Funcao", cmbFuncao.Text);
                    try
                    {
                        conn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            MessageBox.Show($"Usuário '{txtNome.Text}' cadastrado com sucesso! ID: {result}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Não foi possível cadastrar o usuário. Verifique se os dados já existem.", "Falha no Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 50000)
                        {
                            MessageBox.Show(ex.Message, "Usuário Existente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show($"Erro de Banco de Dados: {ex.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ocorreu um erro: {ex.Message}", "Erro Geral", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // CARREGAR USUÁRIOS NO CMB
        private void CarregarUsuarios()
        {
            string procedureName = "PPSelUserChamado";
            DataTable usuarios = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(usuarios);
                        }
                    }
                }
                cmbUsuarios.DataSource = usuarios;
                cmbUsuarios.DisplayMember = "Nome";
                cmbUsuarios.ValueMember = "IdUsuario";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





                                                             //--- PERMISSÕES USUÁRIO ---//

        private void GravarPermissoes()
        {

            if (cmbUsuarios.SelectedValue == null)
            {
                MessageBox.Show("Selecione um usuário para atribuir as permissões.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int IdUsuarioConfigurado = (int) cmbUsuarios.SelectedValue;

            DataTable dtPermissoes = new DataTable();
            dtPermissoes.Columns.Add("IdAplicacao", typeof(int));


            if (chkTelaInicial.Checked)
            {
                dtPermissoes.Rows.Add(1);
            }
            if (chkGerenciarChamados.Checked)
            {
                dtPermissoes.Rows.Add(2);
            }
            if (chkChamadosAbertos.Checked)
            {
                dtPermissoes.Rows.Add(3);
            }
            if (chkChamadosFinalizados.Checked)
            {
                dtPermissoes.Rows.Add(4);
            }
            if (chkListaChamados.Checked)
            {
                dtPermissoes.Rows.Add(5);
            }
            if (chkResponderChamados.Checked)
            {
                dtPermissoes.Rows.Add(6);
            }
            if (chkVisualizarChamados.Checked)
            {
                dtPermissoes.Rows.Add(7);
            }
            if (chkAlertas.Checked)
            {
                dtPermissoes.Rows.Add(8);
            }
            if (chkCadastro.Checked)
            {
                dtPermissoes.Rows.Add(9);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand comando = new SqlCommand("[dbo].[PPInsPerUserChamado]", conn))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@IdUsuario", IdUsuarioConfigurado);

                        SqlParameter tvpParam = comando.Parameters.AddWithValue("@ListaPermissoes", dtPermissoes);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        tvpParam.TypeName = "dbo.TipoPermissaoChamado";
                        conn.Open();
                        comando.ExecuteNonQuery();

                        MessageBox.Show("Permissões salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erro ao salvar permissões: {ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro inesperado: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // BOTÃO GRAVAR PERMISSÕES
        private void iconButton2_Click(object sender, EventArgs e)
        {
            GravarPermissoes();
        }


        // SALVAR PERMISSÕES AO USUÁRIO SELECIONADO
        private void SalvarPermissoesUsuario() 
        {
            if (cmbUsuarios.SelectedValue == null)
            {
                MessageBox.Show("Selecione um usuário para atribuir as permissões.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int codUsuario = (int)cmbUsuarios.SelectedValue;

            DataTable dtPermissoes = new DataTable();
            dtPermissoes.Columns.Add("IdAplicacao", typeof(int));
            dtPermissoes.Columns.Add("IdUsuario", typeof(int));


            if (chkTelaInicial.Checked)
            {
                dtPermissoes.Rows.Add(1, codUsuario);
            }
            if (chkGerenciarChamados.Checked)
            {
                dtPermissoes.Rows.Add(2, codUsuario);
            }
            if (chkChamadosAbertos.Checked)
            {
                dtPermissoes.Rows.Add(3, codUsuario);
            }
            if (chkChamadosFinalizados.Checked)
            {
                dtPermissoes.Rows.Add(4, codUsuario);
            }
            if (chkListaChamados.Checked)
            {
                dtPermissoes.Rows.Add(5, codUsuario);
            }
            if (chkResponderChamados.Checked)
            {
                dtPermissoes.Rows.Add(6, codUsuario);
            }
            if (chkVisualizarChamados.Checked)
            {
                dtPermissoes.Rows.Add(7, codUsuario);
            }
            if (chkAlertas.Checked)
            {
                dtPermissoes.Rows.Add(8, codUsuario);
            }
            if (chkCadastro.Checked)
            {
                dtPermissoes.Rows.Add(9, codUsuario);
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
