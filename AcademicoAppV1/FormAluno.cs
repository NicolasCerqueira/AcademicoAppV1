using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System;
using System.Diagnostics.Eventing.Reader;

namespace AcademicoAppV1
{
    public partial class FormAluno : MaterialForm
    {
        #region Variaveis
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        int indexSelecionado = 0;
        #endregion

        #region Metodos
        public FormAluno()
        {
            InitializeComponent();
        }

        private void LimpaCampos()
        {
            isEditMode = false;
            foreach (var control in this.tabPageCadastro.Controls) //percorre todos os label da tela
            {
                if (control is MaterialTextBoxEdit textBox) //limpa os text box
                {
                    textBox.Clear();
                }
                if (control is MaterialMaskedTextBox maskedTextBox) //limpa o masked tex box (data)
                {
                    maskedTextBox.Clear();
                }
            }
        }

        private void Salvar()
        {
            var line = $"{txtMatricula.Text};" +
                       $"{txtDataNascimento.Text};" +
                       $"{txtNome.Text};" +
                       $"{txtEndereco.Text};" +
                       $"{txtBairro.Text};" +
                       $"{txtCidade.Text};" +
                       $"{cboEstado.Text};" +
                       $"{txtSenha.Text};";

            if (!isEditMode)
            {
                using (StreamWriter sw = new StreamWriter(alunosFileName, true))
                {
                    sw.WriteLine(line);
                }
            }
            else
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines[indexSelecionado] = line;
                File.WriteAllLines(alunosFileName, fileLines);
            }
        }

        private bool ValidaFormulario()
        {
            var erro = " ";
            if (string.IsNullOrEmpty(txtMatricula.Text))
            {
                erro += "Matricula deve ser informada\n";
            }
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                erro += "Nome deve ser informado\n";
            }
            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                erro += "Data de nascimento deve ser informada\n";
            }
            if (!DateTime.TryParse(txtDataNascimento.Text, out _))
            {
                erro += "Data de nascimento invalida\n";
            }
            if (string.IsNullOrEmpty(txtEndereco.Text))
            {
                erro += "Endereço deve ser informado\n";
            }
            if (string.IsNullOrEmpty(txtBairro.Text))
            {
                erro += "Bairro deve ser informado\n";
            }
            if (string.IsNullOrEmpty(txtCidade.Text))
            {
                erro += "Cidade deve ser informada\n";
            }
            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                erro += "Senha deve ser informada\n";
            }
            if (!string.IsNullOrEmpty(erro))
            {
                MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }


        }
        #endregion

        #region Eventos
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            TabControlCadastro.SelectedIndex = 0; //muda para a pagina de cadastro
            txtMatricula.Focus(); //campo matricula recebe o foco do teclado
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Informações não salvas serão perdidas \n" +
                "Deseja realmente cancelar?", "Atenção",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaCampos();
                TabControlCadastro.SelectedIndex = 0; //muda para a tela de cadastro
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidaFormulario())
            {
                Salvar();
                TabControlCadastro.SelectedIndex = 1;
            }
        }
        #endregion


    }
}
