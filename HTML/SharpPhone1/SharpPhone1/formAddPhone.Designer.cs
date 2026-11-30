namespace SharpPhone1
{
    partial class formAddPhone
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
            label2 = new Label();
            label3 = new Label();
            txtBrand = new TextBox();
            txtModel = new TextBox();
            txtSize = new TextBox();
            Prijs = new Label();
            txtPrice = new TextBox();
            btnCancel = new Button();
            btnOk = new Button();
            Voorraad = new Label();
            txtVoorraad = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "Merk";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 41);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 1;
            label2.Text = "Model";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 75);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Size[MB]";
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(59, 9);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(100, 23);
            txtBrand.TabIndex = 3;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(59, 41);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(100, 23);
            txtModel.TabIndex = 4;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(59, 72);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(100, 23);
            txtSize.TabIndex = 5;
            // 
            // Prijs
            // 
            Prijs.AutoSize = true;
            Prijs.Location = new Point(17, 107);
            Prijs.Name = "Prijs";
            Prijs.Size = new Size(29, 15);
            Prijs.TabIndex = 6;
            Prijs.Text = "Prijs";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(59, 104);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 7;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(12, 415);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(713, 415);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 9;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // Voorraad
            // 
            Voorraad.AutoSize = true;
            Voorraad.Location = new Point(-1, 142);
            Voorraad.Name = "Voorraad";
            Voorraad.Size = new Size(54, 15);
            Voorraad.TabIndex = 12;
            Voorraad.Text = "Voorraad";
            // 
            // txtVoorraad
            // 
            txtVoorraad.Location = new Point(59, 142);
            txtVoorraad.Name = "txtVoorraad";
            txtVoorraad.Size = new Size(100, 23);
            txtVoorraad.TabIndex = 13;
            // 
            // formAddPhone
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(800, 450);
            Controls.Add(txtVoorraad);
            Controls.Add(Voorraad);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Controls.Add(txtPrice);
            Controls.Add(Prijs);
            Controls.Add(txtSize);
            Controls.Add(txtModel);
            Controls.Add(txtBrand);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "formAddPhone";
            Tag = "Edit Phone";
            Text = "Edit Phone";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBrand;
        private TextBox txtModel;
        private TextBox txtSize;
        private Label Prijs;    
        private TextBox txtPrice;
        private Button btnCancel;
        private Button btnOk;
        private Label Voorraad;
        private TextBox txtVoorraad;
    }
}