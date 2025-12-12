using System;
using System.Windows.Forms;

namespace TasksManager
{
    public partial class EditTask : Form
    {
        private Database db;
        private Main mainForm;
        private Note noteToEdit;

        public EditTask(Database database, Main form, Note note)
        {
            InitializeComponent();
            db = database;
            mainForm = form;
            noteToEdit = note;

            comboBox2.Items.AddRange(new string[] { "Новое", "В процессе", "Завершено" });
            comboBox1.Items.AddRange(new string[] { "1", "2", "3", "4", "5" });

            textBox1.Text = noteToEdit.Title;
            textBox2.Text = noteToEdit.Description;
            dateTimePicker1.Value = DateTime.Parse(noteToEdit.DueDate);
            comboBox2.SelectedItem = noteToEdit.Status;
            comboBox1.SelectedItem = noteToEdit.Priority.ToString();

            SaveTask.Click += SaveTask_Click;
            cancel.Click += Cancel_Click;
        }

        private void SaveTask_Click(object sender, EventArgs e)
        {
            noteToEdit.Title = textBox1.Text;
            noteToEdit.Description = textBox2.Text;
            noteToEdit.DueDate = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm");
            noteToEdit.Status = comboBox2.SelectedItem.ToString();
            noteToEdit.Priority = int.Parse(comboBox1.SelectedItem.ToString());

            db.UpdateNote(noteToEdit);
            mainForm.RefreshTable();
            this.Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
