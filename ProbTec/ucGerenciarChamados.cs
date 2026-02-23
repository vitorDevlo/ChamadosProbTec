using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.NetworkInformation;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.CodeDom;
using System.Configuration;

namespace ProbTec
{
    public partial class ucGerenciarChamados : UserControl
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private object nomeBanco;
        private int ultimoChamadoId = 0;


        public ucGerenciarChamados()
        {
            InitializeComponent();
        }

        private void ucGerenciarChamados_Load(object sender, EventArgs e)
        {
            CarregarContratos();
            CarregarOcorrencias();
            datFlInicio.Format = DateTimePickerFormat.Short;
            datFlFim.Format = DateTimePickerFormat.Short;
            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Visible = true;
        }



        // SELECIONAR CONTRATO
        public event Action<int> ContratoSelecionado;
        private void cmbContratos_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (cmbContratos.SelectedIndex >= 0)
            {
                DataRowView drv = cmbContratos.SelectedItem as DataRowView;
                if (drv != null)
                {
                    string nomeBanco = drv["Banco"].ToString();
                    int CodLoginDb = Convert.ToInt32(drv["CodLoginDb"]);

                    CarregarEquipamentos(nomeBanco);
                    ContratoSelecionado?.Invoke(CodLoginDb);
                }
            }
        }

        // CARREGAR CONTRATOS
        private void CarregarContratos()
        {
            string query = "PPSelContratosChamados";
            DataTable contratos = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(contratos);
                        }
                    }
                }



                BindingSource bdsContratos = new BindingSource();
                bdsContratos.DataSource = contratos;
                cmbContratos.DataSource = bdsContratos;
                cmbContratos.DisplayMember = "NomContrato";
                cmbContratos.ValueMember = "CodLoginDb";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SELECIONAR EQUIPAMENTO
        private void cmbEquipamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipamentos.SelectedValue == null)
                return;
            string equipamentoSelecionado = cmbEquipamentos.Text;
            RecarregarDadosGrid(equipamentoSelecionado);
        }

        // CARREGAR EQUIPAMENTOS
        private void CarregarEquipamentos(string Banco)
        {
            string connContrato = $"Server=192.168.0.22;Database={Banco};User Id=vox41;Password=vox41;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connContrato))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("PPSelEquipamento", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    cmbEquipamentos.DisplayMember = "NumSerie";
                    cmbEquipamentos.ValueMember = "CodEquipamento";
                    cmbEquipamentos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar equipamentos do banco {Banco}:\n{ex.Message}");
            }
        }

        // CARREGAR OCORRÊNCIAS
        private void CarregarOcorrencias()
        {

            string query = "PPSelChamadoOcorrencias";
            DataTable ocorrencia = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ocorrencia);
                        }
                    }
                }
                BindingSource bdsOcorrencia = new BindingSource();
                bdsOcorrencia.DataSource = ocorrencia;
                cmbOcorrencia.DataSource = bdsOcorrencia;
                cmbOcorrencia.DisplayMember = "DescOcorrencia";
                cmbOcorrencia.ValueMember = "CodOcorrencia";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // GRID CHAMADOS
        private void dvgChamadosAbertos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == dvgChamados.Columns["RESPONDER"].Index && e.RowIndex >= 0)
            {
                int idChamado = Convert.ToInt32(dvgChamados.Rows[e.RowIndex].Cells["ID"].Value);
                string tituloOcorrencia = dvgChamados.Rows[e.RowIndex].Cells["OCORRÊNCIA"].Value.ToString();
                string tituloCompleto = $"ID: {idChamado} - {tituloOcorrencia}";

                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is ucChamadosAbertos)
                    {
                        this.Controls.Remove(ctrl);
                        break;
                    }
                }
                ucResponderChamados responderUC = new ucResponderChamados(idChamado);
                responderUC.Dock = DockStyle.Fill;
                this.Controls.Add(responderUC);
                responderUC.BringToFront();
            }
        }

        //CARREGAR DADOS NA GRID
        public void RecarregarDadosGrid(string equipamentoSelecionado = null)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoVisual";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    if (string.IsNullOrEmpty(equipamentoSelecionado))
                    {
                        return;
                    }

                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NumSerie", equipamentoSelecionado);

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgChamados.DataSource = dataTable;

                        if (dataTable.Rows.Count >= 0)
                        {
                            this.dvgChamados.Columns["ID"].Width = 47;
                            this.dvgChamados.Columns["EQUIPAMENTO"].Width = 110;
                            this.dvgChamados.Columns["OCORRÊNCIA"].Width = 400;
                            this.dvgChamados.Columns["INICIO"].Width = 85;
                            this.dvgChamados.Columns["FIM"].Width = 85;
                            this.dvgChamados.Columns["STATUS"].Width = 110;
                            this.dvgChamados.DefaultCellStyle.Font = new Font(this.dvgChamados.Font.FontFamily, 9F, FontStyle.Regular);
                            this.dvgChamados.ColumnHeadersHeight = 30;
                            this.dvgChamados.RowTemplate.Height = 30;
                            this.dvgChamados.EnableHeadersVisualStyles = false;
                            this.dvgChamados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                            this.dvgChamados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                            this.dvgChamados.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                            this.dvgChamados.BorderStyle = BorderStyle.None;
                            this.dvgChamados.CellBorderStyle = DataGridViewCellBorderStyle.None;
                            this.dvgChamados.DefaultCellStyle.BackColor = Color.White;
                            this.dvgChamados.DefaultCellStyle.ForeColor = Color.Black;
                            this.dvgChamados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(170, 204, 255);
                            this.dvgChamados.DefaultCellStyle.SelectionForeColor = Color.Black;
                            this.dvgChamados.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                            this.dvgChamados.RowHeadersVisible = false;
                            this.dvgChamados.AllowUserToResizeColumns = false;
                            this.dvgChamados.AllowUserToResizeRows = false;
                            this.dvgChamados.ReadOnly = true;
                            this.dvgChamados.AllowUserToAddRows = false;
                            this.dvgChamados.AllowUserToDeleteRows = false;
                            this.dvgChamados.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            this.dvgChamados.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            this.dvgChamados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                            this.dvgChamados.Columns["EQUIPAMENTO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgChamados.Columns["OCORRÊNCIA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgChamados.Columns["STATUS"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgChamados.Columns["INICIO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgChamados.Columns["FIM"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgChamados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


                            DataGridViewButtonColumn btnAbrir = new DataGridViewButtonColumn();
                            btnAbrir.Name = "RESPONDER";
                            btnAbrir.HeaderText = "DETALHES";
                            btnAbrir.Text = "ABRIR";
                            btnAbrir.UseColumnTextForButtonValue = true;
                            btnAbrir.Width = 100;

                            if (dvgChamados.Columns.Contains("RESPONDER") == false)
                            {
                                dvgChamados.Columns.Add(btnAbrir);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados do chamado ({procedureName}):\n{ex.Message}");
            }
        }


        private void NotificarBalao(string mensagem)
        {
            if (notifyIcon1.Icon == null)
                notifyIcon1.Icon = SystemIcons.Exclamation;

            notifyIcon1.BalloonTipTitle = "Novo Chamado";
            notifyIcon1.BalloonTipText = mensagem;
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(3000);
        }


        // BOTÃO NOVO CHAMADO
        private void iconButton2_Click(object sender, EventArgs e)
        {

            if (cmbContratos.SelectedValue == null || cmbEquipamentos.SelectedValue == null || cmbOcorrencia.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecione um contrato, equipamento e motivo.");
                return;
            }

            int codusuarioA = SessaoUsuario.CodUsuarioLogado;
            string conn = conexao;
            string procedureName = "PPInsChamado";
            try
            {
                if (cmbContratos.SelectedValue == null || cmbEquipamentos.SelectedValue == null || cmbOcorrencia.SelectedValue == null)
                {
                    MessageBox.Show("Por favor, selecione um contrato, equipamento e motivo.");
                    return;
                }
                DateTime dataFalhaInicio = datFlInicio.Value.Date;
                DateTime dataFalhalFim = datFlFim.Value.Date;
                int codEquipamento = Convert.ToInt32(cmbEquipamentos.SelectedValue);
                int codOcorrencia = Convert.ToInt32(cmbOcorrencia.SelectedValue);
                string aberturaDescricao = txtObservacao.Text;
                string numSerie = cmbEquipamentos.Text;
                object banco = cmbContratos.SelectedValue;
                DateTime datAbertura = DateTime.Now;
                dataFalhaInicio = datFlInicio.Value.Date;
                dataFalhalFim = datFlFim.Value.Date;


                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(procedureName, connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CodEquipamento", codEquipamento);
                    cmd.Parameters.AddWithValue("@CodOcorrencia", codOcorrencia);
                    cmd.Parameters.AddWithValue("@DatAbertura", datAbertura);
                    cmd.Parameters.AddWithValue("@AberturaDescricao", aberturaDescricao);
                    cmd.Parameters.AddWithValue("@NumSerie", numSerie);
                    cmd.Parameters.AddWithValue("@Banco", banco);
                    cmd.Parameters.AddWithValue("@CodUsuarioA", codusuarioA);
                    cmd.Parameters.AddWithValue("@DatFlInicio", dataFalhaInicio);
                    cmd.Parameters.AddWithValue("@DatFlFim", dataFalhalFim);


                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        int novoCodChamado = Convert.ToInt32(result);

                        string mensagemNotificacao = string.Format(
                       "Novo Chamado Aberto #{0}!\nEquipamento: {1}\nOcorrência: {2}",
                          novoCodChamado, cmbEquipamentos.Text, cmbOcorrencia.Text);

                        NotificarBalao(mensagemNotificacao);
                        MessageBox.Show($"Chamado enviado com sucesso! Número é: {novoCodChamado}");
                        CarregarChamadosDoEquipamento();

                        ucChamadosAbertos userControl = this.Controls.Find("ucChamadosAbertos", true).FirstOrDefault() as ucChamadosAbertos;
                        if (userControl != null)
                        {
                            RecarregarDadosGrid();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Chamado enviado com sucesso, mas o ID do novo chamado não foi retornado.");
                        ucChamadosAbertos userControl = this.Controls.Find("ucChamadosAbertos", true).FirstOrDefault() as ucChamadosAbertos;

                        if (userControl != null)
                        {
                            RecarregarDadosGrid();
                        }
                    }
                }
            }
            catch (System.Data.SqlClient.SqlException sqlEx)
            {

                if (sqlEx.Message.Contains("Já existe um chamado em aberto ou em andamento"))
                {
                    MessageBox.Show("Já existe um chamado em aberto ou em andamento", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {

                    MessageBox.Show($"Erro de Banco de Dados: {nomeBanco}:\n{sqlEx.Message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao enviar chamado: {nomeBanco}:\n{ex.Message}");
            }
        }



        // BOTÃO DE EDITAR CHAMADO
        private void iconButton3_Click(object sender, EventArgs e)
        {

            if (dvgChamados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecione a linha do chamado que deseja editar.",
                                "Nenhuma Linha Selecionada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }


            DataGridViewRow selectedRow = dvgChamados.SelectedRows[0];
            const string STATUS_PERMITIDO = "Em aberto";
            string statusAtual = (selectedRow.Cells["STATUS"].Value != null)
                                     ? selectedRow.Cells["STATUS"].Value.ToString()
                                     : string.Empty;


            if (statusAtual.Equals(STATUS_PERMITIDO, StringComparison.OrdinalIgnoreCase))
            {
                DialogResult dialogResult = MessageBox.Show(
                    "Tem certeza que deseja editar o chamado com ID: " + selectedRow.Cells["ID"].Value.ToString() + "?",
                    "Confirmação de Edição",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {

                    int idChamado = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                    FormEditarChamado editarChamadoForm = new FormEditarChamado(idChamado);

                    editarChamadoForm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show($"Você só pode editar chamados com o status '{STATUS_PERMITIDO}'. O status atual é '{statusAtual}'.",
                "Ação Não Permitida",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
            }
        }

        // BOTÃO EXCLUIR CHAMADO
        private void iconButton1_Click(object sender, EventArgs e)
        {

            if (dvgChamados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecione a linha do chamado que deseja apagar.",
                                "Nenhuma Linha Selecionada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = dvgChamados.SelectedRows[0];

            const string STATUS_PERMITIDO = "Em aberto";
            string statusAtual = (selectedRow.Cells["STATUS"].Value != null)
                                 ? selectedRow.Cells["STATUS"].Value.ToString()
                                 : string.Empty;


            if (statusAtual.Equals(STATUS_PERMITIDO, StringComparison.OrdinalIgnoreCase))
            {
                DialogResult dialogResult = MessageBox.Show(
                    "Tem certeza que deseja apagar o chamado com ID: " + selectedRow.Cells["ID"].Value.ToString() + "?",
                    "Confirmação de Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.Yes)
                {
                    int idChamado = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                    bool excluidoComSucesso = ExcluirChamado(idChamado);

                    if (excluidoComSucesso)
                    {
                        dvgChamados.Rows.RemoveAt(selectedRow.Index);
                        MessageBox.Show("Chamado excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Falha ao excluir o chamado no banco de dados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show($"Você só pode apagar chamados com o status '{STATUS_PERMITIDO}'. O status atual é '{statusAtual}'.",
                "Ação Não Permitida",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
            }
        }
        private bool ExcluirChamado(int chamadoID)
        {

            int codusuarioE = SessaoUsuario.CodUsuarioLogado;

            string conn = conexao;
            string procedureName = "PPDelChamado";


            using (SqlConnection connection = new SqlConnection(conn))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CodChamados", chamadoID);
                    command.Parameters.AddWithValue("@CodusuarioE", codusuarioE);


                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao tentar excluir o chamado usando a procedure: " + ex.Message, "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }


        private void CarregarChamadosDoEquipamento()
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoVisual";
            string numSerie = cmbEquipamentos.Text; 

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    using (SqlCommand command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@NumSerie", numSerie);
                        connection.Open();

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();

                        dataAdapter.Fill(dataTable);
                        dvgChamados.DataSource = dataTable; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar registros: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÃO ATUALIZAR GRID
        private void iconButton4_Click(object sender, EventArgs e)
        {

            string conn = conexao;
            string procedureName = "PPSelChamadoVisual";
            string numSerie = cmbEquipamentos.Text;


            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    using (SqlCommand command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@NumSerie", numSerie);
                        connection.Open();

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();

                        dataAdapter.Fill(dataTable);
                        dvgChamados.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar registros: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void datFlInicio_ValueChanged(object sender, EventArgs e)
        {

        }
        private void cmbOcorrencia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        //Botão Lixeira
        private void iconButton5_Click(object sender, EventArgs e)
        {
            FormLixeira formLixeira = new FormLixeira();
            formLixeira.ShowDialog();
        }


    }
}
