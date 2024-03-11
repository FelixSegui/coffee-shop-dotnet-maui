using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services;
using Informatics.MauiTippingSystem.Services.Contracts;


namespace Informatics.MauiTippingSystem.ViewModels
{
    public class ProductSelectionViewModel : ViewModelBase
    {
        private readonly IProductService _productService;

        public ObservableCollection<Product> Products { get; private set; }
        public ICommand RefreshCommand { get; }
        public ICommand OpenProductDetailsCommand { get; }
        public ICommand AddToOrderCommand { get; }

        public ProductSelectionViewModel(IProductService productService)
        {
            _productService = productService;
            Products = new ObservableCollection<Product>();
            RefreshCommand = new Command(async () => await LoadProductsAsync());
            OpenProductDetailsCommand = new Command<int>(OpenProductDetails);
            AddToOrderCommand = new Command<Product>(OpenAddToOrder);
            LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _productService.GetProductsAsync();
                Products.Clear();
                foreach (var product in products)
                {
                    Products.Add(product);
                }
            }
            catch (Exception ex)
            {
                // Handle or log the exception
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        private void OpenAddToOrder(Product product)
        {
            if (product != null)
            {
                // Implement logic to add the selected product to the order
                Console.WriteLine($"Product added to order: {product.ProductName}");
            }
        }

        private void OpenProductDetails(int productId)
        {
            var product = Products.FirstOrDefault(p => p.ProductId == productId);
            if (product != null)
            {
                // Implement logic to open the product details page
                Console.WriteLine($"Product details opened: {product.ProductName}");
            }
        }
    }
}
