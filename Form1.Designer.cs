namespace Assignment3._3._2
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
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            addressTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            addStudentButton = new Button();
            deleteStudentButton = new Button();
            resultLabel = new Label();
            studentIdTextBox = new TextBox();
            monthComboBox = new ComboBox();
            gradeComboBox = new ComboBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ImeMode = ImeMode.Off;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(884, 869);
            dataGridView1.TabIndex = 0;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(922, 76);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(572, 39);
            firstNameTextBox.TabIndex = 1;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(922, 203);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(572, 39);
            lastNameTextBox.TabIndex = 2;
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(922, 331);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(572, 39);
            addressTextBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1165, 28);
            label1.Name = "label1";
            label1.Size = new Size(129, 32);
            label1.TabIndex = 5;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1165, 148);
            label2.Name = "label2";
            label2.Size = new Size(126, 32);
            label2.TabIndex = 6;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1165, 280);
            label3.Name = "label3";
            label3.Size = new Size(98, 32);
            label3.TabIndex = 7;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1313, 530);
            label4.Name = "label4";
            label4.Size = new Size(77, 32);
            label4.TabIndex = 8;
            label4.Text = "Grade";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(922, 530);
            label5.Name = "label5";
            label5.Size = new Size(232, 32);
            label5.TabIndex = 9;
            label5.Text = "Month of Admission";
            // 
            // addStudentButton
            // 
            addStudentButton.Location = new Point(960, 694);
            addStudentButton.Name = "addStudentButton";
            addStudentButton.Size = new Size(150, 46);
            addStudentButton.TabIndex = 11;
            addStudentButton.Text = "Add Student";
            addStudentButton.UseVisualStyleBackColor = true;
            addStudentButton.Click += addStudentButton_Click;
            // 
            // deleteStudentButton
            // 
            deleteStudentButton.Location = new Point(1281, 694);
            deleteStudentButton.Name = "deleteStudentButton";
            deleteStudentButton.Size = new Size(150, 46);
            deleteStudentButton.TabIndex = 12;
            deleteStudentButton.Text = "Delete Student";
            deleteStudentButton.UseVisualStyleBackColor = true;
            deleteStudentButton.Click += deleteStudentButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(1037, 849);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(73, 32);
            resultLabel.TabIndex = 13;
            resultLabel.Text = "result";
            // 
            // studentIdTextBox
            // 
            studentIdTextBox.Location = new Point(922, 456);
            studentIdTextBox.Name = "studentIdTextBox";
            studentIdTextBox.Size = new Size(571, 39);
            studentIdTextBox.TabIndex = 14;
            // 
            // monthComboBox
            // 
            monthComboBox.FormattingEnabled = true;
            monthComboBox.Location = new Point(922, 588);
            monthComboBox.Name = "monthComboBox";
            monthComboBox.Size = new Size(242, 40);
            monthComboBox.TabIndex = 15;
            // 
            // gradeComboBox
            // 
            gradeComboBox.FormattingEnabled = true;
            gradeComboBox.Location = new Point(1240, 588);
            gradeComboBox.Name = "gradeComboBox";
            gradeComboBox.Size = new Size(242, 40);
            gradeComboBox.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1165, 403);
            label6.Name = "label6";
            label6.Size = new Size(127, 32);
            label6.TabIndex = 17;
            label6.Text = "Student ID";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1505, 1233);
            Controls.Add(label6);
            Controls.Add(gradeComboBox);
            Controls.Add(monthComboBox);
            Controls.Add(studentIdTextBox);
            Controls.Add(resultLabel);
            Controls.Add(deleteStudentButton);
            Controls.Add(addStudentButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addressTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private TextBox addressTextBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button addStudentButton;
        private Button deleteStudentButton;
        private Label resultLabel;
        private TextBox studentIdTextBox;
        private ComboBox monthComboBox;
        private ComboBox gradeComboBox;
        private Label label6;
    }
}
