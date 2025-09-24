namespace AcademyForm
{
    partial class InfoStudentForm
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
            ViewAllStudentsButton = new Button();
            ViewAllStudentsListBox = new ListBox();
            FindStudentByCityButton = new Button();
            StudentCitylabel = new Label();
            CityTextBox = new TextBox();
            ShowStudentByCityListBox = new ListBox();
            ViewStudentByCityButton = new Button();
            FindStudentBySubjectButton = new Button();
            SubjectNameLabel = new Label();
            SubjectNameTextBox = new TextBox();
            ShowStudentBySubjectListBox = new ListBox();
            ViewStudentBySubjectButton = new Button();
            FindStudentByNameButton = new Button();
            StudentNameLabel = new Label();
            StudentNametextBox = new TextBox();
            ShowStudentByNamelistBox = new ListBox();
            ViewStudentByNameButton = new Button();
            MenuButton = new Button();
            SuspendLayout();
            // 
            // ViewAllStudentsButton
            // 
            ViewAllStudentsButton.Location = new Point(18, 19);
            ViewAllStudentsButton.Name = "ViewAllStudentsButton";
            ViewAllStudentsButton.Size = new Size(159, 61);
            ViewAllStudentsButton.TabIndex = 0;
            ViewAllStudentsButton.Text = "View all students";
            ViewAllStudentsButton.UseVisualStyleBackColor = true;
            ViewAllStudentsButton.Click += ViewAllStudentsButton_Click;
            // 
            // ViewAllStudentsListBox
            // 
            ViewAllStudentsListBox.FormattingEnabled = true;
            ViewAllStudentsListBox.Location = new Point(18, 102);
            ViewAllStudentsListBox.Name = "ViewAllStudentsListBox";
            ViewAllStudentsListBox.Size = new Size(333, 124);
            ViewAllStudentsListBox.TabIndex = 4;
            // 
            // FindStudentByCityButton
            // 
            FindStudentByCityButton.Location = new Point(540, 19);
            FindStudentByCityButton.Name = "FindStudentByCityButton";
            FindStudentByCityButton.Size = new Size(209, 61);
            FindStudentByCityButton.TabIndex = 5;
            FindStudentByCityButton.Text = "Find student by city";
            FindStudentByCityButton.UseVisualStyleBackColor = true;
            FindStudentByCityButton.Click += FindStudentByCityButton_Click;
            // 
            // StudentCitylabel
            // 
            StudentCitylabel.AutoSize = true;
            StudentCitylabel.Location = new Point(489, 102);
            StudentCitylabel.Name = "StudentCitylabel";
            StudentCitylabel.Size = new Size(126, 20);
            StudentCitylabel.TabIndex = 6;
            StudentCitylabel.Text = "Enter student city:";
            // 
            // CityTextBox
            // 
            CityTextBox.Location = new Point(647, 95);
            CityTextBox.Name = "CityTextBox";
            CityTextBox.Size = new Size(131, 27);
            CityTextBox.TabIndex = 7;
            // 
            // ShowStudentByCityListBox
            // 
            ShowStudentByCityListBox.FormattingEnabled = true;
            ShowStudentByCityListBox.Location = new Point(418, 142);
            ShowStudentByCityListBox.Name = "ShowStudentByCityListBox";
            ShowStudentByCityListBox.Size = new Size(248, 64);
            ShowStudentByCityListBox.TabIndex = 8;
            // 
            // ViewStudentByCityButton
            // 
            ViewStudentByCityButton.Location = new Point(647, 160);
            ViewStudentByCityButton.Name = "ViewStudentByCityButton";
            ViewStudentByCityButton.Size = new Size(136, 27);
            ViewStudentByCityButton.TabIndex = 11;
            ViewStudentByCityButton.Text = "View";
            ViewStudentByCityButton.UseVisualStyleBackColor = true;
            ViewStudentByCityButton.Click += ViewStudentByCityButton_Click;
            // 
            // FindStudentBySubjectButton
            // 
            FindStudentBySubjectButton.Location = new Point(36, 264);
            FindStudentBySubjectButton.Name = "FindStudentBySubjectButton";
            FindStudentBySubjectButton.Size = new Size(209, 61);
            FindStudentBySubjectButton.TabIndex = 12;
            FindStudentBySubjectButton.Text = "Find student by subject";
            FindStudentBySubjectButton.UseVisualStyleBackColor = true;
            FindStudentBySubjectButton.Click += FindStudentBySubjectButton_Click;
            // 
            // SubjectNameLabel
            // 
            SubjectNameLabel.AutoSize = true;
            SubjectNameLabel.Location = new Point(36, 348);
            SubjectNameLabel.Name = "SubjectNameLabel";
            SubjectNameLabel.Size = new Size(138, 20);
            SubjectNameLabel.TabIndex = 13;
            SubjectNameLabel.Text = "Enter subject name:";
            // 
            // SubjectNameTextBox
            // 
            SubjectNameTextBox.Location = new Point(203, 341);
            SubjectNameTextBox.Name = "SubjectNameTextBox";
            SubjectNameTextBox.Size = new Size(131, 27);
            SubjectNameTextBox.TabIndex = 14;
            // 
            // ShowStudentBySubjectListBox
            // 
            ShowStudentBySubjectListBox.FormattingEnabled = true;
            ShowStudentBySubjectListBox.Location = new Point(18, 384);
            ShowStudentBySubjectListBox.Name = "ShowStudentBySubjectListBox";
            ShowStudentBySubjectListBox.Size = new Size(248, 64);
            ShowStudentBySubjectListBox.TabIndex = 15;
            // 
            // ViewStudentBySubjectButton
            // 
            ViewStudentBySubjectButton.Location = new Point(215, 411);
            ViewStudentBySubjectButton.Name = "ViewStudentBySubjectButton";
            ViewStudentBySubjectButton.Size = new Size(136, 27);
            ViewStudentBySubjectButton.TabIndex = 16;
            ViewStudentBySubjectButton.Text = "View";
            ViewStudentBySubjectButton.UseVisualStyleBackColor = true;
            ViewStudentBySubjectButton.Click += ViewStudentBySubjectButton_Click;
            // 
            // FindStudentByNameButton
            // 
            FindStudentByNameButton.Location = new Point(474, 264);
            FindStudentByNameButton.Name = "FindStudentByNameButton";
            FindStudentByNameButton.Size = new Size(209, 61);
            FindStudentByNameButton.TabIndex = 17;
            FindStudentByNameButton.Text = "Find student by name";
            FindStudentByNameButton.UseVisualStyleBackColor = true;
            FindStudentByNameButton.Click += FindStudentByNameButton_Click;
            // 
            // StudentNameLabel
            // 
            StudentNameLabel.AutoSize = true;
            StudentNameLabel.Location = new Point(474, 341);
            StudentNameLabel.Name = "StudentNameLabel";
            StudentNameLabel.Size = new Size(140, 20);
            StudentNameLabel.TabIndex = 18;
            StudentNameLabel.Text = "Enter student name:";
            // 
            // StudentNametextBox
            // 
            StudentNametextBox.Location = new Point(647, 341);
            StudentNametextBox.Name = "StudentNametextBox";
            StudentNametextBox.Size = new Size(131, 27);
            StudentNametextBox.TabIndex = 19;
            StudentNametextBox.TextChanged += StudentNametextBox_TextChanged;
            // 
            // ShowStudentByNamelistBox
            // 
            ShowStudentByNamelistBox.FormattingEnabled = true;
            ShowStudentByNamelistBox.Location = new Point(435, 364);
            ShowStudentByNamelistBox.Name = "ShowStudentByNamelistBox";
            ShowStudentByNamelistBox.Size = new Size(248, 64);
            ShowStudentByNamelistBox.TabIndex = 20;
            // 
            // ViewStudentByNameButton
            // 
            ViewStudentByNameButton.Location = new Point(642, 411);
            ViewStudentByNameButton.Name = "ViewStudentByNameButton";
            ViewStudentByNameButton.Size = new Size(136, 27);
            ViewStudentByNameButton.TabIndex = 21;
            ViewStudentByNameButton.Text = "View";
            ViewStudentByNameButton.UseVisualStyleBackColor = true;
            ViewStudentByNameButton.Click += ViewStudentByNameButton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(264, 19);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(145, 55);
            MenuButton.TabIndex = 22;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // InfoStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MenuButton);
            Controls.Add(ViewStudentByNameButton);
            Controls.Add(ShowStudentByNamelistBox);
            Controls.Add(StudentNametextBox);
            Controls.Add(StudentNameLabel);
            Controls.Add(FindStudentByNameButton);
            Controls.Add(ViewStudentBySubjectButton);
            Controls.Add(ShowStudentBySubjectListBox);
            Controls.Add(SubjectNameTextBox);
            Controls.Add(SubjectNameLabel);
            Controls.Add(FindStudentBySubjectButton);
            Controls.Add(ViewStudentByCityButton);
            Controls.Add(ShowStudentByCityListBox);
            Controls.Add(CityTextBox);
            Controls.Add(StudentCitylabel);
            Controls.Add(FindStudentByCityButton);
            Controls.Add(ViewAllStudentsListBox);
            Controls.Add(ViewAllStudentsButton);
            Name = "InfoStudentForm";
            Text = "InfoStudentForm";
            Load += InfoStudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ViewAllStudentsButton;
        private ListBox ViewAllStudentsListBox;
        private Button FindStudentByCityButton;
        private Label StudentCitylabel;
        private TextBox CityTextBox;
        private ListBox ShowStudentByCityListBox;
        private Button ViewStudentByCityButton;
        private Button FindStudentBySubjectButton;
        private Label SubjectNameLabel;
        private TextBox SubjectNameTextBox;
        private ListBox ShowStudentBySubjectListBox;
        private Button ViewStudentBySubjectButton;
        private Button FindStudentByNameButton;
        private Label StudentNameLabel;
        private TextBox StudentNametextBox;
        private ListBox ShowStudentByNamelistBox;
        private Button ViewStudentByNameButton;
        private Button MenuButton;
    }
}