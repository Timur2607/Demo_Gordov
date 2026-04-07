using Demo.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Demo.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private List<Product> _products;
        public ProductPage()
        {
            InitializeComponent();
        }

        public void LoadingPage()
        {
            _products = Core.Context.Product.ToList();
            ProductListBox.ItemsSource = null;
            ProductListBox.ItemsSource = _products;

            if (Core.AppUser == null)
            {
                MessageBox.Show("Вы зашли, как гость");
                HeaderGrid.Visibility = Visibility.Collapsed;
                AdminStPanl.Visibility = Visibility.Collapsed;
            }
            else
            {
                List<string> pt = Core.Context.ProductType.Select(mt => mt.Name).ToList();
                pt.Insert(0, "Все типы продукции");
                FiltrCmbBx.ItemsSource = pt;

                switch (Core.AppUser.RoleID)
                {
                    case 1:
                        break;

                    default:
                        HeaderGrid.Visibility = Visibility.Collapsed;
                        AdminStPanl.Visibility = Visibility.Collapsed;
                        break;
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e) => LoadingPage();
        private void SearchTxtBx_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void SortCmbBx_SelectionChanged(object sender, SelectionChangedEventArgs e) => Search();
        private void FiltrCmbBx_SelectionChanged(object sender, SelectionChangedEventArgs e) => Search();

        private void Search()
        {
            List<Product> SortPr = _products;
            if (FiltrCmbBx == null || SortCmbBx == null || SortPr == null)
                return;

            switch (SortCmbBx.SelectedIndex)
            {
                case 1:
                    SortPr = SortPr.OrderBy(s => s.MinCost).ToList();
                    break;
                case 2:
                    SortPr = SortPr.OrderByDescending(s => s.MinCost).ToList();
                    break;
                default: break;
            }

            if (FiltrCmbBx.SelectedIndex != 0)
                SortPr = SortPr.Where(sp => sp.ProductTypeID == (FiltrCmbBx.SelectedIndex)).ToList();

            SortPr = SortPr.
                Where(p => p.Name.ToLower().Contains(SearchTxtBx.Text.ToLower())
                || p.Materials.ToLower().Contains(SearchTxtBx.Text.ToLower())
                || p.ProductType.Name.ToLower().Contains(SearchTxtBx.Text.ToLower())).ToList();

            ProductListBox.ItemsSource = SortPr;
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e) =>
            NavigationService.Navigate(new Pages.EditAddProductPage(null));


        private void RedProduct_Click(object sender, RoutedEventArgs e)
        {
            Product choiceProd = ProductListBox.SelectedItem as Product;
            if (choiceProd == null)
            {
                MessageBox.Show("Нажмите на элемент списка ПКМ", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            NavigationService.Navigate(new Pages.EditAddProductPage(choiceProd));
        }

        private void DelProduct_Click(object sender, RoutedEventArgs e)
        {
            Product choiceProd = ProductListBox.SelectedItem as Product;
            if (choiceProd == null)
            {
                MessageBox.Show("Нажмите на элемент списка ПКМ", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            var result = MessageBox.Show($"Вы уверены, что хотите удалить" +
                $" {choiceProd.Name}", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
            if (result == MessageBoxResult.Yes)
            {
                Core.Context.Product.Remove(choiceProd);
                Core.Context.SaveChanges();
                LoadingPage();
            }

        }
    }
}
