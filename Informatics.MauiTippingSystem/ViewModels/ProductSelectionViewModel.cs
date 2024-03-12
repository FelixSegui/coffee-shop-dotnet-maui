using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;

namespace Informatics.MauiTippingSystem.ViewModels
{
    public class ProductSelectionViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public ICommand RefreshCommand { get; }
        public ICommand ProductSelectedCommand { get; }
        public ICommand ExecuteOrderCommand { get; }


        public ProductSelectionViewModel(IProductService productService)
        {
            _productService = productService;
            RefreshCommand = new Command(async () => await LoadProductsAsync());
            ProductSelectedCommand = new Command<Product>(ExecuteProductSelected);
            ExecuteOrderCommand = new Command(ExecuteOrder);

            // Initial load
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
                // Implement proper error handling
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        private void ExecuteProductSelected(Product selectedProduct)
        {
            // Logic for when a product is selected
            // This could involve updating some properties in the ViewModel
            // to reflect the current selection, or navigating to a product detail page
        }

        private void ExecuteOrder()
        {
            // Logic to execute or finalize the order
            // This could involve collecting selected products, calculating the total,
            // and navigating to an order summary or confirmation page
        }


        // Add any additional logic for product selection and order creation as needed
    }
}
