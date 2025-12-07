using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp4.Repository;

namespace WpfApp4.Infrastructure.DATA.Migrations
{
    /// <summary>
    /// Lógica de interacción para Buscarlibros.xaml
    /// </summary>
    public partial class Buscarlibros : Window
    {
        private readonly Ilibrosrepository _repo;

        public Buscarlibros(Ilibrosrepository repo)
        {
            InitializeComponent();
            _repo = repo;
            dgLibros.ItemsSource = _repo.GetAll();
        }
       
        private void dgLibros_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
