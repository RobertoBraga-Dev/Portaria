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
    public partial class frmCadPessoa : Form
    {
        public frmCadPessoa()
        {
            InitializeComponent();
        }

        public bool editar = false;
        public int idPessoa = 0;

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                switch (editar)
                {
                    case true:
                        AtualizarPessoa(idPessoa); 
                        break;
                    case false:
                        Pessoa pessoa = new Pessoa
                        {
                            Nome = txtNome.Text,
                            Telefone = (!string.IsNullOrEmpty(txtTelefone.Text))?Convert.ToDecimal(txtTelefone.Text) : 0,
                            Celular = (!string.IsNullOrEmpty(txtCelular.Text)) ? Convert.ToDecimal(txtCelular.Text) : 0,
                            Cargo = cmbCargo.SelectedItem.ToString(),
                            Grupo = Convert.ToInt16(cmbGrupo.SelectedItem),
                            Sexo = (rbtMasculino.Checked)?"M":"F"
                        };
                        AdicionarPessoa(pessoa);
                        break;
                }
                if (editar)
                {
                    
                }
                else
                {
                    

                }
                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                this.DialogResult = DialogResult.Abort;
            }
            
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private bool AdicionarPessoa(Pessoa pessoa)
        {
            try
            {
                PortariaEntidades contexto = new PortariaEntidades();

                contexto.AddToPessoa(pessoa);
                contexto.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool AtualizarPessoa(Int32 idPessoa)
        {
            try
            {
                PortariaEntidades contexto = new PortariaEntidades();
                var pessoa = (from p in contexto.Pessoa
                              where p.Id.Equals(idPessoa)
                              select p).FirstOrDefault();

                pessoa.Nome = txtNome.Text;
                
                if (!string.IsNullOrEmpty(txtTelefone.Text))
                    pessoa.Telefone = Convert.ToDecimal(txtTelefone.Text);
                else pessoa.Telefone = null;

                if(!string.IsNullOrEmpty(txtCelular.Text))
                    pessoa.Celular = Convert.ToDecimal(txtCelular.Text);
                else pessoa.Celular = null;

                pessoa.Sexo = (rbtMasculino.Checked) ? "M" : "F";

                pessoa.Cargo = cmbCargo.SelectedItem.ToString();
                pessoa.Grupo = Convert.ToInt16(cmbGrupo.SelectedItem);

                contexto.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCargo.SelectedItem.Equals("Porteiro"))
                cmbGrupo.Enabled = true;
            else cmbGrupo.Enabled = false;
        }

        private void frmCadPessoa_Load(object sender, EventArgs e)
        {
            if (editar && idPessoa > 0)
            {
                PortariaEntidades contexto = new PortariaEntidades();
                var pessoa = (from p in contexto.Pessoa
                              where p.Id.Equals(idPessoa)
                              select p).FirstOrDefault();

                txtNome.Text = pessoa.Nome;
                txtTelefone.Text = pessoa.Telefone.ToString();
                txtCelular.Text = pessoa.Celular.ToString();
                cmbCargo.SelectedItem = pessoa.Cargo;
                cmbGrupo.SelectedItem = "0" + pessoa.Grupo.ToString();

                if (pessoa.Sexo.Equals("M"))
                {
                    rbtMasculino.Checked = true;
                }
                else if (pessoa.Sexo.Equals("F"))
                {
                    rbtFeminino.Checked = true;
                }                
            }
        }

        private void rbtMasculino_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
