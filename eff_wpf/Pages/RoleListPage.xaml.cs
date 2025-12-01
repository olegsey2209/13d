using eff_wpf.Service;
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

namespace eff_wpf.Pages
{
    /// <summary>
    /// Логика взаимодействия для RoleListPage.xaml
    /// </summary>
    public partial class RoleListPage : Page
    {
        public RolesService service { get; set; } = new RolesService();
        public Role current { get; set; } = null;
        public RoleListPage()
        {
            InitializeComponent();
        }
        private void back(object sender, RoutedEventArgs e)
        {

            NavigationService.GoBack();
        }

        private void add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleFormPage());
        }

        private void edit(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                NavigationService.Navigate(new RoleFormPage(current));
            }
            else
            {
                MessageBox.Show("Выберите роль");
            }
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                if (MessageBox.Show("Вы действительно хотите удалить роль?",
                    "Удалить роль?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    service.Remove(current);
                }
            }
            else
            {
                MessageBox.Show("Выберите роль для удаления", "Выберите роль",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
