namespace Viikkotehtävä
{
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();

            button1.Click += Button1_Click;

            omaKomponentti1.SendClicked += OmaKomponentti1_SendClicked;
        }

        private void Button1_Click(object? sender, EventArgs e) {
            omaKomponentti1.Teksti = textBox1.Text;
        }

        private void OmaKomponentti1_SendClicked(object? sender, EventArgs e) {
            textBox1.Text = omaKomponentti1.Teksti;
        }
        private void omaKomponentti1_Load(object sender, EventArgs e) {
            
        }
    }
}
