using Demo.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Demo.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditAddProductPage.xaml
    /// </summary>
    public partial class EditAddProductPage : Page
    {
        public Product ChoiceProduct { get; set; }
        private bool _isNewProd = false;
        public List<ProductType> ListProdType { get; set; } = Core.Context.ProductType.ToList();
        public List<Workshop> ListWorkshop { get; set; } = Core.Context.Workshop.ToList();
        public EditAddProductPage(Product product)
        {
            InitializeComponent();
            DataContext = this;
            if (product != null)
                ChoiceProduct = product;
            else { ChoiceProduct = new Product(); _isNewProd = true; }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isNewProd)
                AddProduct();
            else
                EditProduct();
        }
        private bool Check()
        {
            if (string.IsNullOrWhiteSpace(ChoiceProduct.Name)
                || ChoiceProduct.ProductType == null
                || string.IsNullOrWhiteSpace(ChoiceProduct.Article)
                || ChoiceProduct.MinCost < 0
                || ChoiceProduct.WorkersRequired < 0
                || ChoiceProduct.Workshop == null)
            {
                MessageBox.Show("Проверьте корректность заполнения всех полей." +
                    "В цене и кол-ве рабочих не может быть отрицательных чисел",
                    "Важно", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }
        private void AddProduct()
        {
            if (Check())
            {
                Core.Context.Product.Add(ChoiceProduct);
                Core.Context.SaveChanges();
                NavigationService.GoBack();
            }
        }
        private void EditProduct()
        {
            if (Check())
                Core.Context.SaveChanges();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string MainPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "product");
            
            OpenFileDialog NewImage = new OpenFileDialog();
            NewImage.InitialDirectory = MainPath;
            NewImage.Filter = "(*.png, *.jpg)|*.png;*.jpg";
            if (NewImage.ShowDialog() == true)
            {
                
                ChoiceProduct.ImageP = NewImage.FileName;
                MessageBox.Show("Картинка сменена успешно");
            }

        }
    }
}
