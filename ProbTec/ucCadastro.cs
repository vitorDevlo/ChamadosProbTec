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
            CarregarUsuariosContratos();
            CarregarContratos();
            CarregarUsuariosTelas();
            CarregarTelas();
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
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
        

        // PERMISSÃO USUÁRIO TELAS
        private void cmbUsuariosos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUsuariosTelas.SelectedValue == null) return;

            int idUsuario = Convert.ToInt32(cmbUsuariosTelas.SelectedValue);

            for (int i = 0; i < clbTelas.Items.Count; i++)
                clbTelas.SetItemChecked(i, false);

            List<int> permissoes = new List<int>();

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPSelPermissoesUserChamado", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())

                    permissoes.Add(Convert.ToInt32(dr["TelaAcesso"]));
            }

            if (permissoes.Count == clbTelas.Items.Count)
            {
                ckTodasTelas.CheckedChanged -= ckTodasTelas_CheckedChanged;
                ckTodasTelas.Checked = true;
                ckTodasTelas.CheckedChanged += ckTodasTelas_CheckedChanged;

                for (int i = 0; i < clbTelas.Items.Count; i++)
                    clbTelas.SetItemChecked(i, true);

                return;
            }
            else
            {
                ckTodasTelas.Checked = false;
            }

            for (int i = 0; i < clbTelas.Items.Count; i++)
            {
                dynamic item = clbTelas.Items[i];


                if (permissoes.Contains(Convert.ToInt32(item.IdAplicacoes)))
                {
                    clbTelas.SetItemChecked(i, true);
                }
            }
        }

        // TODAS TELAS
        private void ckTodasTelas_CheckedChanged(object sender, EventArgs e)
        {
            bool marcar = ckTodasTelas.Checked;

            for (int i = 0; i < clbTelas.Items.Count; i++)
                clbTelas.SetItemChecked(i, marcar);
        }

        // CARREGA NOME E ID DO USUARIO
        private void CarregarUsuariosTelas()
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
                cmbUsuariosTelas.DataSource = usuarios;
                cmbUsuariosTelas.DisplayMember = "Nome";
                cmbUsuariosTelas.ValueMember = "IdUsuario";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public class TelaItem
        {
            public string NomAplicacoes { get; set; }
            public int IdAplicacoes { get; set; }

            public override string ToString()
            {
                return NomAplicacoes;
            }
        }


        // CARREGA AS TELAS DISPONÍVEIS
        private void CarregarTelas()
        {
            clbTelas.Items.Clear();
            clbTelas.Font = new Font("Segoe UI", 12F);
            clbTelas.DrawMode = DrawMode.OwnerDrawFixed;
            clbTelas.ItemHeight = 28;

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPSelTelasChamados", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clbTelas.Items.Add(

                        new TelaItem
                        {
                            NomAplicacoes = dr["NomAplicacoes"].ToString(),
                            IdAplicacoes = Convert.ToInt32(dr["IdAplicacoes"])
                        },
                        false
                    );
                }
            }
        }

        private DataTable CriarTablePermissoesTelas()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdAplicacoes", typeof(int));
            return dt;
        }

     

        private void iconButton4_Click(object sender, EventArgs e)
        {
            if (cmbUsuariosTelas.SelectedValue == null)
            {
                MessageBox.Show("Selecione um usuário primeiro.", "Erro de Seleção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuarioSelecionado = Convert.ToInt32(cmbUsuariosTelas.SelectedValue);

            DataTable dtPerm = CriarTablePermissoesTelas();

            for (int i = 0; i < clbTelas.Items.Count; i++)
            {
                if (clbTelas.GetItemChecked(i))
                {
                    dynamic item = clbTelas.Items[i];
                    dtPerm.Rows.Add(Convert.ToInt32(item.IdAplicacoes));
                }
            }

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPInsPerUserChamado", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioSelecionado);

                var parametro = cmd.Parameters.AddWithValue("@ListaPermissoes", dtPerm);
                parametro.SqlDbType = SqlDbType.Structured;
           
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Permissões atualizadas!", "OK", MessageBoxButtons.OK);
        }


        //--- PERMISSÃO USUARIO CONTRATOS ---//
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbUserContrato.SelectedValue == null) return;

            int idUsuario = Convert.ToInt32(cmbUserContrato.SelectedValue);

            for (int i = 0; i < clbContratos.Items.Count; i++)
            clbContratos.SetItemChecked(i, false);
         
            List<int> permissoes = new List<int>();

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPSelPermissaoContratos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                  
                permissoes.Add(Convert.ToInt32(dr["ContratoAcesso"]));
            }


            if (permissoes.Count == clbContratos.Items.Count)
            {
                ckTodosContratos.CheckedChanged -= ckTodosContratos_CheckedChanged;
                ckTodosContratos.Checked = true;
                ckTodosContratos.CheckedChanged += ckTodosContratos_CheckedChanged;

                for (int i = 0; i < clbContratos.Items.Count; i++)
                    clbContratos.SetItemChecked(i, true);

                return;
            }
            else
            {
                ckTodosContratos.Checked = false;
            }

            for (int i = 0; i < clbContratos.Items.Count; i++)
            {
                dynamic item = clbContratos.Items[i];


                if (permissoes.Contains(Convert.ToInt32(item.CodLoginDb)))
                {
                    clbContratos.SetItemChecked(i, true);
                }
            }       
        }


        private void ckTodosContratos_CheckedChanged(object sender, EventArgs e)
        {
            bool marcar = ckTodosContratos.Checked;

            for (int i = 0; i < clbContratos.Items.Count; i++)
                clbContratos.SetItemChecked(i, marcar);
        }



        private void CarregarUsuariosContratos()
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
                cmbUserContrato.DataSource = usuarios;
                cmbUserContrato.DisplayMember = "Nome";
                cmbUserContrato.ValueMember = "IdUsuario";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class ContratoItem
        {
            public string Nome { get; set; }
            public int CodLoginDb { get; set; }

            public override string ToString()
            {
                return Nome; 
            }
        }

        private void CarregarContratos()
        {
            clbContratos.Items.Clear();
            clbContratos.Font = new Font("Segoe UI", 12F);
            clbContratos.DrawMode = DrawMode.OwnerDrawFixed;
            clbContratos.ItemHeight = 28;

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPSelContratosChamados", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clbContratos.Items.Add(

                        new ContratoItem
                        {
                            Nome = dr["NomContrato"].ToString(),
                            CodLoginDb = Convert.ToInt32(dr["CodLoginDb"])
                        },
                        false
                    );
                }
            }
        }

        private DataTable CriarTablePermissoes()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CodLoginDb", typeof(int));
            return dt;
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            if (cmbUserContrato.SelectedValue == null)
            {
                MessageBox.Show("Selecione um usuário primeiro.", "Erro de Seleção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuarioSelecionado = Convert.ToInt32(cmbUserContrato.SelectedValue);

            DataTable dtPerm = CriarTablePermissoes();

            for (int i = 0; i < clbContratos.Items.Count; i++)
            {
                if (clbContratos.GetItemChecked(i))
                {
                    dynamic item = clbContratos.Items[i];
                    dtPerm.Rows.Add(Convert.ToInt32(item.CodLoginDb));
                }
            }

            using (SqlConnection conn = new SqlConnection(conexao))
            using (SqlCommand cmd = new SqlCommand("PPInsPerUserChamadoContrato", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioSelecionado);

                var parametro = cmd.Parameters.AddWithValue("@ListaPermissoes", dtPerm);
                parametro.SqlDbType = SqlDbType.Structured;
                parametro.TypeName = "dbo.TipoPermissaoContratos";

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Permissões atualizadas!", "OK", MessageBoxButtons.OK);
        }

        private void clbContratos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}
