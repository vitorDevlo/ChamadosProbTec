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
    public partial class ucQuinzenal : UserControl
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private DateTime datFlInicio = DateTime.Now.AddDays(-15);
        private DateTime datFlFim = DateTime.Now;
        private int idPeriodoAtual;


        public ucQuinzenal()
        {
            InitializeComponent();
            RecarregarDadosGrid();
            btnAddContrato.Visible = false;
            flowContratos.Visible = false;
        }
        private void ucQuinzenal_Load(object sender, EventArgs e)
        {
            Timer timer = new Timer();
            timer.Interval = 10000;
            timer.Tick += (s, ev) => RecarregarDadosGridContratos();
            timer.Start();
        }


        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            using (FormEnviarPeriodoQuinzenal form = new FormEnviarPeriodoQuinzenal())
            {
                form.ShowDialog();
                RecarregarDadosGrid();
            }
        }

        // TELA 1
        // CARREGA AS DATAS
        public void RecarregarDadosGrid(string equipamentoSelecionado = null)
        {
            using (SqlConnection connection = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand("PPSelChamadoQuinzenalVisual", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatFlInicio", DBNull.Value);
                    cmd.Parameters.AddWithValue("@DatFlFim", DBNull.Value);

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    try
                    {
                        dataAdapter.Fill(dataTable);

                        flowPainelQuinzenal.Controls.Clear();

                        foreach (DataRow row in dataTable.Rows)
                        {
                            int idAlerta = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0;
        
                            DateTime dtInicio = row["DATINICIO"] != DBNull.Value
                                ? Convert.ToDateTime(row["DATINICIO"])
                                : DateTime.MinValue;

                            DateTime dtFim = row["DATFIM"] != DBNull.Value
                                ? Convert.ToDateTime(row["DATFIM"])
                                : DateTime.MinValue;

                            Panel card = CriarCardQuinzenal(idAlerta, dtInicio, dtFim);
                            flowPainelQuinzenal.Controls.Add(card);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        // CARD DAS DATAS
        private Panel CriarCardQuinzenal(int idAlerta, DateTime dtInicio, DateTime dtFim)
        {

            Panel pnlCard = new Panel();
            pnlCard.Size = new Size(210, 60);
            pnlCard.BackColor = Color.SteelBlue;
            pnlCard.Padding = new Padding(10);
            pnlCard.Dock = DockStyle.Top;
            pnlCard.Margin = new Padding(0, 0, 0, 8);

            Label lblContrato = new Label();
            lblContrato.Text = dtInicio.ToString("dd/MM/yyyy");
            lblContrato.ForeColor = Color.White;
            lblContrato.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblContrato.AutoSize = true;
            lblContrato.Location = new Point(10, 10);

            Label lblSerie = new Label();
            lblSerie.Text = dtFim.ToString("dd/MM/yyyy");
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

            btnVisualizar.Click += (s, e) =>
            {
                this.idPeriodoAtual = idAlerta;
                this.datFlInicio = dtInicio;
                this.datFlFim = dtFim;

                btnAddContrato.Visible = true;
                flowContratos.Visible = true;
                lblContrato.Visible = true;

                RecarregarDadosGridContratos(null, dtInicio, dtFim);
            };

            pnlCard.Controls.Add(lblContrato);
            pnlCard.Controls.Add(lblSerie);
            pnlCard.Controls.Add(btnVisualizar);

            return pnlCard;
        }



        // TELA 2
        // ADICIONAR CONTRATO
        private void btnAddContrato_Click(object sender, EventArgs e)
        {
            using (FormEnviarContratosQuinzenais form = new FormEnviarContratosQuinzenais(this.idPeriodoAtual))
            {
                form.DataInicio = this.datFlInicio;
                form.DataFim = this.datFlFim;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    RecarregarDadosGridContratos(null, this.datFlInicio, this.datFlFim);
                }
            }
        }

        public void RecarregarDadosGridContratos(string bancoFiltro = null, DateTime? dtInicio = null, DateTime? dtFim = null)
        {

            int codusuarioA = SessaoUsuario.CodUsuarioLogado;
            var contratosAcesso = SessaoUsuario.ContratosList;

            using (SqlConnection connection = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand("PPSelChamadoQuinzenalporContrato", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Banco", string.IsNullOrEmpty(bancoFiltro) ? (object)DBNull.Value : bancoFiltro);
                    cmd.Parameters.AddWithValue("@ID_Periodo", idPeriodoAtual);

                    try
                    {                    
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        flowContratos.Controls.Clear();
                        flowContratos.SuspendLayout();

                        foreach (DataRow row in dataTable.Rows)
                        {

                            int codBancoNoGrid = Convert.ToInt32(row["CodBanco"]);

                            if (contratosAcesso.Contains(codBancoNoGrid))
                            {

                                int codStatus = Convert.ToInt32(row["STATUS"]); 
                                string nomeCidade = row["CONTRATO"].ToString();

                                Panel pnlCard = new Panel
                                {
                                    Size = new Size(210, 85),
                                    BackColor = Color.FromArgb(112, 128, 144),
                                    Margin = new Padding(6),
                                    Cursor = Cursors.Hand
                                };


                                switch (codStatus)
                                {
                                    case 1:
                                        pnlCard.BackColor = Color.FromArgb(229, 57, 53);
                                        break;
                                    case 2:
                                        pnlCard.BackColor = Color.FromArgb(255, 152, 0);
                                        break;
                                    case 3:
                                        pnlCard.BackColor = Color.FromArgb(76, 175, 80);
                                        break;
                                    default:
                                        pnlCard.BackColor = Color.FromArgb(112, 128, 144);
                                        break;
                                }

                                Label lblCidade = new Label
                                {
                                    Text = nomeCidade.ToUpper(),
                                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                                    ForeColor = Color.White,
                                    AutoSize = true,
                                    Location = new Point(10, 55)
                                };

                                Button btnVisualizar = new Button
                                {
                                    Text = "Visualizar",
                                    Size = new Size(85, 28),
                                    Location = new Point(pnlCard.Width - 95, 10),
                                    BackColor = Color.White,
                                    FlatStyle = FlatStyle.Flat,                                
                                };

                                btnVisualizar.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
                                btnVisualizar.FlatAppearance.BorderSize = 0;

                                btnVisualizar.Click += (s, e) =>
                                {
                                    int idContrato = Convert.ToInt32(row["ID"]);
                                    ucQuinzenalDetalhes ucDetalhes = new ucQuinzenalDetalhes(idContrato, this.idPeriodoAtual);
                                    ucDetalhes.Dock = DockStyle.Fill;

                                    Control parent = flowContratos.Parent;
                                    flowContratos.Visible = false;
                                    parent.Controls.Add(ucDetalhes);
                                    ucDetalhes.BringToFront();

                                    ucDetalhes.OnVoltar += (senderVoltar, eVoltar) =>
                                    {
                                        flowContratos.Visible = true;
                                    };
                                };

                                pnlCard.Controls.Add(lblCidade);
                                pnlCard.Controls.Add(btnVisualizar);
                                flowContratos.Controls.Add(pnlCard);
                            }
                        }

                        flowContratos.ResumeLayout();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar contratos: " + ex.Message);
                    }
                }
            }
        }


        private void flowPainelQuinzenal_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
       
