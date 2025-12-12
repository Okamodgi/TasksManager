using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace TasksManager
{
    public partial class Main : Form
    {
        private Database db;

        public Main()
        {
            InitializeComponent();
            db = new Database("tasks.db");  // база по умолчанию
            db.CreateDatabase();
            RefreshTable();
            RefreshBackupList();
        }

        public void RefreshTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = db.LoadNotes();
        }

        public void RefreshBackupList()
        {
            Directory.CreateDirectory("Backup");
            string[] backups = Directory.GetFiles("Backup", "*.db");

            var backupList = new List<object>();
            foreach (var file in backups)
            {
                backupList.Add(new { Name = Path.GetFileName(file), FullPath = file });
            }

            dataGridView2.DataSource = backupList;
            if (dataGridView2.Columns["FullPath"] != null)
                dataGridView2.Columns["FullPath"].Visible = false;
        }

        private void buttonAddNote_Click(object sender, EventArgs e)
        {
            AddTasks add = new AddTasks(db, this);
            add.ShowDialog();
        }

        private void buttonEditNote_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Note selectedNote = (Note)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedNote != null)
                {
                    EditTask editForm = new EditTask(db, this, selectedNote);
                    editForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Выберите заметку для редактирования.");
                }
            }
            else
            {
                MessageBox.Show("Выберите заметку для редактирования.");
            }
        }

        private void buttonDeleteNote_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Note selectedNote = (Note)dataGridView1.CurrentRow.DataBoundItem;
                db.DeleteNote(selectedNote.Id);
                RefreshTable();
            }
        }

        private void buttonCreateDB_Click(object sender, EventArgs e)
        {
            NewDatabaseForm inputForm = new NewDatabaseForm();
            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                string dbName = inputForm.DatabaseName;

                // Создаём папку Backup, если её нет
                Directory.CreateDirectory("Backup");

                // Новый файл базы сразу в Backup
                string newDbFile = Path.Combine("Backup", dbName + ".db");

                // Создаём базу сразу в Backup
                db = new Database(newDbFile);
                db.CreateDatabase();

                RefreshTable();
                RefreshBackupList();

                MessageBox.Show($"Новая база создана и находится в Backup: {newDbFile}");
            }
        }
        private void buttonDeleteDb_Click(object sender, EventArgs e)
        {
            string currentDbFile = db.DbFile;

            // Удаляем текущую базу
            if (File.Exists(currentDbFile))
            {
                File.Delete(currentDbFile);
            }

            // Удаляем соответствующий бэкап в папке Backup (если он там есть)
            string backupFile = Path.Combine("Backup", Path.GetFileName(currentDbFile));
            if (File.Exists(backupFile))
            {
                File.Delete(backupFile);
            }

            // Проверяем, есть ли другие бэкапы
            Directory.CreateDirectory("Backup");
            string[] backups = Directory.GetFiles("Backup", "*.db");
            if (backups.Length > 0)
            {
                string firstBackup = backups[0];
                db = new Database(firstBackup);
                RefreshTable();
                MessageBox.Show($"Текущая база удалена. Загружен первый бэкап: {Path.GetFileName(firstBackup)}");
            }
            else
            {
                MessageBox.Show("Текущая база удалена. Бэкапов больше нет.");
                dataGridView1.DataSource = null;
            }

            RefreshBackupList();
        }



        private void buttonOpenBackup_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                string backupFile = dataGridView2.CurrentRow.Cells["FullPath"].Value.ToString();
                if (File.Exists(backupFile))
                {
                    // Загружаем выбранный бэкап как текущую базу для работы
                    db = new Database(backupFile);
                    RefreshTable();
                    MessageBox.Show($"Бэкап {Path.GetFileName(backupFile)} загружен как текущая база.");
                }
            }
            else
            {
                MessageBox.Show("Выберите бэкап для открытия.");
            }
        }
    }
}
