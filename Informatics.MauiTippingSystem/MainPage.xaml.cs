using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services;
using Informatics.MauiTippingSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Informatics.MauiTippingSystem
{
	public partial class MainPage : ContentPage
	{

		private readonly CustomerService _customerService;

		int count = 0;

		public MainPage()
        {
            InitializeComponent();

        }
		public async void RegisterCustomer_Clicked(object sender, EventArgs e)
		{
			string customerIdString = customerIdEntry.Text;
			string customerName = customerNameEntry.Text;
			string customerEmail = customerEmailEntry.Text;

			if (int.TryParse(customerIdString, out int customerId))
			{
				Customer newCustomer = new Customer
				{
					CustomerId = customerId,
					CustomerName = customerName,
					CustomerEmail = customerEmail

				};

				await _customerService.SaveCustomerAsync(newCustomer);

				await DisplayAlert("Success", "New customer registered successfully!", "OK");

				ClearEntryFields();
			}
			else
			{
				await DisplayAlert("Error", "Please enter a valid Customer ID. (must be a number)", "OK");
			}
		}

		private void ClearEntryFields()
		{
			// Clear the text in all entry fields
			customerIdEntry.Text = "";
			customerNameEntry.Text = "";
			customerEmailEntry.Text = "";
		}
		private async void DeleteCustomer_Clicked(object sender, EventArgs e)
		{
			await DisplayAlert("Button Clicked", "Delete Customer button clicked", "OK");
		}

		private async void ShowAllCustomers_Clicked(object sender, EventArgs e)
		{
			await DisplayAlert("Button Clicked", "Show All Customers button clicked", "OK");
		}


	}
}

