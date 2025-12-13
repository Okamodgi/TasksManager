namespace TasksManager
{
    partial class AddTasks
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.NameTask = new System.Windows.Forms.Label();
            this.OpisanieTask = new System.Windows.Forms.Label();
            this.DataTask = new System.Windows.Forms.Label();
            this.TaskStatus = new System.Windows.Forms.Label();
            this.TaskPrioritet = new System.Windows.Forms.Label();
            this.SaveTask = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxOpis = new System.Windows.Forms.TextBox();
            this.comboBoxPriorit = new System.Windows.Forms.ComboBox();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.dateTimePickerTasks = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // NameTask
            // 
            this.NameTask.AutoSize = true;
            this.NameTask.Location = new System.Drawing.Point(31, 46);
            this.NameTask.Name = "NameTask";
            this.NameTask.Size = new System.Drawing.Size(94, 16);
            this.NameTask.TabIndex = 0;
            this.NameTask.Text = "Имя заметки:";
            // 
            // OpisanieTask
            // 
            this.OpisanieTask.AutoSize = true;
            this.OpisanieTask.Location = new System.Drawing.Point(31, 105);
            this.OpisanieTask.Name = "OpisanieTask";
            this.OpisanieTask.Size = new System.Drawing.Size(133, 16);
            this.OpisanieTask.TabIndex = 1;
            this.OpisanieTask.Text = "Описание заметки:";
            // 
            // DataTask
            // 
            this.DataTask.AutoSize = true;
            this.DataTask.Location = new System.Drawing.Point(31, 164);
            this.DataTask.Name = "DataTask";
            this.DataTask.Size = new System.Drawing.Size(125, 16);
            this.DataTask.TabIndex = 2;
            this.DataTask.Text = "Дата выполнения:";
            // 
            // TaskStatus
            // 
            this.TaskStatus.AutoSize = true;
            this.TaskStatus.Location = new System.Drawing.Point(31, 238);
            this.TaskStatus.Name = "TaskStatus";
            this.TaskStatus.Size = new System.Drawing.Size(56, 16);
            this.TaskStatus.TabIndex = 3;
            this.TaskStatus.Text = "Статус:";
            // 
            // TaskPrioritet
            // 
            this.TaskPrioritet.AutoSize = true;
            this.TaskPrioritet.Location = new System.Drawing.Point(31, 292);
            this.TaskPrioritet.Name = "TaskPrioritet";
            this.TaskPrioritet.Size = new System.Drawing.Size(82, 16);
            this.TaskPrioritet.TabIndex = 4;
            this.TaskPrioritet.Text = "Приоритет:";
            // 
            // SaveTask
            // 
            this.SaveTask.Location = new System.Drawing.Point(92, 368);
            this.SaveTask.Name = "SaveTask";
            this.SaveTask.Size = new System.Drawing.Size(140, 42);
            this.SaveTask.TabIndex = 5;
            this.SaveTask.Text = "Сохранить";
            this.SaveTask.UseVisualStyleBackColor = true;
            // 
            // cancel
            // 
            this.cancel.Location = new System.Drawing.Point(238, 368);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(123, 42);
            this.cancel.TabIndex = 6;
            this.cancel.Text = "Отмена";
            this.cancel.UseVisualStyleBackColor = true;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(238, 46);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(175, 22);
            this.textBoxName.TabIndex = 7;
            // 
            // textBoxOpis
            // 
            this.textBoxOpis.Location = new System.Drawing.Point(238, 90);
            this.textBoxOpis.Name = "textBoxOpis";
            this.textBoxOpis.Size = new System.Drawing.Size(175, 22);
            this.textBoxOpis.TabIndex = 8;
            // 
            // comboBoxPriorit
            // 
            this.comboBoxPriorit.FormattingEnabled = true;
            this.comboBoxPriorit.Location = new System.Drawing.Point(238, 292);
            this.comboBoxPriorit.Name = "comboBoxPriorit";
            this.comboBoxPriorit.Size = new System.Drawing.Size(175, 24);
            this.comboBoxPriorit.TabIndex = 9;
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(238, 238);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(175, 24);
            this.comboBoxStatus.TabIndex = 10;
            // 
            // dateTimePickerTasks
            // 
            this.dateTimePickerTasks.Location = new System.Drawing.Point(238, 164);
            this.dateTimePickerTasks.Name = "dateTimePickerTasks";
            this.dateTimePickerTasks.Size = new System.Drawing.Size(175, 22);
            this.dateTimePickerTasks.TabIndex = 11;
            // 
            // AddTasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 427);
            this.Controls.Add(this.dateTimePickerTasks);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.comboBoxPriorit);
            this.Controls.Add(this.textBoxOpis);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.SaveTask);
            this.Controls.Add(this.TaskPrioritet);
            this.Controls.Add(this.TaskStatus);
            this.Controls.Add(this.DataTask);
            this.Controls.Add(this.OpisanieTask);
            this.Controls.Add(this.NameTask);
            this.Name = "AddTasks";
            this.Text = "AddTasks";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label NameTask;
        private System.Windows.Forms.Label OpisanieTask;
        private System.Windows.Forms.Label DataTask;
        private System.Windows.Forms.Label TaskStatus;
        private System.Windows.Forms.Label TaskPrioritet;
        private System.Windows.Forms.Button SaveTask;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxOpis;
        private System.Windows.Forms.ComboBox comboBoxPriorit;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.DateTimePicker dateTimePickerTasks;
    }
}
