using DiplomaWPF.Models;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DiplomaWPF
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<CartItem> cart = new ObservableCollection<CartItem>();
        private List<Product> products = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();

            ProductRepository db = new ProductRepository();
            products = db.GetProductList();
            ProductsList.ItemsSource = products;
            DropdownBox.SelectedIndex = 0;

            UpdateCartUI();
        }
        private void AddProductToCart(Product product)
        {
            if (product == null)
                return;
            CartItem existingItem = cart.FirstOrDefault(item => item.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                CartItem cartItem = new CartItem();
                cartItem.Quantity = 1;
                cartItem.Product = product;
                cart.Add(cartItem);
            }
            UpdateCartUI();
        }
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
            {
                return;
            }

            Product product = button.Tag as Product;

            AddProductToCart(product);
        }
        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if( button == null)
            {
                return;
            }
            CartItem cartItem = button.DataContext as CartItem;
            if (cartItem != null)
            {
                cartItem.Quantity += 1;
            }
            UpdateCartUI();
        }
        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
            {
                return;
            }
            CartItem cartItem = button.DataContext as CartItem;
            if (cartItem == null)
            {
                return;
            }
            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity -= 1;
            }
            else
            {
                cart.Remove(cartItem);
            }
            UpdateCartUI();
        }
        private void ProductDetails_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Product product = button.Tag as Product;

            ProductDetailsWindow productDetailsWindow = new ProductDetailsWindow(product);
            productDetailsWindow.AddToCartRequested += AddProductToCart;
            productDetailsWindow.Owner = this;
            productDetailsWindow.ShowDialog();
        }

        private void ProductSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyProductFilters();
        }
        private void DropdownBox_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            ApplyProductFilters();
        }
        private void ApplyProductFilters() 
        {
            string searchText = ProductSearchBox.Text;
            List<Product> filteredProducts = products
                .Where(p => p.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                filteredProducts = products;
            }
            switch(DropdownBox.SelectedIndex)
            {
                case 0:
                    break;

                case 1:
                    filteredProducts = filteredProducts
                        .OrderBy(p => p.Price)
                        .ToList();
                    break;

                case 2:
                    filteredProducts = filteredProducts
                        .OrderByDescending(p => p.Price)
                        .ToList();
                    break;
            }
            ProductsList.ItemsSource = filteredProducts;
            if (filteredProducts.Count == 0)
            {
                NoProductsText.Visibility = Visibility.Visible;
            }
            else
            {
                NoProductsText.Visibility = Visibility.Collapsed;
            }
        }


        private decimal GetCartTotal()
        {
            decimal total = 0;

            foreach (CartItem c in cart)
            {
                total += c.Product.Price * c.Quantity;
            }

            return total;
        }

        private void UpdateCartUI()
        {
            CartCountText.Text = $"Items: {cart.Sum(item => item.Quantity)}";
            CartTotalText.Text = $"{GetCartTotal():N0} UAH";

            CartItemsList.ItemsSource = null;
            CartItemsList.ItemsSource = cart;

            if (cart.Count == 0)
            {
                CartItemsList.Visibility = Visibility.Collapsed;
                EmptyCartText.Visibility = Visibility.Visible;
            }
            else
            {
                CartItemsList.Visibility = Visibility.Visible;
                EmptyCartText.Visibility = Visibility.Collapsed;
            }
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            cart.Clear();
            UpdateCartUI();
        }

        private void Pay_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Кошик порожній");
                return;
            }

            int amount = (int)(GetCartTotal() * 100);
            string orderId = DateTime.Now.Ticks.ToString();

            string url =
                $"https://pay.fondy.eu/api/checkout?order_id={orderId}&amount={amount}&currency=UAH";

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            cart.Clear();
            UpdateCartUI();
        }
    }
}
