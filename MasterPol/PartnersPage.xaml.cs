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

namespace MasterPol
{
    /// <summary>
    /// Логика взаимодействия для PartnersPage.xaml
    /// </summary>
    public partial class PartnersPage : Page
    {
        public PartnersPage()
        {
            InitializeComponent();
            //загрузка данных из бд
            var currentPartners = MasterPolEntities.GetContext().Partners.ToList();
            //связали с нашим листвью
            PartnersListView.ItemsSource = currentPartners;
            UpdateProduct();
        }

        public void UpdateProduct()

        {
            // ОБЯЗАТЕЛЬНО обновляем контекст данных
            MasterPolEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
            var currentPartners = MasterPolEntities.GetContext().Partners.ToList();
            PartnersListView.ItemsSource = currentPartners;
           

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем страницу добавления нового партнера
            NavigationService.Navigate(new AddEditPartnerPage(null));
            
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPartnerPage((sender as Button).DataContext as Partners));
          
           
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            
                UpdateProduct();
           
        }
    }
}

