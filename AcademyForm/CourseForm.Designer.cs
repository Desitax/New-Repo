namespace AcademyForm
{
    partial class CourseForm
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
            CourseName = new Label();
            CorseNameTextBox = new TextBox();
            CourseStartDate = new Label();
            CourseEndDate = new Label();
            AcademyIdTextBox = new TextBox();
            IdLabel = new Label();
            AddButton = new Button();
            MenuButton = new Button();
            ExitButton = new Button();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            SuspendLayout();
            // 
            // CourseName
            // 
            CourseName.AutoSize = true;
            CourseName.Location = new Point(38, 50);
            CourseName.Name = "CourseName";
            CourseName.Size = new Size(134, 20);
            CourseName.TabIndex = 0;
            CourseName.Text = "Enter course name:";
            // 
            // CorseNameTextBox
            // 
            CorseNameTextBox.Location = new Point(192, 43);
            CorseNameTextBox.Name = "CorseNameTextBox";
            CorseNameTextBox.Size = new Size(150, 27);
            CorseNameTextBox.TabIndex = 1;
            CorseNameTextBox.TextChanged += CorseNameTextBox_TextChanged;
            // 
            // CourseStartDate
            // 
            CourseStartDate.AutoSize = true;
            CourseStartDate.Location = new Point(38, 98);
            CourseStartDate.Name = "CourseStartDate";
            CourseStartDate.Size = new Size(160, 20);
            CourseStartDate.TabIndex = 3;
            CourseStartDate.Text = "Enter course start date:";
            // 
            // CourseEndDate
            // 
            CourseEndDate.AutoSize = true;
            CourseEndDate.Location = new Point(38, 145);
            CourseEndDate.Name = "CourseEndDate";
            CourseEndDate.Size = new Size(156, 20);
            CourseEndDate.TabIndex = 4;
            CourseEndDate.Text = "Enter course end date:";
            // 
            // AcademyIdTextBox
            // 
            AcademyIdTextBox.Location = new Point(229, 199);
            AcademyIdTextBox.Name = "AcademyIdTextBox";
            AcademyIdTextBox.Size = new Size(138, 27);
            AcademyIdTextBox.TabIndex = 6;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(38, 206);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(127, 20);
            IdLabel.TabIndex = 7;
            IdLabel.Text = "Enter academy id:";
            // 
            // AddButton
            // 
            AddButton.Location = new Point(327, 276);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(166, 62);
            AddButton.TabIndex = 8;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(611, 314);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(177, 62);
            MenuButton.TabIndex = 9;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(611, 392);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(176, 47);
            ExitButton.TabIndex = 10;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(229, 93);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 11;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(229, 145);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 12;
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(ExitButton);
            Controls.Add(MenuButton);
            Controls.Add(AddButton);
            Controls.Add(IdLabel);
            Controls.Add(AcademyIdTextBox);
            Controls.Add(CourseEndDate);
            Controls.Add(CourseStartDate);
            Controls.Add(CorseNameTextBox);
            Controls.Add(CourseName);
            Name = "CourseForm";
            Text = "CourseForm";
            Load += CourseForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CourseName;
        private TextBox CorseNameTextBox;
        private Label CourseStartDate;
        private Label CourseEndDate;
        private TextBox AcademyIdTextBox;
        private Label IdLabel;
        private Button AddButton;
        private Button MenuButton;
        private Button ExitButton;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
    }
}