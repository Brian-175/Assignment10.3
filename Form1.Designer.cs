namespace Assignment10._3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            label1 = new Label();
            addButton = new Button();
            deleteButton = new Button();
            updateButton = new Button();
            label2 = new Label();
            vinBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            yearBox = new TextBox();
            makeBox = new TextBox();
            modelBox = new TextBox();
            priceBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(37, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(445, 278);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 14);
            label1.Name = "label1";
            label1.Size = new Size(154, 32);
            label1.TabIndex = 1;
            label1.Text = "Car Database";
            // 
            // addButton
            // 
            addButton.Location = new Point(37, 352);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 2;
            addButton.Text = "Add Car";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(37, 392);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(75, 23);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Delete Car";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(134, 352);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(75, 23);
            updateButton.TabIndex = 4;
            updateButton.Text = "Update Car";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(522, 57);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 5;
            label2.Text = "VIN";
            // 
            // vinBox
            // 
            vinBox.Location = new Point(560, 49);
            vinBox.Name = "vinBox";
            vinBox.Size = new Size(156, 23);
            vinBox.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(522, 95);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 7;
            label3.Text = "Year";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(518, 133);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 8;
            label4.Text = "Make";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(512, 176);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 9;
            label5.Text = "Model";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(518, 213);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 10;
            label6.Text = "Price";
            // 
            // yearBox
            // 
            yearBox.Location = new Point(560, 87);
            yearBox.Name = "yearBox";
            yearBox.Size = new Size(156, 23);
            yearBox.TabIndex = 11;
            // 
            // makeBox
            // 
            makeBox.Location = new Point(560, 125);
            makeBox.Name = "makeBox";
            makeBox.Size = new Size(156, 23);
            makeBox.TabIndex = 12;
            // 
            // modelBox
            // 
            modelBox.Location = new Point(560, 168);
            modelBox.Name = "modelBox";
            modelBox.Size = new Size(156, 23);
            modelBox.TabIndex = 13;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(560, 210);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(156, 23);
            priceBox.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(priceBox);
            Controls.Add(modelBox);
            Controls.Add(makeBox);
            Controls.Add(yearBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(vinBox);
            Controls.Add(label2);
            Controls.Add(updateButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Car Management System";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button addButton;
        private Button deleteButton;
        private Button updateButton;
        private Label label2;
        private TextBox vinBox;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox yearBox;
        private TextBox makeBox;
        private TextBox modelBox;
        private TextBox priceBox;
    }
}
