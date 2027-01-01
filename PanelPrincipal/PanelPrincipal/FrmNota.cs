using System.Windows.Forms;

namespace PanelPrincipal
{
    public partial class FrmNota : Form
    {
        public FrmNota()
        {
            InitializeComponent();
        }

        public decimal Nota
        {
            get { return nudNota.Value; }
        }

        private void btnGuardar_Click(object sender, System.EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, System.EventArgs e)
        {

        }

        private void nudNota_ValueChanged(object sender, System.EventArgs e)
        {

        }
    }
}
