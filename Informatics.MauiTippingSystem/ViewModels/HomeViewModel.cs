using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services;
using Informatics.MauiTippingSystem.Services.Contracts;
using System.ComponentModel;


namespace Informatics.MauiTippingSystem.ViewModels
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        private readonly CustomerService _customerService;
        private Customer _selectedCustomer;
        private int _customerId;
        private string _customerName;
        private string _customerEmail;

        public ObservableCollection<Customer> Customers { get; private set; } = new ObservableCollection<Customer>();

        public ICommand RegisterCustomerCommand { get; private set; }
        public ICommand UpdateCustomerCommand { get; private set; }
        public ICommand ShowAllCustomerCommand { get; private set; }
        public ICommand DeleteCustomerCommand { get; private set; }
        public ICommand SearchCommand => new Command(async () => await PerformSearch(SearchText));

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    PerformSearch(_searchText).ConfigureAwait(false);
                }
            }
        }
        public int CustomerId
        {
            get => _customerId;
            set
            {
                if (_customerId != value)
                {
                    _customerId = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanRegisterCustomer));
                    (RegisterCustomerCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string CustomerName
        {
            get => _customerName;
            set
            {
                if (_customerName != value)
                {
                    _customerName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanRegisterCustomer));
                    (RegisterCustomerCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string CustomerEmail
        {
            get => _customerEmail;
            set
            {
                if (_customerEmail != value)
                {
                    _customerEmail = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanRegisterCustomer));
                    (RegisterCustomerCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public bool CanRegisterCustomer
        {
            get { return CustomerId > 0 && !string.IsNullOrWhiteSpace(CustomerName) && !string.IsNullOrWhiteSpace(CustomerEmail); }
        }
        public HomeViewModel(CustomerService customerService)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));

            RegisterCustomerCommand = new Command(async () => await RegisterCustomerAsync());
            ShowAllCustomerCommand = new Command(async () => await ShowAllCustomersAsync());
            DeleteCustomerCommand = new Command(async () => await DeleteCustomerAsync());
            UpdateCustomerCommand = new Command(async () => await UpdateCustomerAsync(), () => IsCustomerSelected);

            ShowAllCustomersAsync();
        }

        private async Task RegisterCustomerAsync()
        {
            if (!CanRegisterCustomer)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please fill in all fields!", "OK");
                return;
            }

            var newCustomer = new Customer
            {
                CustomerId = CustomerId,
                CustomerName = CustomerName,
                CustomerEmail = CustomerEmail
            };

            try
            {
                // Assuming SaveCustomerAsync adds the customer to the database and returns the added customer
                var addedCustomer = await _customerService.SaveCustomerAsync(newCustomer);
                if (addedCustomer != null)
                {
                    // Update the UI immediately after adding
                    Customers.Add(addedCustomer);
                    await Application.Current.MainPage.DisplayAlert("Success", "New customer registered successfully!", "OK");

                    // Optionally, clear the input fields after successful registration
                    CustomerId = 0;
                    CustomerName = string.Empty;
                    CustomerEmail = string.Empty;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to add new customer. Error: " + ex.Message, "OK");
            }
        }


        private async Task ShowAllCustomersAsync()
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
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to load customers", "OK");
            }
        }

        private async Task DeleteCustomerAsync()
        {
            if (SelectedCustomer != null)
            {
                try
                {
                    await _customerService.DeleteCustomerAsync(SelectedCustomer);
                    Customers.Remove(SelectedCustomer);
                    await Application.Current.MainPage.DisplayAlert("Success", "Customer deleted!", "OK");
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to delete customer: {ex.Message}", "OK");
                }
            }
        }

        private async Task UpdateCustomerAsync()
        {
            if (SelectedCustomer != null)
            {
                // Assuming you have a method to update the customer in your CustomerService
                // and your UI provides a way to edit customer details that are reflected in CustomerName, CustomerId, etc.
                try
                {
                    // Create a customer object with updated details
                    Customer updatedCustomer = new Customer
                    {
                        CustomerId = CustomerId, // Make sure this is the ID of the selected customer you're updating
                        CustomerName = CustomerName,
                        CustomerEmail = CustomerEmail
                    };

                    await _customerService.UpdateCustomerAsync(updatedCustomer);
                    await Application.Current.MainPage.DisplayAlert("Success", "Customer updated successfully!", "OK");

                    // Refresh the customer list or directly update the list item as needed
                    await ShowAllCustomersAsync();
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to update customer: {ex.Message}", "OK");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool _isCustomerSelected;
        public bool IsCustomerSelected
        {
            get => _isCustomerSelected;
            set
            {
                if (_isCustomerSelected != value)
                {
                    _isCustomerSelected = value;
                    OnPropertyChanged();
                }
            }
        }
        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (_selectedCustomer != value)
                {
                    _selectedCustomer = value;
                    OnPropertyChanged();

                    // Populate entry fields for editing
                    if (value != null)
                    {
                        CustomerId = value.CustomerId;
                        CustomerName = value.CustomerName;
                        CustomerEmail = value.CustomerEmail;
                    }

                    IsCustomerSelected = value != null;
                }
            }
        }

        private async Task PerformSearch(string query)
        {
            var customers = await _customerService.ShowAllCustomersAsync();
            if (!string.IsNullOrEmpty(query))
            {
                customers = customers.Where(c => c.CustomerName.Contains(query, StringComparison.OrdinalIgnoreCase) || c.CustomerEmail.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            Customers.Clear();
            foreach (var customer in customers)
            {
                Customers.Add(customer);
            }
        }



    }
}

