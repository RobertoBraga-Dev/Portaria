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
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private Int32 idPessoa = 0; 

        private void btnCadPessoa_Click(object sender, EventArgs e)
        {
            frmCadPessoa frm = new frmCadPessoa();
            frm.ShowDialog();

            if (frm.DialogResult == DialogResult.OK)
            {
                CarregarPessoas();
            }
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            txtInicio.Text = "01/01/" + DateTime.Now.AddYears(1).Year;
            txtFinal.Text = "31/12/" + DateTime.Now.AddYears(1).Year;

            CarregarPessoas();
        }

        public void CarregarPessoas()
        {
            var pessoas = new PortariaEntidades().Pessoa.Where(o=> o.Sexo == "M").OrderBy(p => new { p.Cargo, p.Sexo, p.Nome }).ToList();
            grdPessoa.DataSource = pessoas;
            idPessoa = (Int32)grdPessoa.Rows[0].Cells[0].Value;
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            string tipoPortaria = (rbtPorteiros.Checked)? "F":"M";

            PortariaEntidades contexto = new PortariaEntidades();
            //Carrega a lista de pessoas cadastradas retirando da lista apenas os porteiros ou porteiras de acordo com o tipo de calendário (porteiros / porteiras)
            List<Pessoa> pessoas = contexto.Pessoa.Except(contexto.Pessoa.Where(p => p.Cargo == "Porteiro" && p.Sexo == tipoPortaria)).OrderBy(p => new{p.Cargo,p.Nome}).ToList();

            if (pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString()).ToList().Count() > 1)            
                new GerarLista().GerarListaPorteiros(pessoas, Convert.ToDateTime(txtInicio.Text), Convert.ToDateTime(txtFinal.Text));            
            else MessageBox.Show("Porteiro(a)s não encontrado(a)s!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnExcluirPessoa_Click(object sender, EventArgs e)
        {
            PortariaEntidades contexto = new PortariaEntidades();
            Pessoa pessoa = contexto.Pessoa.Single(p => p.Id == idPessoa);
            contexto.Pessoa.DeleteObject(pessoa);
            contexto.SaveChanges();
            CarregarPessoas();
        }

        private void grdPessoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idPessoa = (Int32)grdPessoa.Rows[e.RowIndex].Cells[0].Value;
        }

        private void grdPessoa_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmCadPessoa formEditarPessoa = new frmCadPessoa();

            formEditarPessoa.editar = true;
            formEditarPessoa.idPessoa = (int)grdPessoa.Rows[e.RowIndex].Cells[0].Value;

            formEditarPessoa.ShowDialog();
            CarregarPessoas();
        }

        private void grdPessoa_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void grdPessoa_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            idPessoa = (Int32)grdPessoa.Rows[e.RowIndex].Cells[0].Value;
        }

        private void rbtPorteiros_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
