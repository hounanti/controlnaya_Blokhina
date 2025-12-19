namespace контрольная
{
    partial class FormMenuManager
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
            this.Label_Dobro2 = new System.Windows.Forms.Label();
            this.Label_FIO2 = new System.Windows.Forms.Label();
            this.Label_Manager = new System.Windows.Forms.Label();
            this.Button_TC = new System.Windows.Forms.Button();
            this.Button_Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("News706 BT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(156, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "Меню";
            // 
            // Label_Dobro2
            // 
            this.Label_Dobro2.AutoSize = true;
            this.Label_Dobro2.Location = new System.Drawing.Point(21, 120);
            this.Label_Dobro2.Name = "Label_Dobro2";
            this.Label_Dobro2.Size = new System.Drawing.Size(104, 13);
            this.Label_Dobro2.TabIndex = 1;
            this.Label_Dobro2.Text = "Добро пожаловать";
            // 
            // Label_FIO2
            // 
            this.Label_FIO2.AutoSize = true;
            this.Label_FIO2.Location = new System.Drawing.Point(21, 166);
            this.Label_FIO2.Name = "Label_FIO2";
            this.Label_FIO2.Size = new System.Drawing.Size(35, 13);
            this.Label_FIO2.TabIndex = 2;
            this.Label_FIO2.Text = "label3";
            // 
            // Label_Manager
            // 
            this.Label_Manager.AutoSize = true;
            this.Label_Manager.Location = new System.Drawing.Point(317, 120);
            this.Label_Manager.Name = "Label_Manager";
            this.Label_Manager.Size = new System.Drawing.Size(60, 13);
            this.Label_Manager.TabIndex = 3;
            this.Label_Manager.Text = "Менеджер";
            // 
            // Button_TC
            // 
            this.Button_TC.Location = new System.Drawing.Point(175, 201);
            this.Button_TC.Name = "Button_TC";
            this.Button_TC.Size = new System.Drawing.Size(94, 23);
            this.Button_TC.TabIndex = 4;
            this.Button_TC.Text = "Показать ТЦ";
            this.Button_TC.UseVisualStyleBackColor = true;
            // 
            // Button_Exit
            // 
            this.Button_Exit.Location = new System.Drawing.Point(24, 46);
            this.Button_Exit.Name = "Button_Exit";
            this.Button_Exit.Size = new System.Drawing.Size(75, 23);
            this.Button_Exit.TabIndex = 5;
            this.Button_Exit.Text = "Выйти";
            this.Button_Exit.UseVisualStyleBackColor = true;
            this.Button_Exit.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormMenuManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 260);
            this.Controls.Add(this.Button_Exit);
            this.Controls.Add(this.Button_TC);
            this.Controls.Add(this.Label_Manager);
            this.Controls.Add(this.Label_FIO2);
            this.Controls.Add(this.Label_Dobro2);
            this.Controls.Add(this.label1);
            this.Name = "FormMenuManager";
            this.Text = "FormMenuManager";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Label_Dobro2;
        private System.Windows.Forms.Label Label_FIO2;
        private System.Windows.Forms.Label Label_Manager;
        private System.Windows.Forms.Button Button_TC;
        private System.Windows.Forms.Button Button_Exit;
    }
}