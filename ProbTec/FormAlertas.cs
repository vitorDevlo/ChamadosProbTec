using System;
using System.CodeDom;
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
    public partial class FormAlertas : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private ucTelaInicial ucTelaInicial;
        private object nomeBanco;


        public FormAlertas()
        {
            InitializeComponent();
            CarregarContratos();
            CarregarOcorrencias();
            datFlInicio.Format = DateTimePickerFormat.Short;
            datFlFim.Format = DateTimePickerFormat.Short;

        }


        // SELECIONAR CONTRATO
        private void cmbContratos_SelectedIndexChanged_1(object sender, EventArgs e)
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
        public event Action<int> ContratoSelecionado;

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
        private void cmbEquipamentos_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbEquipamentos.SelectedValue == null)
                return;
            string equipamentoSelecionado = cmbEquipamentos.Text;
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


        // CRIAR NOVO ALERTA
        private void iconButton2_Click(object sender, EventArgs e)
        {

            if (cmbContratos.SelectedValue == null || cmbEquipamentos.SelectedValue == null || cmbOcorrencia.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecione um contrato, equipamento e motivo.");
                return;
            }

            int codEquipamento = Convert.ToInt32(cmbEquipamentos.SelectedValue);
            int codOcorrencia = Convert.ToInt32(cmbOcorrencia.SelectedValue);
            DateTime dataFalhaInicio = datFlInicio.Value;
            DateTime dataFalhalFim = datFlFim.Value;
            string observacao = txtObservacao.Text;
            object OrigemBanco = cmbContratos.SelectedValue;
            string numSerie = cmbEquipamentos.Text;
            int setorUsuarioLogado = SessaoUsuario.CodUsuarioLogado;

            string procedureName = "PPInsChamadosAlertas";

            try
            {
                using (SqlConnection connection = new SqlConnection(conexao))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(procedureName, connection);
                    cmd.CommandType = CommandType.StoredProcedure;
       
                    cmd.Parameters.AddWithValue("@OrigemBanco", OrigemBanco);
                    cmd.Parameters.AddWithValue("@CodEquipamento", codEquipamento);
                    cmd.Parameters.AddWithValue("@CodOcorrencia", codOcorrencia);
                    cmd.Parameters.AddWithValue("@DatFlInicio", dataFalhaInicio);
                    cmd.Parameters.AddWithValue("@DatFlFim", dataFalhalFim);
                    cmd.Parameters.AddWithValue("@Observacao", observacao);
                    cmd.Parameters.AddWithValue("@NumSerie", numSerie);
                    cmd.Parameters.AddWithValue("@CodUsuario", setorUsuarioLogado);

                    int linhasAfetadas = cmd.ExecuteNonQuery();


                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Alerta registrado com sucesso!");

                        Form formPrincipal = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Name == "FormPrincipal");

                        if (formPrincipal != null)
                        {
                            var ucTelaInicial = formPrincipal.Controls.Find("ucTelaInicial", true).FirstOrDefault() as ucTelaInicial;

                            if (ucTelaInicial != null)
                            { 
                                ucTelaInicial.RecarregarDadosGrid();
                            }
                        }

                        this.Close(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar no banco de dados: " + ex.Message);
            }
        }
    }
}
