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

            comboBox2.Items.AddRange(new string[] { "Новое", "В процессе", "Завершено" });
            comboBox2.SelectedIndex = 0;

            comboBox1.Items.AddRange(new string[] { "1", "2", "3", "4", "5" });
            comboBox1.SelectedIndex = 0;

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm";

            SaveTask.Click += SaveTask_Click;
            cancel.Click += Cancel_Click;
        }

        private void SaveTask_Click(object sender, EventArgs e)
        {
            Note note = new Note
            {
                Title = textBox1.Text,
                Description = textBox2.Text,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                DueDate = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm"),
                Status = comboBox2.SelectedItem.ToString(),
                Priority = int.Parse(comboBox1.SelectedItem.ToString())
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
