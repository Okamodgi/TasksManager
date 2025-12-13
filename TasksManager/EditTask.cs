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

            comboBoxStatus.Items.AddRange(new string[] { "Новое", "В процессе", "Завершено" });
            comboBoxPriorit.Items.AddRange(new string[] { "1", "2", "3", "4", "5" });

            textBoxName.Text = noteToEdit.Title;
            textBoxOpis.Text = noteToEdit.Description;
            dateTimePickerTask.Value = DateTime.Parse(noteToEdit.DueDate);
            comboBoxStatus.SelectedItem = noteToEdit.Status;
            comboBoxPriorit.SelectedItem = noteToEdit.Priority.ToString();

            SaveTask.Click += SaveTask_Click;
            cancel.Click += Cancel_Click;
        }

        private void SaveTask_Click(object sender, EventArgs e)
        {
            noteToEdit.Title = textBoxName.Text;
            noteToEdit.Description = textBoxOpis.Text;
            noteToEdit.DueDate = dateTimePickerTask.Value.ToString("yyyy-MM-dd HH:mm");
            noteToEdit.Status = comboBoxStatus.SelectedItem.ToString();
            noteToEdit.Priority = int.Parse(comboBoxPriorit.SelectedItem.ToString());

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
