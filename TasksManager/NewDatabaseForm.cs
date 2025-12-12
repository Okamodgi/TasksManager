using System;
using System.Windows.Forms;

namespace TasksManager
{
    public partial class NewDatabaseForm : Form
    {
        public string DatabaseName { get; private set; }

        public NewDatabaseForm()
        {
            InitializeComponent(); // <- обязательно, иначе элементы не видны
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxDbName.Text))
            {
                MessageBox.Show("Введите имя базы данных!");
                return;
            }

            DatabaseName = textBoxDbName.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
