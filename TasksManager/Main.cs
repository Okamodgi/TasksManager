using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Fonts;

namespace TasksManager
{

    public partial class Main : Form
    {
        private Database db;

        public Main()
        {
            InitializeComponent();

            // Подключаем наш FontResolver
            GlobalFontSettings.FontResolver = new FontResolver();

            db = new Database("tasks.db");  // база по умолчанию
            db.CreateDatabase();
            RefreshTable();
            RefreshBackupList();
        }

        public void RefreshTable()
        {
            TasksList.DataSource = null;
            TasksList.DataSource = db.LoadNotes();

            // Меняем заголовки столбцов
            if (TasksList.Columns["Id"] != null)
                TasksList.Columns["Id"].HeaderText = "ID";
            if (TasksList.Columns["Title"] != null)
                TasksList.Columns["Title"].HeaderText = "Название";
            if (TasksList.Columns["Description"] != null)
                TasksList.Columns["Description"].HeaderText = "Описание";
            if (TasksList.Columns["CreatedAt"] != null)
                TasksList.Columns["CreatedAt"].HeaderText = "Дата создания";
            if (TasksList.Columns["DueDate"] != null)
                TasksList.Columns["DueDate"].HeaderText = "Срок";
            if (TasksList.Columns["Status"] != null)
                TasksList.Columns["Status"].HeaderText = "Статус";
            if (TasksList.Columns["Priority"] != null)
                TasksList.Columns["Priority"].HeaderText = "Приоритет";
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

            BackapList.DataSource = backupList;
            if (BackapList.Columns["FullPath"] != null)
                BackapList.Columns["FullPath"].Visible = false;
        }

        private void buttonAddNote_Click(object sender, EventArgs e)
        {
            AddTasks add = new AddTasks(db, this);
            add.ShowDialog();
        }

        private void buttonEditNote_Click(object sender, EventArgs e)
        {
            if (TasksList.CurrentRow != null)
            {
                Note selectedNote = (Note)TasksList.CurrentRow.DataBoundItem;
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
            if (TasksList.CurrentRow != null)
            {
                Note selectedNote = (Note)TasksList.CurrentRow.DataBoundItem;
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
                string newDbFile = $"{dbName}.db";

                db = new Database(newDbFile);
                db.CreateDatabase();

                Directory.CreateDirectory("Backup");
                string backupFile = Path.Combine("Backup", newDbFile);
                File.Copy(newDbFile, backupFile, true);

                RefreshTable();
                RefreshBackupList();

                MessageBox.Show($"Новая база создана: {newDbFile}\nБэкап создан: {backupFile}");
            }
        }


        private void buttonDeleteDb_Click(object sender, EventArgs e)
        {
            string dbFile = db.DbFile;
            if (File.Exists(dbFile))
            {
                File.Delete(dbFile);
                string backupFile = Path.Combine("Backup", Path.GetFileName(dbFile));
                if (File.Exists(backupFile))
                    File.Delete(backupFile);

                string[] backups = Directory.GetFiles("Backup", "*.db");
                if (backups.Length > 0)
                {
                    db = new Database(backups[0]);
                    RefreshTable();
                    MessageBox.Show($"Текущая база удалена. Загружен бэкап: {Path.GetFileName(backups[0])}");
                }
                else
                {
                    db = new Database("tasks.db");
                    db.CreateDatabase();
                    RefreshTable();
                    MessageBox.Show("Текущая база удалена. Создана новая база по умолчанию.");
                }

                RefreshBackupList();
            }
        }

        private void buttonOpenBackup_Click(object sender, EventArgs e)
        {
            if (BackapList.CurrentRow != null)
            {
                string backupFile = BackapList.CurrentRow.Cells["FullPath"].Value.ToString();
                if (File.Exists(backupFile))
                {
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

        private void buttonOtchet_Click(object sender, EventArgs e)
        {
            try
            {
                var notes = db.LoadNotes();
                if (notes.Count == 0)
                {
                    MessageBox.Show("Нет заметок для отчета.");
                    return;
                }

                // Открываем диалог для выбора файла
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PDF файл (*.pdf)|*.pdf";
                    saveFileDialog.Title = "Сохранить отчет как";
                    saveFileDialog.FileName = "TaskReport.pdf";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string pdfFile = saveFileDialog.FileName;

                        // Создаем PDF-документ
                        PdfDocument document = new PdfDocument();
                        document.Info.Title = "Отчет по задачам";

                        XFont font = new XFont("Arial", 12);  // TTF через FontResolver
                        XBrush brush = XBrushes.Black;

                        PdfPage page = document.AddPage();
                        XGraphics gfx = XGraphics.FromPdfPage(page);

                        double yPoint = 20;

                        gfx.DrawString("Отчет по задачам", font, brush, new XRect(0, yPoint, page.Width, page.Height), XStringFormats.TopCenter);
                        yPoint += 40;

                        foreach (var note in notes)
                        {
                            string text = $"ID: {note.Id}, Название: {note.Title}, Описание: {note.Description}, Статус: {note.Status}, Приоритет: {note.Priority}, Дата: {note.DueDate}";
                            gfx.DrawString(text, font, brush, new XRect(20, yPoint, page.Width - 40, page.Height), XStringFormats.TopLeft);
                            yPoint += 25;

                            if (yPoint > page.Height - 40)
                            {
                                page = document.AddPage();
                                gfx = XGraphics.FromPdfPage(page);
                                yPoint = 20;
                            }
                        }


                        document.Save(pdfFile);
                        MessageBox.Show($"Отчет успешно создан: {pdfFile}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании отчета: " + ex.Message);
            }
        }
        private void buttonImportBd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "SQLite база данных (*.db)|*.db";
                openFileDialog.Title = "Выберите файл базы данных для импорта";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedDb = openFileDialog.FileName;

                    try
                    {
                        // Создаём бэкап текущей базы перед сменой
                        Directory.CreateDirectory("Backup");
                        string currentDbBackup = Path.Combine("Backup", Path.GetFileName(db.DbFile));
                        if (File.Exists(db.DbFile))
                        {
                            File.Copy(db.DbFile, currentDbBackup, true);
                        }

                        // Загружаем выбранную базу как текущую
                        db = new Database(selectedDb);
                        RefreshTable();
                        RefreshBackupList();

                        MessageBox.Show($"Файл {Path.GetFileName(selectedDb)} загружен как текущая база.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при импорте базы данных: " + ex.Message);
                    }
                }
            }
        }

    }
    public class FontResolver : IFontResolver
    {
        private readonly string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");

        public byte[] GetFont(string faceName)
        {
            if (!File.Exists(fontPath))
                throw new FileNotFoundException("Не найден TTF-шрифт Arial.", fontPath);
            return File.ReadAllBytes(fontPath);
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            return new FontResolverInfo("Arial#");
        }
    }
}
