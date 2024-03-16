using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;

namespace Informatics.MauiTippingSystem.ViewModels
{
    public class OrderHistoryViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly IOrderProductService _orderProductService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IFarmService _farmService;

        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        public ObservableCollection<Product> SelectedOrderProducts { get; } = new ObservableCollection<Product>();
        public ObservableCollection<Farm> FarmsWithTips { get; } = new ObservableCollection<Farm>();
        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();

        public ICommand RefreshCommand { get; private set; }
        public ICommand OrderSelectedCommand { get; private set; }
        public ICommand AddTipCommand { get; private set; }

        private Order _selectedOrder;
        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                if (value != _selectedOrder)
                {
                    _selectedOrder = value;
                    OnPropertyChanged();
                    LoadProductsForOrderAsync(value).ConfigureAwait(false);
                }
            }
        }
        private Customer _selectedCustomer;
        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (_selectedCustomer != value)
                {
                    _selectedCustomer = value;
                    OnPropertyChanged();
                    FilterOrdersBySelectedCustomer();
                }
            }
        }

        private decimal? _tipAmount;
        public decimal? TipAmount
        {
            get => _tipAmount;
            set
            {
                _tipAmount = value;
                OnPropertyChanged(nameof(TipAmount));
            }
        }

        public OrderHistoryViewModel(IOrderService orderService, IFarmService farmService, ICustomerService customerService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _farmService = farmService ?? throw new ArgumentNullException(nameof(farmService));
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));

            RefreshCommand = new Command(async () => await InitializeAsync());
            OrderSelectedCommand = new Command<Order>(async (order) => await LoadProductsForOrderAsync(order));
            AddTipCommand = new Command(async () => await ExecuteAddTipAsync());
            

            InitializeAsync().ConfigureAwait(false);
        }

        public async Task InitializeAsync()
        {
            await LoadOrdersAsync();
            await LoadCustomersAsync(); // Ensure this is called to populate the customers list
            await LoadFarmTipsAsync();
            if (SelectedOrder != null)
            {
                await LoadProductsForOrderAsync(SelectedOrder);
            }
        }
         private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                Orders.Clear();
                foreach (var order in orders)
                {
                    Orders.Add(order);
                }
            }
            catch (Exception ex)
            {
                // Implement error handling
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
                // Implement error handling
            }
        }

        private async Task LoadProductsForOrderAsync(Order order)
        {
            if (order == null) return;

            try
            {
                var fetchedOrder = await _orderService.GetOrderAsync(order.OrderId);
                SelectedOrderProducts.Clear();
                foreach (var orderProduct in fetchedOrder.OrderProducts)
                {
                    SelectedOrderProducts.Add(orderProduct.Product);
                }
            }
            catch (Exception ex)
            {
                // Implement error handling
            }
        }
        private async void FilterOrdersBySelectedCustomer()
        {
            if (SelectedCustomer != null)
            {
                var filteredOrders = await _orderService.GetOrdersByCustomerIdAsync(SelectedCustomer.CustomerId);
                Orders.Clear();
                foreach (var order in filteredOrders)
                {
                    Orders.Add(order);
                }
            }
            else
            {
                // Optionally handle the case when no customer is selected
                // For example, clear the orders list or show all orders
                Orders.Clear();
                // Or call a method to load all orders
            }
        }



       
        private async Task LoadFarmTipsAsync()
        {
            FarmsWithTips.Clear();
            var farms = await _farmService.GetFarmsAsync();
            foreach (var farm in farms)
            {
                FarmsWithTips.Add(farm);
            }
        }

        private async Task ExecuteAddTipAsync()
        {
            if (SelectedOrder != null && TipAmount.HasValue && TipAmount.Value > 0)
            {
                SelectedOrder.TipAmount = TipAmount;
                await _orderService.UpdateOrderAsync(SelectedOrder);

                // After updating the order, distribute the tip among the farms.
                await _orderService.CalculateAndUpdateTipsPerFarmAsync(SelectedOrder.OrderId);

                // Refresh data to reflect the updated tips
                RefreshCommand.Execute(null);
                // Assuming RefreshCommand internally calls LoadFarmTipsAsync and LoadOrdersAsync or equivalent methods to refresh the UI.
            }
            else
            {
                // Handle error or invalid input
            }
        }

    }
}
