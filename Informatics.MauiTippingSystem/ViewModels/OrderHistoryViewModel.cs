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


        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        public ObservableCollection<Product> SelectedOrderProducts { get; } = new ObservableCollection<Product>();
        public ObservableCollection<OrderProduct> OrderProducts { get; } = new ObservableCollection<OrderProduct>();


        // ICommand properties for binding to UI actions
        public ICommand RefreshCommand { get; }
        public ICommand OrderSelectedCommand { get; }
        public ICommand AddTipCommand { get; }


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

        public OrderHistoryViewModel(IOrderService orderService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));

            // Initialize commands
            RefreshCommand = new Command(async () => await LoadOrdersAsync());
            OrderSelectedCommand = new Command<Order>(async (order) => await LoadProductsForOrderAsync(order));
            AddTipCommand = new Command(ExecuteAddTip);

        }

        // Async initialization method to be called after the ViewModel is constructed
        public async Task InitializeAsync()
        {
            await LoadOrdersAsync();
            await LoadProductsForOrderAsync(SelectedOrder);
        }

        private async Task LoadProductsForOrderAsync(Order order)
        {
            try
            {
                var fetchedOrder = await _orderService.GetOrderAsync(order.OrderId);
                if (fetchedOrder?.OrderProducts != null)
                {
                    SelectedOrderProducts.Clear();

                    foreach (var orderProduct in fetchedOrder.OrderProducts)
                    {
                        SelectedOrderProducts.Add(orderProduct.Product);
                    }
                }
            }
            catch (Exception ex)
            {
                MessagingCenter.Send(this, "Error loading products", ex.Message);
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
                // Implement more robust error handling
                MessagingCenter.Send(this, "Error loading products", ex.Message);
            }
        }

        [Obsolete]
        private async void ExecuteAddTip()
        {
            if (SelectedOrder != null && TipAmount.HasValue && TipAmount.Value > 0)
            {
                SelectedOrder.TipAmount = TipAmount;
                await _orderService.UpdateOrderAsync(SelectedOrder);
                MessagingCenter.Send(this, "Success", "Tip added successfully");
            }
            else
            {
                MessagingCenter.Send(this, "Error", "Please select an order and enter a positive tip amount");
            }
        }
    }
}
