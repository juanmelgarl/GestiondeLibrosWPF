using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp4.Domain;
using WpfApp4.Repository;
using WpfApp4.Service;

namespace WpfApp4.Infrastructure.DATA.Migrations
{
    /// <summary>
    /// Lógica de interacción para Gestionwpf.xaml
    /// </summary>
    public partial class Gestionwpf : Window
    {
        private Ilibrosrepository repo;

        public Gestionwpf()
        {
            InitializeComponent();
            var optionsBuilder = new DbContextOptionsBuilder<Appdbcontext>();
            optionsBuilder.UseSqlServer("Server=JUANI\\SQLEXPRESS;Database=Libros;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True");
            repo = new Libroservice(optionsBuilder.Options);
                 

        }
        private void Gestionwpf_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }
        private void Dgvtarea_DataSourceChanged(object sender, EventArgs e)
        {
          
        }
        private void ActualizarGrilla()
        {
            dglibros.ItemsSource = null;
            dglibros.ItemsSource = repo.GetAll();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new WPFcreation();
            bool? resultado = ventana.ShowDialog();
            if (resultado == true)
            {
                var libro = ventana.Librocreado;
                repo.Agregarlibro(libro);
                ActualizarGrilla();
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (dglibros.SelectedItem is Libros libroseleccionado)
            {
                repo.Eliminar(libroseleccionado.Id);
                ActualizarGrilla();
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            ActualizarGrilla();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (dglibros.SelectedItem is Libros libroseleccionado)
            {
                var ventana = new WPFcreation();

                ventana.Cargarlibro(libroseleccionado);

                bool? resultado = ventana.ShowDialog();
                if (resultado == true)
                {
                    var libroEditado = ventana.Librocreado;
                    repo.Actualizar(libroEditado);
                    ActualizarGrilla();
                }
            }
        }


        private void dglibros_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new Buscarlibros(repo);
            ventana.ShowDialog();
        }
    }
}
