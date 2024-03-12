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
        private readonly IResellerService _resellerService;
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService; // Added order service
        private readonly Product SelectedProduct;

        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public ObservableCollection<Product> SelectedProducts { get; } = new ObservableCollection<Product>();
        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();
        public ObservableCollection<Reseller> Resellers { get; } = new ObservableCollection<Reseller>();


        public ICommand RefreshCommand { get; private set; }
        public ICommand ProductSelectedCommand { get; private set; }
        public ICommand ExecuteOrderCommand { get; private set; }
        public ICommand AddProductCommand { get; private set; }
        public ICommand RemoveProductCommand { get; private set; }


        public Customer _selectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (value != _selectedCustomer)
                {
                    _selectedCustomer = value;
                    OnPropertyChanged(nameof(_selectedCustomer));
                }
            }
        }

        public Reseller _selectedReseller
        {
            get => _selectedReseller;
            set
            {
                if (value != _selectedReseller)
                {
                    _selectedReseller = value;
                    OnPropertyChanged(nameof(_selectedReseller));
                }
            }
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
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _customerService.GetCustomersAsync();
                Customers.Clear();
                foreach (var customer in customers)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading customers: {ex.Message}");
            }
        }

        private async Task LoadResellersAsync()
        {
            try
            {
                var resellers = await _resellerService.GetResellersAsync();
                Resellers.Clear();
                foreach (var reseller in resellers)
                {
                    Resellers.Add(reseller);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading resellers: {ex.Message}");
            }
        }



        public ProductSelectionViewModel(IProductService productService, IOrderService orderService) // Added IOrderService to constructor
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService)); // Initialize the order service

            RefreshCommand = new Command(async () => await LoadProductsAsync());
           // ExecuteOrderCommand = new Command(async () => await ExecuteOrderAsync()); // Modified to async lambda
            ProductSelectedCommand = new Command<Product>(AddProductToSelected);
            AddProductCommand = new Command<Product>(AddProductToSelected);
            RemoveProductCommand = new Command<Product>(RemoveProductFromSelected);
        }


        private void AddProductToSelected(Product product)
        {
            if (!SelectedProducts.Contains(product))
            {
                SelectedProducts.Add(product);
            }
        }

        private void RemoveProductFromSelected(Product product)
        {
            if (SelectedProducts.Contains(product))
            {
                SelectedProducts.Remove(product);
            }
        }



/*

        private async Task ExecuteOrderAsync()
        {
            // Ensure there are selected products, a selected customer, and a selected reseller
            if (!SelectedProducts.Any() || _selectedCustomer == null || _selectedReseller == null)
            {
                // Handle the case where no products are selected or customer/reseller is not selected
                return;
            }

            // Create the order with the selected customer and reseller
            var order = new Order
            {
                CustomerId = _selectedCustomer.CustomerId,
                ResellerId = _selectedReseller.ResellerId,
                // Set other Order properties as needed
            };

            // Add selected products to the order...
            // Save the order...
        }



*/

    }
}

