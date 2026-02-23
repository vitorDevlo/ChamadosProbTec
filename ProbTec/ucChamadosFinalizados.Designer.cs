namespace ProbTec
{
    partial class ucChamadosFinalizados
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
            this.gpDado = new System.Windows.Forms.GroupBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.cmbOcorrencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbContratos = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbEquipamentos = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dvgChamadosFinalizados = new System.Windows.Forms.DataGridView();
            this.gpDado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosFinalizados)).BeginInit();
            this.SuspendLayout();
            // 
            // gpDado
            // 
            this.gpDado.BackColor = System.Drawing.Color.Transparent;
            this.gpDado.Controls.Add(this.txtId);
            this.gpDado.Controls.Add(this.cmbOcorrencia);
            this.gpDado.Controls.Add(this.label5);
            this.gpDado.Controls.Add(this.cmbContratos);
            this.gpDado.Controls.Add(this.label3);
            this.gpDado.Controls.Add(this.cmbEquipamentos);
            this.gpDado.Controls.Add(this.label2);
            this.gpDado.Controls.Add(this.label1);
            this.gpDado.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpDado.Location = new System.Drawing.Point(17, 8);
            this.gpDado.Name = "gpDado";
            this.gpDado.Size = new System.Drawing.Size(971, 93);
            this.gpDado.TabIndex = 68;
            this.gpDado.TabStop = false;
            // 
            // txtId
            // 
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtId.Location = new System.Drawing.Point(12, 43);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(62, 25);
            this.txtId.TabIndex = 84;
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);
            // 
            // cmbOcorrencia
            // 
            this.cmbOcorrencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOcorrencia.FormattingEnabled = true;
            this.cmbOcorrencia.Location = new System.Drawing.Point(547, 43);
            this.cmbOcorrencia.Name = "cmbOcorrencia";
            this.cmbOcorrencia.Size = new System.Drawing.Size(412, 26);
            this.cmbOcorrencia.TabIndex = 82;
            this.cmbOcorrencia.SelectedIndexChanged += new System.EventHandler(this.cmbOcorrencia_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Window;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(544, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 17);
            this.label5.TabIndex = 83;
            this.label5.Text = "OCORRÊNCIA";
            // 
            // cmbContratos
            // 
            this.cmbContratos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbContratos.FormattingEnabled = true;
            this.cmbContratos.Location = new System.Drawing.Point(84, 43);
            this.cmbContratos.Name = "cmbContratos";
            this.cmbContratos.Size = new System.Drawing.Size(223, 26);
            this.cmbContratos.TabIndex = 78;
            this.cmbContratos.SelectedIndexChanged += new System.EventHandler(this.cmbContratos_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Window;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(11, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 17);
            this.label3.TabIndex = 77;
            this.label3.Text = "ID";
            // 
            // cmbEquipamentos
            // 
            this.cmbEquipamentos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipamentos.FormattingEnabled = true;
            this.cmbEquipamentos.Location = new System.Drawing.Point(318, 43);
            this.cmbEquipamentos.Name = "cmbEquipamentos";
            this.cmbEquipamentos.Size = new System.Drawing.Size(219, 26);
            this.cmbEquipamentos.TabIndex = 76;
            this.cmbEquipamentos.SelectedIndexChanged += new System.EventHandler(this.cmbEquipamentos_SelectedIndexChanged_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(82, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 17);
            this.label2.TabIndex = 75;
            this.label2.Text = "CONTRATO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(316, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 17);
            this.label1.TabIndex = 31;
            this.label1.Text = "EQUIPAMENTO";
            // 
            // dvgChamadosFinalizados
            // 
            this.dvgChamadosFinalizados.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dvgChamadosFinalizados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgChamadosFinalizados.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dvgChamadosFinalizados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgChamadosFinalizados.Location = new System.Drawing.Point(17, 118);
            this.dvgChamadosFinalizados.Name = "dvgChamadosFinalizados";
            this.dvgChamadosFinalizados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgChamadosFinalizados.Size = new System.Drawing.Size(971, 606);
            this.dvgChamadosFinalizados.TabIndex = 73;
            this.dvgChamadosFinalizados.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgChamadosFinalizados_CellContentClick);
            // 
            // ucChamadosFinalizados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dvgChamadosFinalizados);
            this.Controls.Add(this.gpDado);
            this.Name = "ucChamadosFinalizados";
            this.Size = new System.Drawing.Size(1008, 763);
            this.gpDado.ResumeLayout(false);
            this.gpDado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosFinalizados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gpDado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dvgChamadosFinalizados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEquipamentos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbContratos;
        private System.Windows.Forms.ComboBox cmbOcorrencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtId;
    }
}
