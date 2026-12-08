using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCod.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCod.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTel.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCep.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCep.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRua.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNum.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNum.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtComp.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtComp.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBai.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBai.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCid.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCid.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPais.Focus();
                return;
            }


            //Validação da seleção de gênero (ao menos uma opção selecionada)
            if (!btnMasc.Checked && !btnFem.Checked && btnOutro.Checked)
            {
                MessageBox.Show("Selecione uma opção de gênero!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (cbEst.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cbEst.Text));
            {
                MessageBox.Show("Selecione um estado", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
