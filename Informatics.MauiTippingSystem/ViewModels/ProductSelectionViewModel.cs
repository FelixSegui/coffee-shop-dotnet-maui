using System.Collections.ObjectModel;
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
        public ICommand refreshCommand { get; private set; }
        public ICommand OpenProductDetailsCommand { get; private set; }
        public ICommand AddToOrderCommand { get; private set;}

        public ProductSelectionViewModel(IProductService productService)
        {
            _productService = productService;
            Products = new ObservableCollection<Product>();
            refreshCommand = new Command(async () => await LoadProductsAsync());
            OpenProductDetailsCommand = new Command<int>(OpenProductDetails);
            AddToOrderCommand = new Command<Product>(OpenAddToOrder);
            LoadProducts();
        }

        private void LoadProducts()
        {
            // Load products from ProductService
            Products = new ObservableCollection<Product>(_productService.GetProducts());
        }

       
        private void OpenAddToOrder(Product product)
        {
            // Implement logic to add the selected product to the order
            // This could involve updating the UI or notifying another component
            // For now, you can just print some information about the selected product
            if (product != null)
            {
                // Example: Print the name of the selected product
                Console.WriteLine($"Product added to order: {product.Name}");
            }
        }

        private void OpenProductDetails(int productId)
        {
            // Implement logic to open the product details page
            // This could involve updating the UI or notifying another component
            // For now, you can just print some information about the selected product
            var product = _productService.GetProduct(productId);
            if (product != null)
            {
                // Example: Print the name of the selected product
                Console.WriteLine($"Product details opened: {product.Name}");
            }
        }
    }
}
