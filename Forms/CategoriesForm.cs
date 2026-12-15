using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class CategoriesForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public CategoriesForm()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = userRepository.GetCategories();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtCategoryName.Text.Trim();
            if (Validator.IsEmpty(name))
            {
                MessageBox.Show("Please enter a category name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            try
            {
                if (userRepository.CategoryExists(name))
                {
                    MessageBox.Show("This category already exists.", "Duplicate",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                userRepository.AddCategory(name);
                txtCategoryName.Clear();
                LoadCategories();
                txtCategoryName.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Select a category first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["ID"].Value);
            string name = dgvCategories.CurrentRow.Cells["Category"].Value.ToString();

            DialogResult ans = MessageBox.Show(
                "Delete category '" + name + "'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ans != DialogResult.Yes)
                return;

            try
            {
                userRepository.DeleteCategory(id);
                LoadCategories();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
