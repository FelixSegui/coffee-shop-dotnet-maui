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
        private readonly IOrderService _orderService;
        private readonly IOrderProductService _orderProductService;
        private readonly IFarmService _farmService;

        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();
        public ObservableCollection<Reseller> Resellers { get; } = new ObservableCollection<Reseller>();
        public ObservableCollection<Product> SelectedProducts { get; } = new ObservableCollection<Product>();


        public ICommand RefreshCommand { get; private set; }
        public ICommand ProductSelectedCommand { get; private set; }
        public ICommand ExecuteOrderCommand { get; private set; }
        public ICommand AddProductCommand { get; private set; }
        public ICommand RemoveProductCommand { get; private set; }



        private Customer _selectedCustomer;
        private Reseller _selectedReseller;


        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (value != _selectedCustomer)
                {
                    _selectedCustomer = value;
                    OnPropertyChanged();
                }
            }
        }

        public Reseller SelectedReseller
        {
            get => _selectedReseller;
            set
            {
                if (value != _selectedReseller)
                {
                    _selectedReseller = value;
                    OnPropertyChanged();
                }
            }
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

        private void ClearSelections()
        {
            SelectedCustomer = null;
            SelectedReseller = null;
            SelectedProducts.Clear();
        }



        public ProductSelectionViewModel(IProductService productService, IOrderService orderService, ICustomerService customerService, IResellerService resellerService, IFarmService farmService, IOrderProductService orderProductService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _resellerService = resellerService ?? throw new ArgumentNullException(nameof(resellerService));
            _farmService = farmService ?? throw new ArgumentNullException(nameof(farmService));
            _orderProductService = orderProductService ?? throw new ArgumentNullException(nameof(orderProductService));

            RefreshCommand = new Command(async () =>
{
    await LoadProductsAsync();
    await LoadResellersAsync();
    await LoadCustomersAsync();
});

            ProductSelectedCommand = new Command<Product>(AddProductToSelected);
            AddProductCommand = new Command<Product>(AddProductToSelected);
            RemoveProductCommand = new Command<Product>(RemoveProductFromSelected);
            ExecuteOrderCommand = new Command(ExecuteOrder);

            RefreshCommand.Execute(null);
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
                var customers = await _customerService.ShowAllCustomersAsync();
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

        private async void ExecuteOrder()
        {
            if (SelectedCustomer == null || SelectedReseller == null || SelectedProducts.Count == 0)
            {
                MessagingCenter.Send(this, "ShowErrorMessage", "Please select a customer, a reseller, and at least one product.");
                return;
            }

            // Create a new Order with only ID properties set for Customer and Reseller
            var newOrder = new Order
            {
                Customer = SelectedCustomer, // Ensure SelectedCustomer is a loaded entity
                Reseller = SelectedReseller, // Ensure SelectedReseller is a loaded entity
                CustomerId = SelectedCustomer.CustomerId,
                ResellerId = SelectedReseller.ResellerId,
                TipAmount = null,
            };


            try
            {
                // Save the new Order to the database
                var savedOrder = await _orderService.SaveOrderAsync(newOrder);

                // Create and save OrderProduct entries for each selected product
                foreach (var product in SelectedProducts)
                {
                    var orderProduct = new OrderProduct
                    {
                        OrderId = savedOrder.OrderId,
                        ProductId = product.ProductId,
                    };

                    // Assuming SaveOrderProductAsync properly adds and saves OrderProduct entities
                    await _orderProductService.SaveOrderProductAsync(orderProduct);

                }

                if (SelectedCustomer.Orders == null)
                {
                    SelectedCustomer.Orders = new ObservableCollection<Order>();
                }
                SelectedCustomer.Orders.Add(savedOrder);

                MessagingCenter.Send(this, "ShowSuccessMessage", "Order successfully executed.");
                ClearSelections();
            }
            catch (Exception ex)
            {
                MessagingCenter.Send(this, "ShowErrorMessage", $"Error executing order: {ex.Message}");
            }
        }


    }
}

