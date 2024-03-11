using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;

namespace Informatics.MauiTippingSystem.ViewModels;

public class OrderHistoryViewModel : ViewModelBase
{
    private readonly IOrderService _orderService;

    public ObservableCollection<Order> Orders { get; private set; }
    public ICommand RefreshCommand { get; }
    public ICommand OpenOrderDetailsCommand { get; }

    public OrderHistoryViewModel(IOrderService orderService)
    {
        _orderService = orderService;
        Orders = new ObservableCollection<Order>();
        RefreshCommand = new Command(async () => await LoadOrdersAsync());
        OpenOrderDetailsCommand = new Command<int>(OpenOrderDetails);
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
            // Handle or log the exception
            Console.WriteLine($"Error loading orders: {ex.Message}");
        }
    }

    private void OpenOrderDetails(int orderId)
    {
        // Implement logic to open the order details page
        Console.WriteLine($"Order details opened for order: {orderId}");
    }

}
