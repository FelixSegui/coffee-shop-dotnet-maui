using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services;
using Informatics.MauiTippingSystem.Services.Contracts;



namespace Informatics.MauiTippingSystem.ViewModels
{
    public class HomeViewModel
    {
        private readonly CustomerService _customerService;

        public ObservableCollection<Customer> Customers { get; private set; } = new ObservableCollection<Customer>();

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }

        public ICommand RegisterCustomerCommand { get; private set; }


        public HomeViewModel(CustomerService customerService)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));

            RegisterCustomerCommand = new Command(async () => await RegisterCustomerAsync());
        }

        private async Task RegisterCustomerAsync()
        {
            // ---- CHANGED IF BELOW TO WORK ----
            if (!string.IsNullOrEmpty(CustomerName) && !string.IsNullOrEmpty(CustomerEmail))
            {
                Customer newCustomer = new Customer
                {
                    CustomerName = CustomerName,
                    CustomerEmail = CustomerEmail
                };

                try
                {
                    await _customerService.SaveCustomerAsync(newCustomer);
                    await Application.Current.MainPage.DisplayAlert("Success", "New customer registered successfully!", "OK");
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed adding new customer", "OK");
                }
                // ---- ADDED BELOW ----
            } else {
                await Application.Current.MainPage.DisplayAlert("Error", "Please fill in both customer email and name!", "OK");
            }

        }


    }
}