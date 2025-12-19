namespace контрольная
{
    partial class FormMenuAdmin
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
            this.label1 = new System.Windows.Forms.Label();
            this.Label_Dobro = new System.Windows.Forms.Label();
            this.Label_FIO = new System.Windows.Forms.Label();
            this.Label_Admin = new System.Windows.Forms.Label();
            this.Button_Arendator = new System.Windows.Forms.Button();
            this.Button_Exit2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("News706 BT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(155, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "Меню";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Label_Dobro
            // 
            this.Label_Dobro.AutoSize = true;
            this.Label_Dobro.Location = new System.Drawing.Point(22, 125);
            this.Label_Dobro.Name = "Label_Dobro";
            this.Label_Dobro.Size = new System.Drawing.Size(104, 13);
            this.Label_Dobro.TabIndex = 1;
            this.Label_Dobro.Text = "Добро пожаловать";
            // 
            // Label_FIO
            // 
            this.Label_FIO.AutoSize = true;
            this.Label_FIO.Location = new System.Drawing.Point(22, 167);
            this.Label_FIO.Name = "Label_FIO";
            this.Label_FIO.Size = new System.Drawing.Size(35, 13);
            this.Label_FIO.TabIndex = 2;
            this.Label_FIO.Text = "label3";
            // 
            // Label_Admin
            // 
            this.Label_Admin.AutoSize = true;
            this.Label_Admin.Location = new System.Drawing.Point(315, 125);
            this.Label_Admin.Name = "Label_Admin";
            this.Label_Admin.Size = new System.Drawing.Size(86, 13);
            this.Label_Admin.TabIndex = 3;
            this.Label_Admin.Text = "Администратор";
            // 
            // Button_Arendator
            // 
            this.Button_Arendator.Location = new System.Drawing.Point(165, 218);
            this.Button_Arendator.Name = "Button_Arendator";
            this.Button_Arendator.Size = new System.Drawing.Size(135, 23);
            this.Button_Arendator.TabIndex = 4;
            this.Button_Arendator.Text = "Показать арендаторов";
            this.Button_Arendator.UseVisualStyleBackColor = true;
            // 
            // Button_Exit2
            // 
            this.Button_Exit2.Location = new System.Drawing.Point(25, 52);
            this.Button_Exit2.Name = "Button_Exit2";
            this.Button_Exit2.Size = new System.Drawing.Size(75, 23);
            this.Button_Exit2.TabIndex = 5;
            this.Button_Exit2.Text = "Выйти";
            this.Button_Exit2.UseVisualStyleBackColor = true;
            // 
            // FormMenuAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 292);
            this.Controls.Add(this.Button_Exit2);
            this.Controls.Add(this.Button_Arendator);
            this.Controls.Add(this.Label_Admin);
            this.Controls.Add(this.Label_FIO);
            this.Controls.Add(this.Label_Dobro);
            this.Controls.Add(this.label1);
            this.Name = "FormMenuAdmin";
            this.Text = "FormMenuAdmin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Label_Dobro;
        private System.Windows.Forms.Label Label_FIO;
        private System.Windows.Forms.Label Label_Admin;
        private System.Windows.Forms.Button Button_Arendator;
        private System.Windows.Forms.Button Button_Exit2;
    }
}