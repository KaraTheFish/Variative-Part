using RoutesInfoLibrary.Models;
using RoutesInfoLibrary.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Variative.Pages
{
    /// <summary>
    /// Логика взаимодействия для RouteInfoPage.xaml
    /// </summary>
    public partial class RouteInfoPage : Page
    {
        public RouteInfoPage(Route route)
        {
            InitializeComponent();
            DataContext = route;
            LVStops.ItemsSource = route.Stops.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
