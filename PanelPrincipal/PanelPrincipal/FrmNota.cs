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
    }
}
