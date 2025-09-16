using ReaLTaiizor.Forms;

namespace AcademicoAppV1
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void alunosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAluno formAluno = new FormAluno();
            formAluno.MdiParent = this; //define o formPrincipal como pai de formAluno, 'prende' o formAluno em formPrincipal
            formAluno.Show();//exibe o formulario aluno dentro do formPrincipal
            

        }
    }
}
