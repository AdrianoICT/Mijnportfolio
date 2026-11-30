namespace SharpPhone1
{
    partial class Form1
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
            label1 = new Label();
            listPhones = new ListBox();
            btnAddPhone = new Button();
            btnModify = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(734, 9);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Voorraad";
            // 
            // listPhones
            // 
            listPhones.BackColor = SystemColors.Info;
            listPhones.ForeColor = SystemColors.ActiveCaptionText;
            listPhones.FormattingEnabled = true;
            listPhones.ItemHeight = 15;
            listPhones.Location = new Point(12, 12);
            listPhones.Name = "listPhones";
            listPhones.Size = new Size(153, 424);
            listPhones.TabIndex = 1;
            // 
            // btnAddPhone
            // 
            btnAddPhone.Location = new Point(187, 32);
            btnAddPhone.Name = "btnAddPhone";
            btnAddPhone.Size = new Size(75, 24);
            btnAddPhone.TabIndex = 2;
            btnAddPhone.Text = "+";
            btnAddPhone.UseCompatibleTextRendering = true;
            btnAddPhone.UseVisualStyleBackColor = true;
            btnAddPhone.Click += btnAddPhone_Click;
            // 
            // btnModify
            // 
            btnModify.Location = new Point(187, 105);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(75, 23);
            btnModify.TabIndex = 3;
            btnModify.Text = "Aanpassen";
            btnModify.UseVisualStyleBackColor = true;
            btnModify.Click += btnModify_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(800, 450);
            Controls.Add(btnModify);
            Controls.Add(btnAddPhone);
            Controls.Add(listPhones);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listPhones;
        private Button btnAddPhone;
        private Button btnModify;
    }
}