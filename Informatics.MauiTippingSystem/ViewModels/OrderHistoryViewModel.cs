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
                }
            }
        }

private void ClearSelections()
        {
            SelectedOrder = null;
            SelectedOrderProducts.Clear();
        }



        public OrderHistoryViewModel(IOrderService orderService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));

            // Initialize commands
            RefreshCommand = new Command(async () => await LoadOrdersAsync());
            OrderSelectedCommand = new Command<Order>(async (order) => await LoadProductsForOrder(order));
            AddTipCommand = new Command(ExecuteAddTip);

            // Trigger the initial load of orders
            LoadOrdersAsync();
        }

        private async Task LoadProductsForOrder(Order order)
        {
            try
            {
                // Assuming GetOrderAsync returns an Order entity with loaded OrderProducts
                var fetchedOrder = await _orderService.GetOrderAsync(order.OrderId);
                if (fetchedOrder?.OrderProducts != null)
                {
                    SelectedOrderProducts.Clear();

                    foreach (var orderProduct in fetchedOrder.OrderProducts)
                    {
                        // Assuming orderProduct has a Product navigation property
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

        private void ExecuteAddTip()
        {
            
            
        }
    }
}
