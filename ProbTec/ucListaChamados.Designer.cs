namespace ProbTec
{
    partial class ucListaChamados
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dvgChamadosAbertos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosAbertos)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgChamadosAbertos
            // 
            this.dvgChamadosAbertos.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dvgChamadosAbertos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgChamadosAbertos.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dvgChamadosAbertos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgChamadosAbertos.Location = new System.Drawing.Point(19, 22);
            this.dvgChamadosAbertos.Name = "dvgChamadosAbertos";
            this.dvgChamadosAbertos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgChamadosAbertos.Size = new System.Drawing.Size(971, 629);
            this.dvgChamadosAbertos.TabIndex = 62;
            this.dvgChamadosAbertos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgChamadosAbertos_CellContentClick);
            // 
            // ucListaChamados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dvgChamadosAbertos);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "ucListaChamados";
            this.Size = new System.Drawing.Size(1008, 672);
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosAbertos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dvgChamadosAbertos;
    }
}
