namespace TasksManager
{
    partial class Main
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.AddTask = new System.Windows.Forms.Button();
            this.EditTask = new System.Windows.Forms.Button();
            this.DeleteTask = new System.Windows.Forms.Button();
            this.AddDb = new System.Windows.Forms.Button();
            this.DeleteDb = new System.Windows.Forms.Button();
            this.ExportBd = new System.Windows.Forms.Button();
            this.ImportBd = new System.Windows.Forms.Button();
            this.OtchetAdd = new System.Windows.Forms.Button();
            this.OpenBackup = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(300, 44);
            this.dataGridView1.Size = new System.Drawing.Size(488, 381);

            // dataGridView2
            this.dataGridView2.Location = new System.Drawing.Point(818, 44);
            this.dataGridView2.Size = new System.Drawing.Size(284, 381);

            // AddTask
            this.AddTask.Location = new System.Drawing.Point(25, 88);
            this.AddTask.Size = new System.Drawing.Size(212, 27);
            this.AddTask.Text = "Добавить заметку";
            this.AddTask.Click += new System.EventHandler(this.buttonAddNote_Click);

            // EditTask
            this.EditTask.Location = new System.Drawing.Point(25, 121);
            this.EditTask.Size = new System.Drawing.Size(212, 27);
            this.EditTask.Text = "Редактировать заметку";
            this.EditTask.Click += new System.EventHandler(this.buttonEditNote_Click);

            // DeleteTask
            this.DeleteTask.Location = new System.Drawing.Point(25, 154);
            this.DeleteTask.Size = new System.Drawing.Size(212, 27);
            this.DeleteTask.Text = "Удалить заметку";
            this.DeleteTask.Click += new System.EventHandler(this.buttonDeleteNote_Click);

            // AddDb
            this.AddDb.Location = new System.Drawing.Point(25, 187);
            this.AddDb.Size = new System.Drawing.Size(212, 27);
            this.AddDb.Text = "Создать БД";
            this.AddDb.Click += new System.EventHandler(this.buttonCreateDB_Click);

            // DeleteDb
            this.DeleteDb.Location = new System.Drawing.Point(25, 220);
            this.DeleteDb.Size = new System.Drawing.Size(212, 27);
            this.DeleteDb.Text = "Удалить БД";
            this.DeleteDb.Click += new System.EventHandler(this.buttonDeleteDb_Click);

            // ExportBd
            this.ExportBd.Location = new System.Drawing.Point(25, 253);
            this.ExportBd.Size = new System.Drawing.Size(212, 27);
            this.ExportBd.Text = "Экспорт БД";

            // ImportBd
            this.ImportBd.Location = new System.Drawing.Point(25, 286);
            this.ImportBd.Size = new System.Drawing.Size(212, 27);
            this.ImportBd.Text = "Импорт БД";

            // OtchetAdd
            this.OtchetAdd.Location = new System.Drawing.Point(25, 319);
            this.OtchetAdd.Size = new System.Drawing.Size(212, 27);
            this.OtchetAdd.Text = "Отчет";

            // OpenBackup
            this.OpenBackup.Location = new System.Drawing.Point(25, 352);
            this.OpenBackup.Size = new System.Drawing.Size(212, 27);
            this.OpenBackup.Text = "Открыть выбранный бэкап";
            this.OpenBackup.Click += new System.EventHandler(this.buttonOpenBackup_Click);

            // Main Form
            this.ClientSize = new System.Drawing.Size(1160, 469);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dataGridView2);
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

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
