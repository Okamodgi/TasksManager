namespace TasksManager
{
    partial class EditTask
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dateTimePickerTask = new System.Windows.Forms.DateTimePicker();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.comboBoxPriorit = new System.Windows.Forms.ComboBox();
            this.textBoxOpis = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.cancel = new System.Windows.Forms.Button();
            this.SaveTask = new System.Windows.Forms.Button();
            this.PrioritTask = new System.Windows.Forms.Label();
            this.StatusTask = new System.Windows.Forms.Label();
            this.TaskData = new System.Windows.Forms.Label();
            this.OpisanieTasks = new System.Windows.Forms.Label();
            this.NameTask = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // dateTimePickerTask
            // 
            this.dateTimePickerTask.Location = new System.Drawing.Point(251, 155);
            this.dateTimePickerTask.Name = "dateTimePickerTask";
            this.dateTimePickerTask.Size = new System.Drawing.Size(175, 22);
            this.dateTimePickerTask.TabIndex = 23;
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(251, 229);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(175, 24);
            this.comboBoxStatus.TabIndex = 22;
            // 
            // comboBoxPriorit
            // 
            this.comboBoxPriorit.FormattingEnabled = true;
            this.comboBoxPriorit.Location = new System.Drawing.Point(251, 283);
            this.comboBoxPriorit.Name = "comboBoxPriorit";
            this.comboBoxPriorit.Size = new System.Drawing.Size(175, 24);
            this.comboBoxPriorit.TabIndex = 21;
            // 
            // textBoxOpis
            // 
            this.textBoxOpis.Location = new System.Drawing.Point(251, 81);
            this.textBoxOpis.Name = "textBoxOpis";
            this.textBoxOpis.Size = new System.Drawing.Size(175, 22);
            this.textBoxOpis.TabIndex = 20;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(251, 37);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(175, 22);
            this.textBoxName.TabIndex = 19;
            // 
            // cancel
            // 
            this.cancel.Location = new System.Drawing.Point(251, 359);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(123, 42);
            this.cancel.TabIndex = 18;
            this.cancel.Text = "Отмена";
            this.cancel.UseVisualStyleBackColor = true;
            // 
            // SaveTask
            // 
            this.SaveTask.Location = new System.Drawing.Point(105, 359);
            this.SaveTask.Name = "SaveTask";
            this.SaveTask.Size = new System.Drawing.Size(140, 42);
            this.SaveTask.TabIndex = 17;
            this.SaveTask.Text = "Сохранить";
            this.SaveTask.UseVisualStyleBackColor = true;
            // 
            // PrioritTask
            // 
            this.PrioritTask.AutoSize = true;
            this.PrioritTask.Location = new System.Drawing.Point(44, 283);
            this.PrioritTask.Name = "PrioritTask";
            this.PrioritTask.Size = new System.Drawing.Size(82, 16);
            this.PrioritTask.TabIndex = 16;
            this.PrioritTask.Text = "Приоритет:";
            // 
            // StatusTask
            // 
            this.StatusTask.AutoSize = true;
            this.StatusTask.Location = new System.Drawing.Point(44, 229);
            this.StatusTask.Name = "StatusTask";
            this.StatusTask.Size = new System.Drawing.Size(56, 16);
            this.StatusTask.TabIndex = 15;
            this.StatusTask.Text = "Статус:";
            // 
            // TaskData
            // 
            this.TaskData.AutoSize = true;
            this.TaskData.Location = new System.Drawing.Point(44, 155);
            this.TaskData.Name = "TaskData";
            this.TaskData.Size = new System.Drawing.Size(125, 16);
            this.TaskData.TabIndex = 14;
            this.TaskData.Text = "Дата выполнения:";
            // 
            // OpisanieTasks
            // 
            this.OpisanieTasks.AutoSize = true;
            this.OpisanieTasks.Location = new System.Drawing.Point(44, 96);
            this.OpisanieTasks.Name = "OpisanieTasks";
            this.OpisanieTasks.Size = new System.Drawing.Size(133, 16);
            this.OpisanieTasks.TabIndex = 13;
            this.OpisanieTasks.Text = "Описание заметки:";
            // 
            // NameTask
            // 
            this.NameTask.AutoSize = true;
            this.NameTask.Location = new System.Drawing.Point(44, 37);
            this.NameTask.Name = "NameTask";
            this.NameTask.Size = new System.Drawing.Size(94, 16);
            this.NameTask.TabIndex = 12;
            this.NameTask.Text = "Имя заметки:";
            // 
            // EditTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 431);
            this.Controls.Add(this.dateTimePickerTask);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.comboBoxPriorit);
            this.Controls.Add(this.textBoxOpis);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.SaveTask);
            this.Controls.Add(this.PrioritTask);
            this.Controls.Add(this.StatusTask);
            this.Controls.Add(this.TaskData);
            this.Controls.Add(this.OpisanieTasks);
            this.Controls.Add(this.NameTask);
            this.Name = "EditTask";
            this.Text = "EditTask";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickerTask;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.ComboBox comboBoxPriorit;
        private System.Windows.Forms.TextBox textBoxOpis;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button SaveTask;
        private System.Windows.Forms.Label PrioritTask;
        private System.Windows.Forms.Label StatusTask;
        private System.Windows.Forms.Label TaskData;
        private System.Windows.Forms.Label OpisanieTasks;
        private System.Windows.Forms.Label NameTask;
    }
}