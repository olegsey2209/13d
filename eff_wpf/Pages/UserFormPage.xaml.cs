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
    /// Логика взаимодействия для UserFormPage.xaml
    /// </summary>
    public partial class UserFormPage : Page
    {
        private UsersService _service = new UsersService();
        private RolesService _rolesService = new RolesService();
        public User _user = new User();
        bool isEdit = false;
        public UserFormPage(User editUser = null)
        {
            InitializeComponent();
            roleCombo.ItemsSource = _rolesService.Roles;

            if (editUser != null)
            {
                _user = editUser;
                isEdit = true;
                passwordBox.Text = _user.EmailPassword;

               
                if (_user.Profile == null)
                {
                    _user.Profile = new UserProfile();
                }
            }
            else
            {
                _user.CreatedAt = System.DateTime.Now;
                _user.RoleId = 1; 
            }

            DataContext = _user;
        }
        private void save(object sender, RoutedEventArgs e)
        {
            _user.EmailPassword = passwordBox.Text;

            if (isEdit)
                _service.Commit();
            else
                _service.Add(_user);

            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void goToProfile(object sender, RoutedEventArgs e)
        {
            if (_user == null || _user.Id == 0)
            {
                MessageBox.Show("Сначала сохраните пользователя");
                return;
            }

            NavigationService.Navigate(new ProfileFormPage(_user));
        }
    }
}
