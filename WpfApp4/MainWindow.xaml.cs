using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp4.Infrastructure.DATA.Migrations;

namespace WpfApp4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        const string usuario = "practica123";
        const string Contraseña = "123456";

        public bool esvalid()
        {
            if (string.IsNullOrWhiteSpace(txtusuario.Text))
            {
                MessageBox.Show("El usuario no puede estar vacio");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(Boxpass.Password))
            {
                MessageBox.Show("La contraseña no puede estar vacia");
                return false;
            }
            return true;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (esvalid())
            {
                if (txtusuario.Text != usuario)
                {
                    MessageBox.Show("la contraseña es invalida");
                    return;
                }
                else if (Boxpass.Password != Contraseña)
                {
                    MessageBox.Show("la contraseña es invalida");
                    return;
                }
                MessageBox.Show("Bienvenido");
                var libro = new Gestionwpf();
                libro.Show();
                this.Close();

            }

        }

        private void txtusuario_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}