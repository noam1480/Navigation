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

namespace WpfApp5
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
            List<Car> cars = new List<Car>()
            {
                new Car("111AAA", 5, false, 87000, "Silver", new DateTime(2019, 4, 10), 2),
                new Car("222BBB", 2, true, 295000, "Red", new DateTime(2023, 6, 22), 1),
                new Car("333CCC", 7, false, 165000, "Blue", new DateTime(2021, 11, 3), 2),
                new Car("444DDD", 4, false, 98000, "White", new DateTime(2020, 9, 15), 3),
                new Car("555EEE", 5, true, 310000, "Yellow", new DateTime(2024, 2, 5), 1),
                new Car("666FFF", 2, true, 275000, "Black", new DateTime(2022, 8, 12), 1),
                new Car("777GGG", 5, false, 118000, "Green", new DateTime(2020, 3, 28), 2),
                new Car("888HHH", 4, false, 89000, "Gray", new DateTime(2018, 12, 7), 3),
                new Car("999III", 5, false, 102000, "Orange", new DateTime(2021, 5, 18), 2),
                new Car("000JJJ", 2, true, 325000, "Blue", new DateTime(2023, 10, 1), 1)
            };
            Cars1.ItemsSource = cars;
            Cars2.ItemsSource = cars;

        }
        private void Action1(object sender, SelectionChangedEventArgs e)
        {
            Details1.Text = Cars1.SelectedItem.ToString();
        }

        private void Action2(object sender, SelectionChangedEventArgs e)
        {
            Details2.Text = Cars2.SelectedItem.ToString();
        }
        private void Page2click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new Page2());
        }
        private void Page3click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new Page3());
        }
        private void Page4click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new Page4());
        }
    }
}
