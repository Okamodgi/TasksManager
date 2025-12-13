using System;
using System.Windows.Forms;

namespace TasksManager
{
    public partial class AddTasks : Form
    {
        private Database db;
        private Main mainForm;

        public AddTasks(Database database, Main form)
        {
            InitializeComponent();
            db = database;
            mainForm = form;

            comboBoxStatus.Items.AddRange(new string[] { "Новое", "В процессе", "Завершено" });
            comboBoxStatus.SelectedIndex = 0;

            comboBoxPriorit.Items.AddRange(new string[] { "1", "2", "3", "4", "5" });
            comboBoxPriorit.SelectedIndex = 0;

            dateTimePickerTasks.Format = DateTimePickerFormat.Custom;
            dateTimePickerTasks.CustomFormat = "yyyy-MM-dd HH:mm";

            SaveTask.Click += SaveTask_Click;
            cancel.Click += Cancel_Click;
        }

        private void SaveTask_Click(object sender, EventArgs e)
        {
            Note note = new Note
            {
                Title = textBoxName.Text,
                Description = textBoxOpis.Text,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                DueDate = dateTimePickerTasks.Value.ToString("yyyy-MM-dd HH:mm"),
                Status = comboBoxStatus.SelectedItem.ToString(),
                Priority = int.Parse(comboBoxPriorit.SelectedItem.ToString())
            };

            db.AddNote(note);
            mainForm.RefreshTable();
            this.Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
