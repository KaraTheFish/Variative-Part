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
    /// Логика взаимодействия для RoutePage.xaml
    /// </summary>
    public partial class RoutePage : Page
    {
        public RoutePage()
        {
            InitializeComponent();
            LVRoute.ItemsSource = DBService.Instance.GetModelData<Route>();
            CBSearch.ItemsSource = DBService.Instance.GetModelData<Transport>();
        }

        private void CBSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void Refresh()
        {
            var filtered = DBService.Instance.GetModelData<Route>();
            var SearchText = TBSearch.Text;
            var SelectedTransport = CBSearch.SelectedItem as Transport;
            if (string.IsNullOrWhiteSpace(SearchText) == false)
            {
                filtered = filtered.Where(x => x.Stops.Any(s => s.Name.Contains(SearchText))).ToList();
            }
            if (SelectedTransport != null)
            {
                filtered = filtered.Where(x => x.TransportId == SelectedTransport.Id).ToList();
            }
            LVRoute.ItemsSource = filtered;
        }

        private void LVRoute_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var SelectedRoute = LVRoute.SelectedItem as Route;
            if(SelectedRoute != null)
            {
                NavigationService.Navigate(new RouteInfoPage(SelectedRoute));
            }
        }
    }
}
