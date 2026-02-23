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

namespace ProbTec
{
    public partial class ucChamadosFinalizados : UserControl
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;


        public ucChamadosFinalizados()
        {
            InitializeComponent();
            CarregarOcorrencias();
            CarregarContratos();
        }


        // GRID CHAMADOS FINALIZADOS
        private void dvgChamadosFinalizados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dvgChamadosFinalizados.Columns["RESPONDER"].Index && e.RowIndex >= 0)
            {
                int idChamado = Convert.ToInt32(dvgChamadosFinalizados.Rows[e.RowIndex].Cells["ID"].Value);
                string tituloOcorrencia = dvgChamadosFinalizados.Rows[e.RowIndex].Cells["OCORRÊNCIA"].Value.ToString();
                string tituloCompleto = $"ID: {idChamado} - {tituloOcorrencia}";

                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is ucChamadosFinalizados)
                    {
                        this.Controls.Remove(ctrl);
                        break;
                    }
                }
                ucVisualizarFinalizados visualizarUC = new ucVisualizarFinalizados(idChamado);
                visualizarUC.Dock = DockStyle.Fill;
                this.Controls.Add(visualizarUC);
                visualizarUC.BringToFront();
            }
        }

        //CARREGAR DADOS NA GRID
        public void RecarregarDadosGrid(string equipamentoSelecionado = null)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoVisualConcluido";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    object paramValue = string.IsNullOrWhiteSpace(equipamentoSelecionado) ? DBNull.Value : (object)equipamentoSelecionado;

                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CodChamados", equipamentoSelecionado);
                        cmd.Parameters.AddWithValue("@NomContrato", equipamentoSelecionado);
                        cmd.Parameters.AddWithValue("@NumSerie", equipamentoSelecionado);
                        cmd.Parameters.AddWithValue("@DatAbertura", equipamentoSelecionado);
                        cmd.Parameters.AddWithValue("@DatFechamento", equipamentoSelecionado);                   
                        cmd.Parameters.AddWithValue("@DescOcorrencia", equipamentoSelecionado);


                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgChamadosFinalizados.DataSource = dataTable;

                        AplicarFormatacaoGrid(dataTable.Rows.Count);

                    }
                }              
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados do chamado ({procedureName}):\n{ex.Message}");
            }
        }



        //TEXT ID
        private void txtId_TextChanged(object sender, EventArgs e)
        {
            TextBox txtId = sender as TextBox;
            if (txtId == null) return;

            if (int.TryParse(txtId.Text, out int idChamado) && idChamado > 0)
            {

                CarregarChamados(idChamado: txtId.Text);
            }
            else if (string.IsNullOrWhiteSpace(txtId.Text))
            {

                CarregarChamados();
            }
            else
            {
              
            }
        }
        public void CarregarPorId(int idChamado)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoVisualConcluido";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CodChamados", idChamado);
                        cmd.Parameters.AddWithValue("@NomContrato", DBNull.Value);
                        cmd.Parameters.AddWithValue("@NumSerie", DBNull.Value);
                        cmd.Parameters.AddWithValue("@DatAbertura", DBNull.Value);
                        cmd.Parameters.AddWithValue("@DatFechamento", DBNull.Value);
                        cmd.Parameters.AddWithValue("@DescOcorrencia", DBNull.Value);

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgChamadosFinalizados.DataSource = dataTable;

                        AplicarFormatacaoGrid(dataTable.Rows.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados do chamado por ID:\n{ex.Message}");
            }
        }



         //CMB CONTRATOS
         public event Action<int> ContratoSelecionado;
         private void cmbContratos_SelectedIndexChanged(object sender, EventArgs e)
         {

            if (cmbContratos.SelectedIndex >= 0)
            {
                DataRowView drv = cmbContratos.SelectedItem as DataRowView;
                if (drv != null)
                {
                    string nomeBanco = drv["Banco"].ToString();
                    string nomeContrato = drv["NomContrato"].ToString(); 
                    int CodLoginDb = Convert.ToInt32(drv["CodLoginDb"]);

                    CarregarEquipamentos(nomeBanco);
                    CarregarChamados(nomeContrato: nomeContrato);

                    ContratoSelecionado?.Invoke(CodLoginDb);
                }
            }
         }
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


        // NOVO MÉTODO: CARREGAR CHAMADOS COM FILTROS COMBINADOS
        public void CarregarChamados(
            string idChamado = null,
            string nomeContrato = null,
            string numSerie = null,
            string descOcorrencia = null,
            DateTime? datAbertura = null,
            DateTime? datFechamento = null)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoVisualConcluido";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        Func<object, object> GetParamValue = (value) =>
                        {
                            if (value == null || (value is string s && string.IsNullOrWhiteSpace(s)) || (value is int i && i <= 0))
                            {
                                return DBNull.Value;
                            }
                            return value;
                        };

                        cmd.Parameters.AddWithValue("@CodChamados", GetParamValue(idChamado));
                        cmd.Parameters.AddWithValue("@NomContrato", GetParamValue(nomeContrato));
                        cmd.Parameters.AddWithValue("@NumSerie", GetParamValue(numSerie));
                        cmd.Parameters.AddWithValue("@DatAbertura", GetParamValue(datAbertura));
                        cmd.Parameters.AddWithValue("@DatFechamento", GetParamValue(datFechamento));
                        cmd.Parameters.AddWithValue("@DescOcorrencia", GetParamValue(descOcorrencia));

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgChamadosFinalizados.DataSource = dataTable;

                        AplicarFormatacaoGrid(dataTable.Rows.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados dos chamados com filtros:\n{ex.Message}");
            }
        }


        //CMB EQUIPAMENTOS
        private void cmbEquipamentos_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbEquipamentos.SelectedValue == null)
                return;
            string equipamentoSelecionado = cmbEquipamentos.Text;
            CarregarChamados(numSerie: equipamentoSelecionado);
        }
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



        // FORMATAÇÃO GRID
        private void AplicarFormatacaoGrid(int rowCount)
        {
            if (rowCount >= 0)
            {
                this.dvgChamadosFinalizados.Columns["ID"].Width = 40;
                this.dvgChamadosFinalizados.Columns["CONTRATO"].Width = 150;
                this.dvgChamadosFinalizados.Columns["EQUIPAMENTO"].Width = 120;
                this.dvgChamadosFinalizados.Columns["OCORRÊNCIA"].Width = 300;
                this.dvgChamadosFinalizados.Columns["ABERTURA"].Width = 100;
                this.dvgChamadosFinalizados.Columns["FECHAMENTO"].Width = 100;
                this.dvgChamadosFinalizados.Columns["STATUS"].Width = 80;
                this.dvgChamadosFinalizados.DefaultCellStyle.Font = new Font(this.dvgChamadosFinalizados.Font.FontFamily, 9F, FontStyle.Regular);
                this.dvgChamadosFinalizados.ColumnHeadersHeight = 30;
                this.dvgChamadosFinalizados.RowTemplate.Height = 30;
                this.dvgChamadosFinalizados.EnableHeadersVisualStyles = false;
                this.dvgChamadosFinalizados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                this.dvgChamadosFinalizados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                this.dvgChamadosFinalizados.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                this.dvgChamadosFinalizados.BorderStyle = BorderStyle.None;
                this.dvgChamadosFinalizados.CellBorderStyle = DataGridViewCellBorderStyle.None;
                this.dvgChamadosFinalizados.DefaultCellStyle.BackColor = Color.White;
                this.dvgChamadosFinalizados.DefaultCellStyle.ForeColor = Color.Black;
                this.dvgChamadosFinalizados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(170, 204, 255);
                this.dvgChamadosFinalizados.DefaultCellStyle.SelectionForeColor = Color.Black;
                this.dvgChamadosFinalizados.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                this.dvgChamadosFinalizados.RowHeadersVisible = false;
                this.dvgChamadosFinalizados.AllowUserToResizeColumns = false;
                this.dvgChamadosFinalizados.AllowUserToResizeRows = false;
                this.dvgChamadosFinalizados.ReadOnly = true;
                this.dvgChamadosFinalizados.AllowUserToAddRows = false;
                this.dvgChamadosFinalizados.AllowUserToDeleteRows = false;
                this.dvgChamadosFinalizados.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                this.dvgChamadosFinalizados.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                this.dvgChamadosFinalizados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                this.dvgChamadosFinalizados.Columns["EQUIPAMENTO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["OCORRÊNCIA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["STATUS"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["ID"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["CONTRATO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["ABERTURA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.Columns["FECHAMENTO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                this.dvgChamadosFinalizados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


                DataGridViewButtonColumn btnAbrir = new DataGridViewButtonColumn();
                btnAbrir.Name = "RESPONDER";
                btnAbrir.HeaderText = "DETALHES";
                btnAbrir.Text = "ABRIR";
                btnAbrir.UseColumnTextForButtonValue = true;
                btnAbrir.Width = 79;

                if (dvgChamadosFinalizados.Columns.Contains("RESPONDER") == false)
                {
                    dvgChamadosFinalizados.Columns.Add(btnAbrir);
                }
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
        private void cmbOcorrencia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}
