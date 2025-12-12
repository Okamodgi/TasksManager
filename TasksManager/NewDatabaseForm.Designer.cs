using System.Windows.Forms;

namespace TasksManager
{
    partial class NewDatabaseForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxDbName;
        private Button buttonOk;
        private Button buttonCancel;
        private Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxDbName = new TextBox();
            this.buttonOk = new Button();
            this.buttonCancel = new Button();
            this.label1 = new Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Text = "Введите имя новой базы:";
            // 
            // textBoxDbName
            // 
            this.textBoxDbName.Location = new System.Drawing.Point(15, 50);
            this.textBoxDbName.Size = new System.Drawing.Size(250, 22);
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(15, 85);
            this.buttonOk.Size = new System.Drawing.Size(100, 30);
            this.buttonOk.Text = "OK";
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(165, 85);
            this.buttonCancel.Size = new System.Drawing.Size(100, 30);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // NewDatabaseForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 131);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxDbName);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.buttonCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "NewDatabaseForm";
            this.Text = "Новая база данных";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
