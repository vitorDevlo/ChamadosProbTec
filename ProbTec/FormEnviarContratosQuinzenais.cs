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
    public partial class FormEnviarContratosQuinzenais : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        private int _idPeriodoRecebido;


        public FormEnviarContratosQuinzenais(int idPeriodo)
        {
            InitializeComponent();
            CarregarContratos();
            _idPeriodoRecebido = idPeriodo;
        }


        // COMBOBOX CONTRATOS
        private void cmbContratos_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbContratos.SelectedIndex >= 0)
            {
                DataRowView drv = cmbContratos.SelectedItem as DataRowView;
                if (drv != null)
                {
                    string nomeBanco = drv["Banco"].ToString();
                    int CodLoginDb = Convert.ToInt32(drv["CodLoginDb"]);

                    ContratoSelecionado?.Invoke(CodLoginDb);
                }
            }
        }
        public event Action<int> ContratoSelecionado;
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



        // GRAVAR CONTRATOS NO QUINZENAL
        private void btnGravar_Click(object sender, EventArgs e)
        {

            string procedureName = "PPInsChamadoQuinzenalporContrato";

            try
            {
                int idPeriodoSelecionado = _idPeriodoRecebido;

                if (idPeriodoSelecionado <= 0)
                {
                    MessageBox.Show("Erro: Nenhum período identificado.");
                    return;
                }

                string observacao = txtQuinzenal.Text;
                string codBanco = cmbContratos.SelectedValue?.ToString();

                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Periodo", idPeriodoSelecionado);
                        cmd.Parameters.AddWithValue("@AberturaDescricao", observacao);
                        cmd.Parameters.AddWithValue("@CodBanco", codBanco ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Dados salvos com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtQuinzenal.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



      

    }
}

