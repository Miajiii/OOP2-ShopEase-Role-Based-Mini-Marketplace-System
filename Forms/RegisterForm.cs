using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0; 
            cmbLocation.SelectedIndex = 0; 
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOwner = cmbRole.Text == "ShopOwner";
            grpShopDetails.Enabled = isOwner;
            if (!isOwner)
            {
                errorProvider.SetError(txtShopName, "");
                errorProvider.SetError(cmbLocation, "");
            }
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool valid = true;

            if (Validator.IsEmpty(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name is required.");
                valid = false;
            }

            if (!Validator.IsValidUsername(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Username must be 3-30 characters (letters, digits, underscore).");
                valid = false;
            }

            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email, e.g. name@gmail.com");
                valid = false;
            }

            if (!Validator.IsValidPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Enter a valid phone number.");
                valid = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text) || txtPassword.Text.Length < 4)
            {
                errorProvider.SetError(txtPassword, "Password must be at least 4 characters.");
                valid = false;
            }

            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider.SetError(txtConfirmPassword, "Passwords do not match.");
                valid = false;
            }

            if (cmbRole.Text == "ShopOwner")
            {
                if (Validator.IsEmpty(txtShopName.Text))
                {
                    errorProvider.SetError(txtShopName, "Shop name is required for Shop Owners.");
                    valid = false;
                }
                if (Validator.IsEmpty(cmbLocation.Text))
                {
                    errorProvider.SetError(cmbLocation, "Please select a location.");
                    valid = false;
                }
            }

            return valid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string username = txtUsername.Text.Trim();
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }

                if (userRepository.EmailExists(txtEmail.Text.Trim()))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }

                bool isOwner = cmbRole.Text == "ShopOwner";
                userRepository.Register(
                    txtFullName.Text.Trim(),
                    username,
                    txtPassword.Text,
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    cmbRole.Text,
                    isOwner ? txtShopName.Text.Trim() : null,
                    isOwner ? cmbLocation.Text : null);

                string message = isOwner
                    ? "Account created. The Super Admin must approve your shop before you can log in."
                    : "Account created. You can log in now.";

                MessageBox.Show(message, "Registration successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                this.DialogResult = DialogResult.OK; 
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
