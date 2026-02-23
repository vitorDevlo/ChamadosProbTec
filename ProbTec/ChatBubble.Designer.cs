namespace ProbTec
{
    partial class ChatBubble
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblDataHora = new System.Windows.Forms.Label();
            this.pnlFundo = new System.Windows.Forms.Panel();
            this.txtMensagem = new System.Windows.Forms.RichTextBox();
            this.pbAnexo = new System.Windows.Forms.PictureBox();
            this.pnlFundo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAnexo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.Black;
            this.lblUsuario.Location = new System.Drawing.Point(595, 19);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(58, 20);
            this.lblUsuario.TabIndex = 34;
            this.lblUsuario.Text = "Usuário";
            // 
            // lblDataHora
            // 
            this.lblDataHora.AutoSize = true;
            this.lblDataHora.BackColor = System.Drawing.Color.Transparent;
            this.lblDataHora.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataHora.ForeColor = System.Drawing.Color.Black;
            this.lblDataHora.Location = new System.Drawing.Point(821, 21);
            this.lblDataHora.Name = "lblDataHora";
            this.lblDataHora.Size = new System.Drawing.Size(35, 17);
            this.lblDataHora.TabIndex = 35;
            this.lblDataHora.Text = "Data";
            // 
            // pnlFundo
            // 
            this.pnlFundo.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlFundo.Controls.Add(this.pbAnexo);
            this.pnlFundo.Controls.Add(this.txtMensagem);
            this.pnlFundo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlFundo.Location = new System.Drawing.Point(591, 45);
            this.pnlFundo.Name = "pnlFundo";
            this.pnlFundo.Size = new System.Drawing.Size(330, 69);
            this.pnlFundo.TabIndex = 37;
            this.pnlFundo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFundo_Paint);
            // 
            // txtMensagem
            // 
            this.txtMensagem.BackColor = System.Drawing.Color.PowderBlue;
            this.txtMensagem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMensagem.Location = new System.Drawing.Point(8, 7);
            this.txtMensagem.Name = "txtMensagem";
            this.txtMensagem.ReadOnly = true;
            this.txtMensagem.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.txtMensagem.Size = new System.Drawing.Size(148, 38);
            this.txtMensagem.TabIndex = 38;
            this.txtMensagem.TabStop = false;
            this.txtMensagem.Text = "";
            // 
            // pbAnexo
            // 
            this.pbAnexo.BackColor = System.Drawing.Color.Transparent;
            this.pbAnexo.Location = new System.Drawing.Point(5, 5);
            this.pbAnexo.Name = "pbAnexo";
            this.pbAnexo.Size = new System.Drawing.Size(320, 57);
            this.pbAnexo.TabIndex = 38;
            this.pbAnexo.TabStop = false;
            this.pbAnexo.Visible = false;
            this.pbAnexo.Click += new System.EventHandler(this.pbAnexo_Click);
            // 
            // ChatBubble
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlFundo);
            this.Controls.Add(this.lblDataHora);
            this.Controls.Add(this.lblUsuario);
            this.Name = "ChatBubble";
            this.Size = new System.Drawing.Size(982, 305);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFundo_Paint);
            this.pnlFundo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbAnexo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblDataHora;
        private System.Windows.Forms.Panel pnlFundo;
        private System.Windows.Forms.RichTextBox txtMensagem;
        private System.Windows.Forms.PictureBox pbAnexo;
    }
}
