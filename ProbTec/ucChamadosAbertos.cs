using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProbTec.Models;

namespace ProbTec
{

    public partial class ucChamadosAbertos : UserControl, Home.IResettable
    {

        private ucListaChamados ucListaChamados;
        private ucResponderChamados ucResponderChamados;
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private readonly string _connectionString;

        public void ResetState()
        {
            this.Visible = true;
            this.BringToFront();
            CarregarDadosEGerarInterface(); 
        }

        public ucChamadosAbertos()
        {
            InitializeComponent();
            _connectionString = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        }


        private void ucChamadosAbertos_Load(object sender, EventArgs e)
        {
            CarregarDadosEGerarInterface();
        }


        public void AbrirUcResponderChamados(string codigoBanco)
        {
            ucListaChamados ucResponder = new ucListaChamados();
            ucResponder.CarregarChamados(codigoBanco);

            Control parentContainer = this.Parent;

            if (this.ParentForm is Home principal)
            {
                principal.IrParaListaChamados(codigoBanco);
            }
        }


        private void CarregarDadosEGerarInterface()
        {
            try
            {
                pnlContainer.Controls.Clear();
                var listaContratos = ObterDadosDoBanco();
                foreach (var contrato in listaContratos)
                {
                    var card = CriarCardComponente(contrato);
                    pnlContainer.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos: {ex.Message}");
            }
        }

        private List<ContratosDto> ObterDadosDoBanco()
        {
            var lista = new List<ContratosDto>();
            int codusuarioA = SessaoUsuario.CodUsuarioLogado;
            var contratosAcesso = SessaoUsuario.ContratosList;

            using (var conn = new SqlConnection(_connectionString))
            {

                string sql = "PPSelContratosChamados";
                    
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            
                            var codLoginDb = int.Parse(reader["CodLoginDb"].ToString());
                            if (contratosAcesso.Contains(codLoginDb))
                            {
                                lista.Add(new ContratosDto
                                {
                                    NomContrato = reader["NomContrato"].ToString(),
                                    CodLoginDb = codLoginDb ,
                                    Banco = reader["Banco"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            return lista;
        }
        private Panel CriarCardComponente(ContratosDto dados)
        {

            var totalChamados = AtualizarChamadosContagem(dados.CodLoginDb);

            Color corFundo;
            Color corFonte = Color.White;

            if (totalChamados == 0)
                corFundo = Color.FromArgb(76, 175, 80);    
            else if (totalChamados <= 5)
                corFundo = Color.FromArgb(255, 152, 0);  
            else
                corFundo = Color.FromArgb(229, 57, 53); 

            // Card
            Panel pnlCard = new Panel();
            pnlCard.Size = new Size(220, 85);  
            pnlCard.Margin = new Padding(10);  
            pnlCard.Tag = dados.CodLoginDb; 
            pnlCard.BackColor = corFundo;   
            pnlCard.Cursor = Cursors.Hand;
            pnlCard.Click += PnlCard_Global_Click; 

            // Label da Quantidade 
            Label lblQtd = new Label();
            lblQtd.Text = totalChamados.ToString();
            lblQtd.AutoSize = true;
            lblQtd.Font = new Font("Segoe UI", 20, FontStyle.Regular); 
            lblQtd.ForeColor = corFonte;
            lblQtd.BackColor = Color.Transparent; 
            lblQtd.Location = new Point(10, 5); 
            pnlCard.Controls.Add(lblQtd);

            //Nome da cidade
            Label lblContrato = new Label();
            lblContrato.Text = dados.NomContrato.ToUpper(); 
            lblContrato.AutoSize = true;
            lblContrato.Font = new Font("Segoe UI", 10, FontStyle.Bold); 
            lblContrato.ForeColor = corFonte;
            lblContrato.BackColor = Color.Transparent;

            lblContrato.Location = new Point(10, 60);
            pnlCard.Controls.Add(lblContrato);

            return pnlCard;
        }

        private void PnlCard_Global_Click(object sender, EventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl != null && pnl.Tag != null)
            {
                string idBanco = pnl.Tag.ToString();
                AbrirUcResponderChamados(idBanco);
            }         
        }

        private int AtualizarChamadosContagem(int codigo)
        {
            int CodContrato = codigo;
            string conn = conexao;
            string stroredProcedureName = "PPSelChamadoContagem";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Banco", CodContrato);
                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int contagemChamados = Convert.ToInt32(result);
                            return contagemChamados;
                        }

                        else
                        {
                            return 0;   
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                return 0;
            }
        }
    }
}

