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

namespace WpfApp4.Infrastructure.DATA.Migrations
{
    /// <summary>
    /// Lógica de interacción para WPFcreation.xaml
    /// </summary>
    public partial class WPFcreation : Window
    {
        public WPFcreation()
        {
            InitializeComponent();
        }
        public Libros Librocreado { get; protected set; }
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            Librocreado = new Libros
            {
                Autor = txtautor.Text,
                Descripcion = txtdescripcion.Text,
                Estado = chkDisponible.IsChecked == true,
                Nombrelibro = TXTNOMBRE.Text,
                Genero = txtgenero.Text,
                Fechapublicacion = dtpFecha.SelectedDate ?? DateTime.Now,
            };
            this.DialogResult = true;
               this.Close();


        }
        public void Cargarlibro(Libros libros)
        {
            Librocreado = libros;
            txtautor.Text = libros.Autor;
            txtdescripcion.Text = libros.Descripcion;
            txtgenero.Text = libros.Genero;
            TXTNOMBRE.Text= libros.Nombrelibro;

            dtpFecha.SelectedDate = libros.Fechapublicacion;

            chkDisponible.IsChecked = libros.Estado;
        }
    }
    }

