using System;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly Customer currentCustomer;

        public CustomerForm(Customer customer)
        {
            InitializeComponent();
            currentCustomer = customer;
            lblWelcome.Text = "Welcome, " + currentCustomer.FullName;

            lblBody.Text =
                "Logged in via Session.CurrentUser:\n\n" +
                "  User: " + Session.CurrentUser + "\n" +
                "  Username: " + currentCustomer.Username + "\n" +
                "  Email: " + currentCustomer.Email + "\n" +
                "  Cart items: " + Session.Cart.ItemCount + "\n\n" +
                "What you can do as a Customer:\n" +
                "  • Browse, search, and filter products\n" +
                "  • Add items to your cart and checkout\n" +
                "  • View your order history";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
