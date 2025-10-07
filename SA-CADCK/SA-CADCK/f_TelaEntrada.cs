namespace SA_CADCK
{
    public partial class f_TelaEntrada : Form
    {
        private Form frmAberto;
        public f_TelaEntrada()
        {
            InitializeComponent();
            abrirFormulario(new f_TelaInicial());
        }

        private void abrirFormulario(Form frm)
        {
            frmAberto?.Close();

            frmAberto = frm;
            frm.TopLevel = false;
            pnlCentral.Controls.Clear();
            pnlCentral.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            abrirFormulario(new f_TelaInicial());
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            abrirFormulario(new f_TelaCadastro());
        }

        private void btnLocalizar_Click(object sender, EventArgs e)
        {
            abrirFormulario(new f_TelaLocalizar());
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            abrirFormulario(new f_TelaEditar());
        }
    }
}