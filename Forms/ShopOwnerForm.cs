using System;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class ShopOwnerForm : Form
    {
        private readonly ShopOwner currentOwner;

        public ShopOwnerForm(ShopOwner owner)
        {
            InitializeComponent();
            currentOwner = owner;
            lblWelcome.Text = "Welcome, " + currentOwner.FullName;
            lblShopInfo.Text = "Shop: " + currentOwner.ShopName + " (ID: " + currentOwner.ShopId + ") - Shop Owner Dashboard";

            lblBody.Text =
                "Logged in via Session.CurrentUser:\n\n" +
                "  User: " + Session.CurrentUser + "\n" +
                "  Username: " + currentOwner.Username + "\n" +
                "  Email: " + currentOwner.Email + "\n" +
                "  Shop: " + currentOwner.ShopName + "\n\n" +
                "What you can do as a Shop Owner:\n" +
                "  • Manage your own shop products (add, edit, update stock)\n" +
                "  • View your shop sales report\n" +
                "  • Check low-stock alerts";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
