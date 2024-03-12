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
        
        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();

        // ICommand properties for binding to UI actions
        public ICommand RefreshCommand { get; }
        public ICommand OrderSelectedCommand { get; }
        public ICommand AddTipCommand { get; }
        public string TipAmount { get; set; } // Implement INotifyPropertyChanged for data binding

        public OrderHistoryViewModel(IOrderService orderService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));

            // Initialize commands
            RefreshCommand = new Command(async () => await LoadOrdersAsync());
            OrderSelectedCommand = new Command<Order>(ExecuteOrderSelected);
            AddTipCommand = new Command(ExecuteAddTip);

            // Trigger the initial load of orders
            LoadOrdersAsync();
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
                Console.WriteLine($"Error loading orders: {ex.Message}");
            }
        }

        private void ExecuteOrderSelected(Order selectedOrder)
        {
            // Logic for when an order is selected from the list
        }

        private void ExecuteAddTip()
        {
            // Logic for adding a tip based on TipAmount to the selected order
        }
    }
}
