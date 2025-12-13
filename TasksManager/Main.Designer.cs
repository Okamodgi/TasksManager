namespace TasksManager
{
    partial class Main
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView TasksList;
        private System.Windows.Forms.DataGridView BackapList;
        private System.Windows.Forms.Button AddTask;
        private System.Windows.Forms.Button EditTask;
        private System.Windows.Forms.Button DeleteTask;
        private System.Windows.Forms.Button AddDb;
        private System.Windows.Forms.Button DeleteDb;
        private System.Windows.Forms.Button ExportBd;
        private System.Windows.Forms.Button ImportBd;
        private System.Windows.Forms.Button OtchetAdd;
        private System.Windows.Forms.Button OpenBackup;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.TasksList = new System.Windows.Forms.DataGridView();
            this.BackapList = new System.Windows.Forms.DataGridView();
            this.AddTask = new System.Windows.Forms.Button();
            this.EditTask = new System.Windows.Forms.Button();
            this.DeleteTask = new System.Windows.Forms.Button();
            this.AddDb = new System.Windows.Forms.Button();
            this.DeleteDb = new System.Windows.Forms.Button();
            this.ExportBd = new System.Windows.Forms.Button();
            this.ImportBd = new System.Windows.Forms.Button();
            this.OtchetAdd = new System.Windows.Forms.Button();
            this.OpenBackup = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TasksList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackapList)).BeginInit();
            this.SuspendLayout();
            // 
            // TasksList
            // 
            this.TasksList.ColumnHeadersHeight = 29;
            this.TasksList.Location = new System.Drawing.Point(256, 44);
            this.TasksList.Name = "TasksList";
            this.TasksList.RowHeadersWidth = 51;
            this.TasksList.Size = new System.Drawing.Size(696, 478);
            this.TasksList.TabIndex = 0;
            // 
            // BackapList
            // 
            this.BackapList.ColumnHeadersHeight = 29;
            this.BackapList.Location = new System.Drawing.Point(958, 44);
            this.BackapList.Name = "BackapList";
            this.BackapList.RowHeadersWidth = 51;
            this.BackapList.Size = new System.Drawing.Size(241, 478);
            this.BackapList.TabIndex = 1;
            // 
            // AddTask
            // 
            this.AddTask.Location = new System.Drawing.Point(25, 88);
            this.AddTask.Name = "AddTask";
            this.AddTask.Size = new System.Drawing.Size(212, 27);
            this.AddTask.TabIndex = 2;
            this.AddTask.Text = "Добавить заметку";
            this.AddTask.Click += new System.EventHandler(this.buttonAddNote_Click);
            // 
            // EditTask
            // 
            this.EditTask.Location = new System.Drawing.Point(25, 121);
            this.EditTask.Name = "EditTask";
            this.EditTask.Size = new System.Drawing.Size(212, 27);
            this.EditTask.TabIndex = 3;
            this.EditTask.Text = "Редактировать заметку";
            this.EditTask.Click += new System.EventHandler(this.buttonEditNote_Click);
            // 
            // DeleteTask
            // 
            this.DeleteTask.Location = new System.Drawing.Point(25, 154);
            this.DeleteTask.Name = "DeleteTask";
            this.DeleteTask.Size = new System.Drawing.Size(212, 27);
            this.DeleteTask.TabIndex = 4;
            this.DeleteTask.Text = "Удалить заметку";
            this.DeleteTask.Click += new System.EventHandler(this.buttonDeleteNote_Click);
            // 
            // AddDb
            // 
            this.AddDb.Location = new System.Drawing.Point(25, 211);
            this.AddDb.Name = "AddDb";
            this.AddDb.Size = new System.Drawing.Size(212, 27);
            this.AddDb.TabIndex = 5;
            this.AddDb.Text = "Создать БД";
            this.AddDb.Click += new System.EventHandler(this.buttonCreateDB_Click);
            // 
            // DeleteDb
            // 
            this.DeleteDb.Location = new System.Drawing.Point(25, 244);
            this.DeleteDb.Name = "DeleteDb";
            this.DeleteDb.Size = new System.Drawing.Size(212, 27);
            this.DeleteDb.TabIndex = 6;
            this.DeleteDb.Text = "Удалить БД";
            this.DeleteDb.Click += new System.EventHandler(this.buttonDeleteDb_Click);
            // 
            // ExportBd
            // 
            this.ExportBd.Location = new System.Drawing.Point(25, 301);
            this.ExportBd.Name = "ExportBd";
            this.ExportBd.Size = new System.Drawing.Size(212, 27);
            this.ExportBd.TabIndex = 7;
            this.ExportBd.Text = "Экспорт БД";
            // 
            // ImportBd
            // 
            this.ImportBd.Location = new System.Drawing.Point(25, 334);
            this.ImportBd.Name = "ImportBd";
            this.ImportBd.Size = new System.Drawing.Size(212, 27);
            this.ImportBd.TabIndex = 8;
            this.ImportBd.Text = "Импорт БД";
            this.ImportBd.Click += new System.EventHandler(this.buttonImportBd_Click);
            // 
            // OtchetAdd
            // 
            this.OtchetAdd.Location = new System.Drawing.Point(25, 396);
            this.OtchetAdd.Name = "OtchetAdd";
            this.OtchetAdd.Size = new System.Drawing.Size(212, 27);
            this.OtchetAdd.TabIndex = 8;
            this.OtchetAdd.Text = "Отчет";
            this.OtchetAdd.UseVisualStyleBackColor = true;
            this.OtchetAdd.Click += new System.EventHandler(this.buttonOtchet_Click);
            // 
            // OpenBackup
            // 
            this.OpenBackup.Location = new System.Drawing.Point(25, 464);
            this.OpenBackup.Name = "OpenBackup";
            this.OpenBackup.Size = new System.Drawing.Size(212, 27);
            this.OpenBackup.TabIndex = 9;
            this.OpenBackup.Text = "Открыть выбранный бэкап";
            this.OpenBackup.Click += new System.EventHandler(this.buttonOpenBackup_Click);
            // 
            // Main
            // 
            this.ClientSize = new System.Drawing.Size(1211, 534);
            this.Controls.Add(this.TasksList);
            this.Controls.Add(this.BackapList);
            this.Controls.Add(this.AddTask);
            this.Controls.Add(this.EditTask);
            this.Controls.Add(this.DeleteTask);
            this.Controls.Add(this.AddDb);
            this.Controls.Add(this.DeleteDb);
            this.Controls.Add(this.ExportBd);
            this.Controls.Add(this.ImportBd);
            this.Controls.Add(this.OtchetAdd);
            this.Controls.Add(this.OpenBackup);
            this.Name = "Main";
            this.Text = "Tasks Manager";
            ((System.ComponentModel.ISupportInitialize)(this.TasksList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackapList)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
