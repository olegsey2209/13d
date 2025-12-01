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
    /// Логика взаимодействия для RoleFormPage.xaml
    /// </summary>
    public partial class RoleFormPage : Page
    {
        private RolesService _service = new RolesService();
        public Role _role = new Role();
        bool isEdit = false;
        public RoleFormPage(Role editRole = null)
        {
            InitializeComponent();
            if (editRole != null)
            {
                _service.LoadRelation(editRole, "Users");
                _role = editRole;
                isEdit = true;
            }

            DataContext = _role;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_role.Title))
            {
                MessageBox.Show("Название роли не может быть пустым");
                return;
            }

            if (isEdit)
                _service.Commit();
            else
                _service.Add(_role);

            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
