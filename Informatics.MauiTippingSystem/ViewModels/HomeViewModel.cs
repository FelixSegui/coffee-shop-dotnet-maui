using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services;


namespace Informatics.MauiTippingSystem.ViewModels
{
    public class HomeViewModel
    {
       private readonly CustomerService _customerService;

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
            
            if (CustomerId == 0)
            
            {
                Customer newCustomer = new Customer
                {
                    CustomerId = CustomerId,
                    CustomerName = CustomerName,
                    CustomerEmail = CustomerEmail
                };

                try
                {
                    await _customerService.SaveCustomerAsync(newCustomer);
                    // Optionally, display a success message
                    // await Application.Current.MainPage.DisplayAlert("Success", "New customer registered successfully!", "OK");
                    ClearEntryFields();
                }
                catch (Exception ex)
                {
                    // Implement more robust error handling
                    Console.WriteLine($"Error saving customer: {ex.Message}");
                }
            }
            else
            {
                // Display error message for invalid customer ID
                // You may need to inject a service or access the UI in a different way
                Console.WriteLine("Please enter a valid Customer ID. (must be a number)");
            }
        }

        private void ClearEntryFields()
        {
            // Clear the text in all entry fields
            CustomerId = 0;
            CustomerName = "";
            CustomerEmail = "";
        }
    }
}
