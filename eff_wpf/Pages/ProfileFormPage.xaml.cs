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
    /// Логика взаимодействия для ProfileFormPage.xaml
    /// </summary>
    public partial class ProfileFormPage : Page
    {
        private UsersService _userService = new UsersService();
        public UserProfile _profile = new UserProfile();
        private User _currentUser;
        public ProfileFormPage(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser.Profile != null)
            {
                _profile = _currentUser.Profile;
            }
            else
            {
                _profile = new UserProfile { UserId = _currentUser.Id };
            }

            DataContext = _profile;
        }
        private void save(object sender, RoutedEventArgs e)
        {
            _currentUser.Profile = _profile;
            _userService.Commit();
            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
