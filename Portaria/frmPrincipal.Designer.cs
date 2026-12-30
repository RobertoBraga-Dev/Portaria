namespace Portaria
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnCadPessoa = new System.Windows.Forms.Button();
            this.grdPessoa = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cargoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.celularDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grupoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pessoaBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFinal = new System.Windows.Forms.MaskedTextBox();
            this.txtInicio = new System.Windows.Forms.MaskedTextBox();
            this.btnRelatorio = new System.Windows.Forms.Button();
            this.btnExcluirPessoa = new System.Windows.Forms.Button();
            this.pessoaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pessoaBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbtPorteiras = new System.Windows.Forms.RadioButton();
            this.rbtPorteiros = new System.Windows.Forms.RadioButton();
            this.itemListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.grdPessoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource2)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCadPessoa
            // 
            this.btnCadPessoa.Location = new System.Drawing.Point(12, 203);
            this.btnCadPessoa.Name = "btnCadPessoa";
            this.btnCadPessoa.Size = new System.Drawing.Size(122, 23);
            this.btnCadPessoa.TabIndex = 0;
            this.btnCadPessoa.Text = "Cadastrar Pessoa";
            this.btnCadPessoa.UseVisualStyleBackColor = true;
            this.btnCadPessoa.Click += new System.EventHandler(this.btnCadPessoa_Click);
            // 
            // grdPessoa
            // 
            this.grdPessoa.AllowUserToAddRows = false;
            this.grdPessoa.AllowUserToDeleteRows = false;
            this.grdPessoa.AllowUserToResizeColumns = false;
            this.grdPessoa.AllowUserToResizeRows = false;
            this.grdPessoa.AutoGenerateColumns = false;
            this.grdPessoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdPessoa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.nomeDataGridViewTextBoxColumn,
            this.cargoDataGridViewTextBoxColumn,
            this.telefoneDataGridViewTextBoxColumn,
            this.celularDataGridViewTextBoxColumn,
            this.grupoDataGridViewTextBoxColumn});
            this.grdPessoa.DataSource = this.pessoaBindingSource2;
            this.grdPessoa.Location = new System.Drawing.Point(12, 12);
            this.grdPessoa.Name = "grdPessoa";
            this.grdPessoa.ReadOnly = true;
            this.grdPessoa.RowHeadersVisible = false;
            this.grdPessoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdPessoa.Size = new System.Drawing.Size(508, 185);
            this.grdPessoa.TabIndex = 1;
            this.grdPessoa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdPessoa_CellClick_1);
            this.grdPessoa.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdPessoa_CellDoubleClick);
            this.grdPessoa.SelectionChanged += new System.EventHandler(this.grdPessoa_SelectionChanged);
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // nomeDataGridViewTextBoxColumn
            // 
            this.nomeDataGridViewTextBoxColumn.DataPropertyName = "Nome";
            this.nomeDataGridViewTextBoxColumn.HeaderText = "Nome";
            this.nomeDataGridViewTextBoxColumn.Name = "nomeDataGridViewTextBoxColumn";
            this.nomeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cargoDataGridViewTextBoxColumn
            // 
            this.cargoDataGridViewTextBoxColumn.DataPropertyName = "Cargo";
            this.cargoDataGridViewTextBoxColumn.HeaderText = "Cargo";
            this.cargoDataGridViewTextBoxColumn.Name = "cargoDataGridViewTextBoxColumn";
            this.cargoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // telefoneDataGridViewTextBoxColumn
            // 
            this.telefoneDataGridViewTextBoxColumn.DataPropertyName = "Telefone";
            this.telefoneDataGridViewTextBoxColumn.HeaderText = "Telefone";
            this.telefoneDataGridViewTextBoxColumn.Name = "telefoneDataGridViewTextBoxColumn";
            this.telefoneDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // celularDataGridViewTextBoxColumn
            // 
            this.celularDataGridViewTextBoxColumn.DataPropertyName = "Celular";
            this.celularDataGridViewTextBoxColumn.HeaderText = "Celular";
            this.celularDataGridViewTextBoxColumn.Name = "celularDataGridViewTextBoxColumn";
            this.celularDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // grupoDataGridViewTextBoxColumn
            // 
            this.grupoDataGridViewTextBoxColumn.DataPropertyName = "Grupo";
            this.grupoDataGridViewTextBoxColumn.HeaderText = "Grupo";
            this.grupoDataGridViewTextBoxColumn.Name = "grupoDataGridViewTextBoxColumn";
            this.grupoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // pessoaBindingSource2
            // 
            this.pessoaBindingSource2.DataSource = typeof(Portaria.Pessoa);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtFinal);
            this.groupBox1.Controls.Add(this.txtInicio);
            this.groupBox1.Location = new System.Drawing.Point(12, 242);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(142, 110);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Período";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Data final:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Data inicial:";
            // 
            // txtFinal
            // 
            this.txtFinal.Location = new System.Drawing.Point(9, 81);
            this.txtFinal.Mask = "00/00/0000";
            this.txtFinal.Name = "txtFinal";
            this.txtFinal.Size = new System.Drawing.Size(100, 20);
            this.txtFinal.TabIndex = 1;
            this.txtFinal.Text = "31122013";
            this.txtFinal.ValidatingType = typeof(System.DateTime);
            // 
            // txtInicio
            // 
            this.txtInicio.Location = new System.Drawing.Point(9, 33);
            this.txtInicio.Mask = "00/00/0000";
            this.txtInicio.Name = "txtInicio";
            this.txtInicio.Size = new System.Drawing.Size(100, 20);
            this.txtInicio.TabIndex = 0;
            this.txtInicio.Text = "01012013";
            this.txtInicio.ValidatingType = typeof(System.DateTime);
            // 
            // btnRelatorio
            // 
            this.btnRelatorio.Location = new System.Drawing.Point(296, 246);
            this.btnRelatorio.Name = "btnRelatorio";
            this.btnRelatorio.Size = new System.Drawing.Size(119, 106);
            this.btnRelatorio.TabIndex = 2;
            this.btnRelatorio.Text = "Gerar Relatório";
            this.btnRelatorio.UseVisualStyleBackColor = true;
            this.btnRelatorio.Click += new System.EventHandler(this.btnRelatorio_Click);
            // 
            // btnExcluirPessoa
            // 
            this.btnExcluirPessoa.Location = new System.Drawing.Point(140, 203);
            this.btnExcluirPessoa.Name = "btnExcluirPessoa";
            this.btnExcluirPessoa.Size = new System.Drawing.Size(113, 23);
            this.btnExcluirPessoa.TabIndex = 3;
            this.btnExcluirPessoa.Text = "Excluir Pessoa";
            this.btnExcluirPessoa.UseVisualStyleBackColor = true;
            this.btnExcluirPessoa.Click += new System.EventHandler(this.btnExcluirPessoa_Click);
            // 
            // pessoaBindingSource
            // 
            this.pessoaBindingSource.DataSource = typeof(Portaria.Pessoa);
            // 
            // pessoaBindingSource1
            // 
            this.pessoaBindingSource1.DataSource = typeof(Portaria.Pessoa);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbtPorteiras);
            this.groupBox2.Controls.Add(this.rbtPorteiros);
            this.groupBox2.Location = new System.Drawing.Point(160, 246);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(107, 106);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Portaria";
            // 
            // rbtPorteiras
            // 
            this.rbtPorteiras.AutoSize = true;
            this.rbtPorteiras.Location = new System.Drawing.Point(6, 56);
            this.rbtPorteiras.Name = "rbtPorteiras";
            this.rbtPorteiras.Size = new System.Drawing.Size(66, 17);
            this.rbtPorteiras.TabIndex = 1;
            this.rbtPorteiras.Text = "Porteiras";
            this.rbtPorteiras.UseVisualStyleBackColor = true;
            // 
            // rbtPorteiros
            // 
            this.rbtPorteiros.AutoSize = true;
            this.rbtPorteiros.Checked = true;
            this.rbtPorteiros.Location = new System.Drawing.Point(6, 32);
            this.rbtPorteiros.Name = "rbtPorteiros";
            this.rbtPorteiros.Size = new System.Drawing.Size(66, 17);
            this.rbtPorteiros.TabIndex = 0;
            this.rbtPorteiros.TabStop = true;
            this.rbtPorteiros.Text = "Porteiros";
            this.rbtPorteiros.UseVisualStyleBackColor = true;
            this.rbtPorteiros.CheckedChanged += new System.EventHandler(this.rbtPorteiros_CheckedChanged);
            // 
            // itemListaBindingSource
            // 
            this.itemListaBindingSource.DataSource = typeof(Portaria.ItemLista);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 404);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnExcluirPessoa);
            this.Controls.Add(this.btnRelatorio);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grdPessoa);
            this.Controls.Add(this.btnCadPessoa);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Portaria";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdPessoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCadPessoa;
        private System.Windows.Forms.DataGridView grdPessoa;
        private System.Windows.Forms.BindingSource pessoaBindingSource;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnRelatorio;
        private System.Windows.Forms.MaskedTextBox txtFinal;
        private System.Windows.Forms.MaskedTextBox txtInicio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExcluirPessoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cargoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn celularDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn grupoDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource pessoaBindingSource2;
        private System.Windows.Forms.BindingSource pessoaBindingSource1;
        private System.Windows.Forms.BindingSource itemListaBindingSource;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbtPorteiras;
        private System.Windows.Forms.RadioButton rbtPorteiros;
    }
}

