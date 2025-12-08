using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ChatBubble : UserControl
    {

        private string _mensagem;
        private DateTime _dataHora;
        private bool _enviadaPorMim;

        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
        int nWidthEllipse, int nHeightEllipse);
        private int _radius = 10;


        // LOAD DO CHAT BUBBLE
        public ChatBubble()
        {
            InitializeComponent();
            this.BackColor = Color.Transparent;
            this.Margin = new Padding(5, 3, 5, 3);
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            lblMensagem.AutoSize = true;
            lblMensagem.MaximumSize = new Size(300, 0);
            lblMensagem.AutoEllipsis = false;
           
        }




        // MENSAGEM DO CHAT BUBBLE
        public string Mensagem 
        {
            get => _mensagem; 
            set 
            {             
                _mensagem = value; 
                lblMensagem.Text = value; 

                var textoSize = TextRenderer.MeasureText(
                    value,
                    lblMensagem.Font,
                    new Size(lblMensagem.MaximumSize.Width, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl
                ); 

                lblMensagem.Height = textoSize.Height; 
        
                int paddingVertical = 10;
                pnlFundo.Height = lblMensagem.Top + lblMensagem.Height + paddingVertical; 
                this.Height = pnlFundo.Bottom + 2; 
            }
        }






        // DATA E HORA DO CHAT BUBBLE
        public DateTime DataHora
        {
            get => _dataHora;
            set
            {
                _dataHora = value;
                lblDataHora.Text = value.ToString("dd/MM/yyyy HH:mm"); 
            }
        }

        // INDICA SE A MENSAGEM FOI ENVIADA POR MIM
        public bool EnviadaPorMim
        {
            get => _enviadaPorMim;
            set
            {
                _enviadaPorMim = value;
                AplicarAlinhamento();
            }
        }

        // APLICA O ALINHAMENTO DA MENSAGEM
        private void AplicarAlinhamento()
        {
            if (_enviadaPorMim)
            {
                this.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {           
                this.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
        }
        
        private void AplicarBordasArredondadas()
        {
            IntPtr hrgn = CreateRoundRectRgn(
                0, 0, pnlFundo.Width, pnlFundo.Height,
                _radius, _radius);

            pnlFundo.Region = Region.FromHrgn(hrgn);
        }





        private void pnlFundo_Paint(object sender, PaintEventArgs e)
        {

        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AplicarBordasArredondadas();
        }

        private void lblMensagem_Click(object sender, EventArgs e)
        {

        }
    }
}
