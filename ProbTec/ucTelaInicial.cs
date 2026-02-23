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
    public partial class ucTelaInicial : UserControl
    {
        
        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int idAlerta;

        public ucTelaInicial()
        {
            InitializeComponent();
        }


        private void ucTelaInicial_Load(object sender, EventArgs e)
        {
            int codChamadoParaContagem = 1;
            pnlFinalizados.BackColor = Color.FromArgb(76, 175, 80);
            pnlAbertos.BackColor = Color.FromArgb(17, 79, 121);
            AtualizarChamadosContagemAbertos(codChamadoParaContagem, lblQuatAbertos);
            AtualizarChamadosContagemEmAndamento(codChamadoParaContagem, lblQuatEmAndamento);
            AtualizarChamadosContagemFinalizados(codChamadoParaContagem, lblQuatFinalizados);
            CarregarChamadosRecentes();
            RecarregarDadosGrid();

            Timer timerAlertas = new Timer();
            timerAlertas.Interval = 10000; 
            timerAlertas.Tick += (s, ev) => RecarregarDadosGrid();
            timerAlertas.Start();



        }

 
        private void AtualizarChamadosContagemAbertos(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralAbertos";
            int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;


            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);
                        command.Parameters.AddWithValue("@IdUsuario", idUsuarioDoBanco);


                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            label.Text = result.ToString();
                        }
                        else
                        {
                            label.Text = "0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }
        private void AtualizarChamadosContagemEmAndamento(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralEmAndamento";
            int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;


            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);
                        command.Parameters.AddWithValue("@IdUsuario", idUsuarioDoBanco);


                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            label.Text = result.ToString();
                        }
                        else
                        {
                            label.Text = "0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }
        private void AtualizarChamadosContagemFinalizados(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralFinalizados";
            int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);
                        command.Parameters.AddWithValue("@IdUsuario", idUsuarioDoBanco);

                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            label.Text = result.ToString();
                        }
                        else
                        {
                            label.Text = "0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }

        private void CarregarChamadosRecentes()
        {
            string conn = conexao;
            string procedureName = "PPSelChamadosRecentes";
            int CodStatus = 1;

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@CodStatus", SqlDbType.Int).Value = CodStatus;
                        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = SessaoUsuario.CodUsuarioLogado;

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgRecemAbertos.DataSource = dataTable;

                        if (dataTable.Rows.Count >= 0)
                        {
                            this.dvgRecemAbertos.Columns["ID"].Width = 47;
                            this.dvgRecemAbertos.Columns["CONTRATO"].Width = 150;
                            this.dvgRecemAbertos.Columns["EQUIPAMENTO"].Width = 125;
                            this.dvgRecemAbertos.Columns["OCORRÊNCIA"].Width = 350;                 
                            this.dvgRecemAbertos.DefaultCellStyle.Font = new Font(this.dvgRecemAbertos.Font.FontFamily, 9F, FontStyle.Regular);
                            this.dvgRecemAbertos.ColumnHeadersHeight = 30;
                            this.dvgRecemAbertos.RowTemplate.Height = 30;
                            this.dvgRecemAbertos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                            this.dvgRecemAbertos.EnableHeadersVisualStyles = false;
                            this.dvgRecemAbertos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                            this.dvgRecemAbertos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                            this.dvgRecemAbertos.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                            this.dvgRecemAbertos.BorderStyle = BorderStyle.None;
                            this.dvgRecemAbertos.CellBorderStyle = DataGridViewCellBorderStyle.None;
                            this.dvgRecemAbertos.DefaultCellStyle.BackColor = Color.White;
                            this.dvgRecemAbertos.DefaultCellStyle.ForeColor = Color.Black;
                            this.dvgRecemAbertos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(170, 204, 255);
                            this.dvgRecemAbertos.DefaultCellStyle.SelectionForeColor = Color.Black;
                            this.dvgRecemAbertos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                            this.dvgRecemAbertos.RowHeadersVisible = false;
                            this.dvgRecemAbertos.AllowUserToResizeColumns = false;
                            this.dvgRecemAbertos.AllowUserToResizeRows = false;
                            this.dvgRecemAbertos.ReadOnly = true;
                            this.dvgRecemAbertos.AllowUserToAddRows = false;
                            this.dvgRecemAbertos.AllowUserToDeleteRows = false;
                            this.dvgRecemAbertos.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            this.dvgRecemAbertos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            this.dvgRecemAbertos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                            this.dvgRecemAbertos.Columns["CONTRATO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgRecemAbertos.Columns["EQUIPAMENTO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgRecemAbertos.Columns["OCORRÊNCIA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                            this.dvgRecemAbertos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados do chamado ({procedureName}):\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CentralizarLabel()
        {
            lblQuatAbertos.Location = new Point(
            (pnlAbertos.Width - lblQuatAbertos.Width) / 2,
            (pnlAbertos.Height - lblQuatAbertos.Height) / 2 + 15
            );

            lblQuatEmAndamento.Location = new Point(
                (pnlEmAndamento.Width - lblQuatEmAndamento.Width) / 2,
                (pnlEmAndamento.Height - lblQuatEmAndamento.Height) / 2 + 15
            );

            lblQuatFinalizados.Location = new Point(
                (pnlFinalizados.Width - lblQuatFinalizados.Width) / 2,
                (pnlFinalizados.Height - lblQuatFinalizados.Height) / 2 + 15
            );
        }
        private void pnlAbertos_Paint(object sender, PaintEventArgs e)
        {
            CentralizarLabel();
        }
        private void pnlEmAndamento_Paint(object sender, PaintEventArgs e)
        {
            CentralizarLabel();
        }
        private void pnlFinalizados_Paint(object sender, PaintEventArgs e)
        {
            CentralizarLabel();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblQuatAbertos_Click(object sender, EventArgs e)
        {

        }
        private void dvgRecemAbertos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        // botão adicionar
        private void iconButton2_Click(object sender, EventArgs e)
        {
            FormAlertas formAlertas = new FormAlertas();
            formAlertas.ShowDialog();
        }


        // ALERTAS VISUAIS NA TELA INICIAL
        public void RecarregarDadosGrid(string equipamentoSelecionado = null)
        {
            using (SqlConnection connection = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand("PPSelChamadoAlertaVisual", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@NumSerie", SqlDbType.VarChar).Value =
                    string.IsNullOrEmpty(equipamentoSelecionado) ? (object)DBNull.Value : equipamentoSelecionado;

                    cmd.Parameters.Add("@codAlerta", SqlDbType.Int).Value = DBNull.Value;
                    cmd.Parameters.Add("@NomContrato", SqlDbType.VarChar).Value = DBNull.Value;
                    //cmd.Parameters.Add("@DescOcorrencia", SqlDbType.NVarChar).Value = DBNull.Value;
                    //cmd.Parameters.Add("@DatFlInicio", SqlDbType.Date).Value = DBNull.Value;
                    //cmd.Parameters.Add("@DatFlFim", SqlDbType.Date).Value = DBNull.Value;

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    flowPainelAlertas.Controls.Clear();

                    foreach (DataRow row in dataTable.Rows)
                    {
                        int idAlerta = Convert.ToInt32(row["ID"]);
                        string contrato = row["CONTRATO"].ToString();
                        string serie = row["EQUIPAMENTO"].ToString();

                        Panel card = CriarCardAlerta(idAlerta, contrato, serie);
                        flowPainelAlertas.Controls.Add(card);
                    }
                }
            }
        }

        // CARD DE ALERTAS
        private Panel CriarCardAlerta(int idAlerta, string contrato, string serie)
        {
            Panel pnlCard = new Panel();
            pnlCard.Size = new Size(290, 60);
            pnlCard.BackColor = Color.FromArgb(220, 53, 34); ;
            pnlCard.Padding = new Padding(10);
            pnlCard.Dock = DockStyle.Top;
            pnlCard.Margin = new Padding(0, 0, 0, 8);

            Label lblContrato = new Label();
            lblContrato.Text = contrato;
            lblContrato.ForeColor = Color.White;
            lblContrato.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblContrato.AutoSize = true;
            lblContrato.Location = new Point(10, 10);

            Label lblSerie = new Label();
            lblSerie.Text = serie;
            lblSerie.ForeColor = Color.White;
            lblSerie.Font = new Font("Segoe UI", 9);
            lblSerie.AutoSize = true;
            lblSerie.Location = new Point(10, 30);

            Button btnVisualizar = new Button();
            btnVisualizar.Text = "Visualizar";
            btnVisualizar.Size = new Size(80, 30);
            btnVisualizar.Location = new Point(pnlCard.Width - 90, 15);
            btnVisualizar.BackColor = Color.FromArgb(240, 240, 240); 
            btnVisualizar.FlatStyle = FlatStyle.Flat;
            btnVisualizar.FlatAppearance.BorderSize = 0;
            btnVisualizar.Cursor = Cursors.Hand;
            btnVisualizar.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            btnVisualizar.Click += (s, e) => {
                FormAlertasDesc frm = new FormAlertasDesc(idAlerta);
                frm.ShowDialog();
            };

            pnlCard.Controls.Add(lblContrato);
            pnlCard.Controls.Add(lblSerie);
            pnlCard.Controls.Add(btnVisualizar);

            return pnlCard;
        }


        private void flowPainelAlertas_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblQuatEmAndamento_Click(object sender, EventArgs e)
        {

        }

        private void lblQuatFinalizados_Click(object sender, EventArgs e)
        {

        }
    }
}
