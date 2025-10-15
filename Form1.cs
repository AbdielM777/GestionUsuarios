namespace GestionUsuarios
{
    public partial class Form1 : Form
    {
        Administrador admin = new Administrador();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            admin.AsignarDatos("Calin", "admin");
            admin.IniciarSesion();
            admin.MostrarAdmin();

        }
    }
}
