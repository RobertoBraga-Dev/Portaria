namespace Portaria
{
    partial class frmListaPortaria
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource5 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource6 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource7 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource8 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource9 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource10 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource11 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource12 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource13 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.PessoaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ItemListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rptListaPortaria = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.PessoaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // PessoaBindingSource
            // 
            this.PessoaBindingSource.DataSource = typeof(Portaria.Pessoa);
            // 
            // ItemListaBindingSource
            // 
            this.ItemListaBindingSource.DataSource = typeof(Portaria.ItemLista);
            // 
            // rptListaPortaria
            // 
            this.rptListaPortaria.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsPessoas";
            reportDataSource1.Value = this.PessoaBindingSource;
            reportDataSource2.Name = "dsJaneiro";
            reportDataSource2.Value = this.ItemListaBindingSource;
            reportDataSource3.Name = "dsFevereiro";
            reportDataSource3.Value = this.ItemListaBindingSource;
            reportDataSource4.Name = "dsMarco";
            reportDataSource4.Value = this.ItemListaBindingSource;
            reportDataSource5.Name = "dsAbril";
            reportDataSource5.Value = this.ItemListaBindingSource;
            reportDataSource6.Name = "dsMaio";
            reportDataSource6.Value = this.ItemListaBindingSource;
            reportDataSource7.Name = "dsJunho";
            reportDataSource7.Value = this.ItemListaBindingSource;
            reportDataSource8.Name = "dsJulho";
            reportDataSource8.Value = this.ItemListaBindingSource;
            reportDataSource9.Name = "dsAgosto";
            reportDataSource9.Value = this.ItemListaBindingSource;
            reportDataSource10.Name = "dsSetembro";
            reportDataSource10.Value = this.ItemListaBindingSource;
            reportDataSource11.Name = "dsOutubro";
            reportDataSource11.Value = this.ItemListaBindingSource;
            reportDataSource12.Name = "dsNovembro";
            reportDataSource12.Value = this.ItemListaBindingSource;
            reportDataSource13.Name = "dsDezembro";
            reportDataSource13.Value = this.ItemListaBindingSource;
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource1);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource2);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource3);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource4);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource5);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource6);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource7);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource8);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource9);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource10);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource11);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource12);
            this.rptListaPortaria.LocalReport.DataSources.Add(reportDataSource13);
            this.rptListaPortaria.LocalReport.ReportEmbeddedResource = "Portaria.Reports.rptPortaria.rdlc";
            this.rptListaPortaria.Location = new System.Drawing.Point(0, 0);
            this.rptListaPortaria.Name = "rptListaPortaria";
            this.rptListaPortaria.Size = new System.Drawing.Size(770, 799);
            this.rptListaPortaria.TabIndex = 0;
            // 
            // frmListaPortaria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 799);
            this.Controls.Add(this.rptListaPortaria);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmListaPortaria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmListaPortaria";
            this.Load += new System.EventHandler(this.frmListaPortaria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PessoaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptListaPortaria;
        private System.Windows.Forms.BindingSource PessoaBindingSource;
        private System.Windows.Forms.BindingSource ItemListaBindingSource;
    }
}