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
    public partial class Home : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private Dictionary<int, UserControl> _userControlMap;
        private ucTelaInicial ucTelaInicial;
        private ucGerenciarChamados ucGerenciarChamados;
        private ucChamadosAbertos ucChamadosAbertos;
        private ucChamadosFinalizados ucChamadosFinalizados;
        private ucAlertas ucAlertas;
        private ucCadastro ucCadastro;


        public Home()
        {

            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            ucTelaInicial = new ucTelaInicial();
            ucGerenciarChamados = new ucGerenciarChamados();
            ucChamadosAbertos = new ucChamadosAbertos();
            ucChamadosFinalizados = new ucChamadosFinalizados();
            ucAlertas = new ucAlertas();
            ucCadastro = new ucCadastro();
            panelConteudoChamados.Controls.Add(ucTelaInicial);
            panelConteudoChamados.Controls.Add(ucGerenciarChamados);
            panelConteudoChamados.Controls.Add(ucChamadosAbertos);
            panelConteudoChamados.Controls.Add(ucChamadosFinalizados);
            panelConteudoChamados.Controls.Add(ucAlertas);
            panelConteudoChamados.Controls.Add(ucCadastro);


            foreach (var control in panelConteudoChamados.Controls.OfType<UserControl>())
            {
                control.Dock = DockStyle.Fill;
                control.Visible = false;
            }

            _userControlMap = new Dictionary<int, UserControl>
            {
                { 1, ucTelaInicial },
                { 2, ucGerenciarChamados },
                { 3, ucChamadosAbertos },
                { 4, ucChamadosFinalizados },
                { 8, ucAlertas },
                { 9, ucCadastro   }
            };

            foreach (var uc in _userControlMap.Values)
            {
                uc.Visible = false;
            }
        }


        // Método para receber o nome do usuário
        public void DefinirNomeUsuario(string nome)
        {
            if (lblNomeUsuario != null)
            {
                lblNomeUsuario.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
                lblNomeUsuario.Text = $"Bem-vindo (a),  {nome}";               
            }
        }

        // APLICAR PERMISSÕES
        public void AplicarPermissoes(List<int> permissoes)
        {
            foreach (var uc in _userControlMap.Values)
            {
                uc.Visible = false;
            }

            foreach (int idApp in permissoes)
            {
                if (_userControlMap.ContainsKey(idApp))
                {
                    _userControlMap[idApp].Visible = true;
                }
            }

            if (permissoes.Any())
            {
                _userControlMap[permissoes.First()].BringToFront();
            }
        }

        // MOSTRAR USER CONTROL
        private void MostrarUC(int idPermissao)
        {
            if (_userControlMap.ContainsKey(idPermissao))
            {
                if (_userControlMap[idPermissao].Visible)
                {
 
                    UserControl ucSelecionado = _userControlMap[idPermissao];
                    ucSelecionado.Visible = true; 
                    ucSelecionado.BringToFront(); 
                }
                else
                {
                    MessageBox.Show("Você não tem permissão para acessar esta tela.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            else
            {
                MessageBox.Show("Módulo não configurado (ID " + idPermissao + ").", "Erro Interno");
            }
        }


        //HOME LOAD
        private void Home_Load(object sender, EventArgs e)
        {
           
        }

        //Botão tela inicial
        private void btnHome_Click(object sender, EventArgs e)
        {
            MostrarUC(1);
        }

        //Botão Gerenciar Chamados
        private void iconButton2_Click(object sender, EventArgs e)
        {
            MostrarUC(2);
        }

        //Botão Chamados Abertos
        private void iconButton1_Click(object sender, EventArgs e)
        {
            MostrarUC(3);
        }


        //Botão Chamados Finalizados
        private void iconButton3_Click(object sender, EventArgs e)
        {
            MostrarUC(4);
        }

        //Botão Alertas
        private void iconButton5_Click(object sender, EventArgs e)
        {
            MostrarUC(8);
        }

        //Botão Cadastro
        private void iconButton6_Click(object sender, EventArgs e)
        {
            MostrarUC(9);
        }


        private void panelConteudoChamados_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

