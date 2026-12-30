using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Portaria
{
    public partial class frmListaPortaria : Form
    {
        public frmListaPortaria()
        {
            InitializeComponent();
        }

        public IList<Pessoa> pessoas;
        public IList<ItemLista> janeiro;
        public IList<ItemLista> fevereiro;
        public IList<ItemLista> marco;
        public IList<ItemLista> abril;
        public IList<ItemLista> maio;
        public IList<ItemLista> junho;
        public IList<ItemLista> julho;
        public IList<ItemLista> agosto;
        public IList<ItemLista> setembro;
        public IList<ItemLista> outubro;
        public IList<ItemLista> novembro;
        public IList<ItemLista> dezembro;

        private void frmListaPortaria_Load(object sender, EventArgs e)
        {
            this.rptListaPortaria.LocalReport.DataSources["dsPessoas"].Value = pessoas;

            this.rptListaPortaria.LocalReport.DataSources["dsJaneiro"].Value = janeiro;
            this.rptListaPortaria.LocalReport.DataSources["dsFevereiro"].Value = fevereiro;
            this.rptListaPortaria.LocalReport.DataSources["dsMarco"].Value = marco;
            this.rptListaPortaria.LocalReport.DataSources["dsAbril"].Value = abril;
            this.rptListaPortaria.LocalReport.DataSources["dsMaio"].Value = maio;
            this.rptListaPortaria.LocalReport.DataSources["dsJunho"].Value = junho;
            this.rptListaPortaria.LocalReport.DataSources["dsJulho"].Value = julho;
            this.rptListaPortaria.LocalReport.DataSources["dsAgosto"].Value = agosto;
            this.rptListaPortaria.LocalReport.DataSources["dsSetembro"].Value = setembro;
            this.rptListaPortaria.LocalReport.DataSources["dsOutubro"].Value = outubro;
            this.rptListaPortaria.LocalReport.DataSources["dsNovembro"].Value = novembro;
            this.rptListaPortaria.LocalReport.DataSources["dsDezembro"].Value = dezembro;

            this.rptListaPortaria.RefreshReport();
        }
    }
}
