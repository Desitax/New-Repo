namespace AcademyForm
{
    partial class InfoSubjectForm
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
            ViewAllSubjectsButton = new Button();
            ViewAllSubjectsListBox = new ListBox();
            GetSubjectsByAcademyNameButton = new Button();
            AcademyNamelabel = new Label();
            AcademyNameTextBox = new TextBox();
            ShowSubjectsByAcademyNameListBox = new ListBox();
            ViewSubjectsByAcademyNameButton = new Button();
            GetSubjectsInCourseButton = new Button();
            CourseNameLabel = new Label();
            CourseNameTextBox = new TextBox();
            ShowSubjectsInCourselistBox = new ListBox();
            ViewStudentsInCourseButton = new Button();
            GetCoursesWithSubjectsbutton = new Button();
            labelCourseName = new Label();
            textBoxCourseName = new TextBox();
            ShowCoursesWithSubjectslistBox = new ListBox();
            ViewCoursesWithSubjectsbutton = new Button();
            MenuButton = new Button();
            SuspendLayout();
            // 
            // ViewAllSubjectsButton
            // 
            ViewAllSubjectsButton.Location = new Point(23, 12);
            ViewAllSubjectsButton.Name = "ViewAllSubjectsButton";
            ViewAllSubjectsButton.Size = new Size(159, 61);
            ViewAllSubjectsButton.TabIndex = 1;
            ViewAllSubjectsButton.Text = "View all subjects";
            ViewAllSubjectsButton.UseVisualStyleBackColor = true;
            ViewAllSubjectsButton.Click += ViewAllSubjectsButton_Click;
            // 
            // ViewAllSubjectsListBox
            // 
            ViewAllSubjectsListBox.FormattingEnabled = true;
            ViewAllSubjectsListBox.Location = new Point(23, 88);
            ViewAllSubjectsListBox.Name = "ViewAllSubjectsListBox";
            ViewAllSubjectsListBox.Size = new Size(333, 124);
            ViewAllSubjectsListBox.TabIndex = 5;
            // 
            // GetSubjectsByAcademyNameButton
            // 
            GetSubjectsByAcademyNameButton.Location = new Point(525, 12);
            GetSubjectsByAcademyNameButton.Name = "GetSubjectsByAcademyNameButton";
            GetSubjectsByAcademyNameButton.Size = new Size(200, 68);
            GetSubjectsByAcademyNameButton.TabIndex = 6;
            GetSubjectsByAcademyNameButton.Text = "Get subjects by academy name";
            GetSubjectsByAcademyNameButton.UseVisualStyleBackColor = true;
            GetSubjectsByAcademyNameButton.Click += GetSubjectsByAcademyNameButton_Click;
            // 
            // AcademyNamelabel
            // 
            AcademyNamelabel.AutoSize = true;
            AcademyNamelabel.Location = new Point(502, 88);
            AcademyNamelabel.Name = "AcademyNamelabel";
            AcademyNamelabel.Size = new Size(151, 20);
            AcademyNamelabel.TabIndex = 7;
            AcademyNamelabel.Text = "Enter academy name:";
            // 
            // AcademyNameTextBox
            // 
            AcademyNameTextBox.Location = new Point(659, 86);
            AcademyNameTextBox.Name = "AcademyNameTextBox";
            AcademyNameTextBox.Size = new Size(131, 27);
            AcademyNameTextBox.TabIndex = 8;
            // 
            // ShowSubjectsByAcademyNameListBox
            // 
            ShowSubjectsByAcademyNameListBox.FormattingEnabled = true;
            ShowSubjectsByAcademyNameListBox.Location = new Point(421, 119);
            ShowSubjectsByAcademyNameListBox.Name = "ShowSubjectsByAcademyNameListBox";
            ShowSubjectsByAcademyNameListBox.Size = new Size(248, 64);
            ShowSubjectsByAcademyNameListBox.TabIndex = 9;
            // 
            // ViewSubjectsByAcademyNameButton
            // 
            ViewSubjectsByAcademyNameButton.Location = new Point(659, 146);
            ViewSubjectsByAcademyNameButton.Name = "ViewSubjectsByAcademyNameButton";
            ViewSubjectsByAcademyNameButton.Size = new Size(136, 27);
            ViewSubjectsByAcademyNameButton.TabIndex = 12;
            ViewSubjectsByAcademyNameButton.Text = "View";
            ViewSubjectsByAcademyNameButton.UseVisualStyleBackColor = true;
            ViewSubjectsByAcademyNameButton.Click += ViewSubjectsByAcademyNameButton_Click;
            // 
            // GetSubjectsInCourseButton
            // 
            GetSubjectsInCourseButton.Location = new Point(23, 256);
            GetSubjectsInCourseButton.Name = "GetSubjectsInCourseButton";
            GetSubjectsInCourseButton.Size = new Size(200, 68);
            GetSubjectsInCourseButton.TabIndex = 13;
            GetSubjectsInCourseButton.Text = "Get subjects in course";
            GetSubjectsInCourseButton.UseVisualStyleBackColor = true;
            GetSubjectsInCourseButton.Click += GetSubjectsInCourseButton_Click;
            // 
            // CourseNameLabel
            // 
            CourseNameLabel.AutoSize = true;
            CourseNameLabel.Location = new Point(23, 337);
            CourseNameLabel.Name = "CourseNameLabel";
            CourseNameLabel.Size = new Size(134, 20);
            CourseNameLabel.TabIndex = 14;
            CourseNameLabel.Text = "Enter course name:";
            // 
            // CourseNameTextBox
            // 
            CourseNameTextBox.Location = new Point(190, 334);
            CourseNameTextBox.Name = "CourseNameTextBox";
            CourseNameTextBox.Size = new Size(131, 27);
            CourseNameTextBox.TabIndex = 15;
            // 
            // ShowSubjectsInCourselistBox
            // 
            ShowSubjectsInCourselistBox.FormattingEnabled = true;
            ShowSubjectsInCourselistBox.Location = new Point(23, 383);
            ShowSubjectsInCourselistBox.Name = "ShowSubjectsInCourselistBox";
            ShowSubjectsInCourselistBox.Size = new Size(248, 64);
            ShowSubjectsInCourselistBox.TabIndex = 16;
            // 
            // ViewStudentsInCourseButton
            // 
            ViewStudentsInCourseButton.Location = new Point(220, 420);
            ViewStudentsInCourseButton.Name = "ViewStudentsInCourseButton";
            ViewStudentsInCourseButton.Size = new Size(136, 27);
            ViewStudentsInCourseButton.TabIndex = 17;
            ViewStudentsInCourseButton.Text = "View";
            ViewStudentsInCourseButton.UseVisualStyleBackColor = true;
            ViewStudentsInCourseButton.Click += ViewStudentsInCourseButton_Click;
            // 
            // GetCoursesWithSubjectsbutton
            // 
            GetCoursesWithSubjectsbutton.Location = new Point(515, 233);
            GetCoursesWithSubjectsbutton.Name = "GetCoursesWithSubjectsbutton";
            GetCoursesWithSubjectsbutton.Size = new Size(200, 68);
            GetCoursesWithSubjectsbutton.TabIndex = 18;
            GetCoursesWithSubjectsbutton.Text = "Get course with subjects";
            GetCoursesWithSubjectsbutton.UseVisualStyleBackColor = true;
            GetCoursesWithSubjectsbutton.Click += button1_Click;
            // 
            // labelCourseName
            // 
            labelCourseName.AutoSize = true;
            labelCourseName.Location = new Point(488, 320);
            labelCourseName.Name = "labelCourseName";
            labelCourseName.Size = new Size(134, 20);
            labelCourseName.TabIndex = 19;
            labelCourseName.Text = "Enter course name:";
            // 
            // textBoxCourseName
            // 
            textBoxCourseName.Location = new Point(657, 317);
            textBoxCourseName.Name = "textBoxCourseName";
            textBoxCourseName.Size = new Size(131, 27);
            textBoxCourseName.TabIndex = 20;
            // 
            // ShowCoursesWithSubjectslistBox
            // 
            ShowCoursesWithSubjectslistBox.FormattingEnabled = true;
            ShowCoursesWithSubjectslistBox.Location = new Point(436, 350);
            ShowCoursesWithSubjectslistBox.Name = "ShowCoursesWithSubjectslistBox";
            ShowCoursesWithSubjectslistBox.Size = new Size(248, 64);
            ShowCoursesWithSubjectslistBox.TabIndex = 21;
            // 
            // ViewCoursesWithSubjectsbutton
            // 
            ViewCoursesWithSubjectsbutton.Location = new Point(640, 400);
            ViewCoursesWithSubjectsbutton.Name = "ViewCoursesWithSubjectsbutton";
            ViewCoursesWithSubjectsbutton.Size = new Size(136, 27);
            ViewCoursesWithSubjectsbutton.TabIndex = 22;
            ViewCoursesWithSubjectsbutton.Text = "View";
            ViewCoursesWithSubjectsbutton.UseVisualStyleBackColor = true;
            ViewCoursesWithSubjectsbutton.Click += ViewCoursesWithSubjectsbutton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(284, 12);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(145, 55);
            MenuButton.TabIndex = 23;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // InfoSubjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MenuButton);
            Controls.Add(ViewCoursesWithSubjectsbutton);
            Controls.Add(ShowCoursesWithSubjectslistBox);
            Controls.Add(textBoxCourseName);
            Controls.Add(labelCourseName);
            Controls.Add(GetCoursesWithSubjectsbutton);
            Controls.Add(ViewStudentsInCourseButton);
            Controls.Add(ShowSubjectsInCourselistBox);
            Controls.Add(CourseNameTextBox);
            Controls.Add(CourseNameLabel);
            Controls.Add(GetSubjectsInCourseButton);
            Controls.Add(ViewSubjectsByAcademyNameButton);
            Controls.Add(ShowSubjectsByAcademyNameListBox);
            Controls.Add(AcademyNameTextBox);
            Controls.Add(AcademyNamelabel);
            Controls.Add(GetSubjectsByAcademyNameButton);
            Controls.Add(ViewAllSubjectsListBox);
            Controls.Add(ViewAllSubjectsButton);
            Name = "InfoSubjectForm";
            Text = "InfoSubjectForm";
            Load += InfoSubjectForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ViewAllSubjectsButton;
        private ListBox ViewAllSubjectsListBox;
        private Button GetSubjectsByAcademyNameButton;
        private Label AcademyNamelabel;
        private TextBox AcademyNameTextBox;
        private ListBox ShowSubjectsByAcademyNameListBox;
        private Button ViewSubjectsByAcademyNameButton;
        private Button GetSubjectsInCourseButton;
        private Label CourseNameLabel;
        private TextBox CourseNameTextBox;
        private ListBox ShowSubjectsInCourselistBox;
        private Button ViewStudentsInCourseButton;
        private Button GetCoursesWithSubjectsbutton;
        private Label labelCourseName;
        private TextBox textBoxCourseName;
        private ListBox ShowCoursesWithSubjectslistBox;
        private Button ViewCoursesWithSubjectsbutton;
        private Button MenuButton;
    }
}