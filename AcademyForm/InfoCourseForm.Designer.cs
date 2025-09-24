namespace AcademyForm
{
    partial class InfoCourseForm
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
            ViewCoursesButton = new Button();
            CoursesByAcademyButton = new Button();
            AverageGradeButton = new Button();
            MinStudentsButton = new Button();
            AverageLabel = new Label();
            AcademyNameLabel = new Label();
            MinCountLabel = new Label();
            ViewMinCountTextBox = new TextBox();
            CourseNameTextBox = new TextBox();
            AcademyNameTextbox = new TextBox();
            ViewAverageGradeButton = new Button();
            ViewCoursesByMinGradeButton = new Button();
            ViewCoursesByAcademyButton = new Button();
            ViewCoursesListBox = new ListBox();
            ViewCoursesByAcademyListBox = new ListBox();
            ViewAverageGradeListBox = new ListBox();
            ViewMinStudentslistBox = new ListBox();
            MenuButton = new Button();
            SuspendLayout();
            // 
            // ViewCoursesButton
            // 
            ViewCoursesButton.Location = new Point(23, 16);
            ViewCoursesButton.Margin = new Padding(2);
            ViewCoursesButton.Name = "ViewCoursesButton";
            ViewCoursesButton.Size = new Size(198, 84);
            ViewCoursesButton.TabIndex = 0;
            ViewCoursesButton.Text = "View all courses";
            ViewCoursesButton.UseVisualStyleBackColor = true;
            ViewCoursesButton.Click += ViewCoursesButton_Click;
            // 
            // CoursesByAcademyButton
            // 
            CoursesByAcademyButton.Location = new Point(344, 22);
            CoursesByAcademyButton.Margin = new Padding(2);
            CoursesByAcademyButton.Name = "CoursesByAcademyButton";
            CoursesByAcademyButton.Size = new Size(199, 71);
            CoursesByAcademyButton.TabIndex = 1;
            CoursesByAcademyButton.Text = "Get courses by academy";
            CoursesByAcademyButton.UseVisualStyleBackColor = true;
            CoursesByAcademyButton.Click += CoursesByAcademyButton_Click;
            // 
            // AverageGradeButton
            // 
            AverageGradeButton.Location = new Point(23, 198);
            AverageGradeButton.Margin = new Padding(2);
            AverageGradeButton.Name = "AverageGradeButton";
            AverageGradeButton.Size = new Size(199, 71);
            AverageGradeButton.TabIndex = 2;
            AverageGradeButton.Text = "Get average grade by course name";
            AverageGradeButton.UseVisualStyleBackColor = true;
            AverageGradeButton.Click += AverageGradeButton_Click;
            // 
            // MinStudentsButton
            // 
            MinStudentsButton.Location = new Point(422, 198);
            MinStudentsButton.Margin = new Padding(2);
            MinStudentsButton.Name = "MinStudentsButton";
            MinStudentsButton.Size = new Size(199, 71);
            MinStudentsButton.TabIndex = 3;
            MinStudentsButton.Text = "Get courses by min student count";
            MinStudentsButton.UseVisualStyleBackColor = true;
            MinStudentsButton.Click += MinStudentsButton_Click;
            // 
            // AverageLabel
            // 
            AverageLabel.AutoSize = true;
            AverageLabel.Location = new Point(23, 294);
            AverageLabel.Name = "AverageLabel";
            AverageLabel.Size = new Size(134, 20);
            AverageLabel.TabIndex = 5;
            AverageLabel.Text = "Enter course name:";
            // 
            // AcademyNameLabel
            // 
            AcademyNameLabel.AutoSize = true;
            AcademyNameLabel.Location = new Point(344, 109);
            AcademyNameLabel.Name = "AcademyNameLabel";
            AcademyNameLabel.Size = new Size(151, 20);
            AcademyNameLabel.TabIndex = 6;
            AcademyNameLabel.Text = "Enter academy name:";
            // 
            // MinCountLabel
            // 
            MinCountLabel.AutoSize = true;
            MinCountLabel.Location = new Point(360, 296);
            MinCountLabel.Name = "MinCountLabel";
            MinCountLabel.Size = new Size(175, 20);
            MinCountLabel.TabIndex = 7;
            MinCountLabel.Text = "Enter min students count:";
            // 
            // ViewMinCountTextBox
            // 
            ViewMinCountTextBox.Location = new Point(538, 296);
            ViewMinCountTextBox.Name = "ViewMinCountTextBox";
            ViewMinCountTextBox.Size = new Size(131, 27);
            ViewMinCountTextBox.TabIndex = 8;
            // 
            // CourseNameTextBox
            // 
            CourseNameTextBox.Location = new Point(178, 294);
            CourseNameTextBox.Name = "CourseNameTextBox";
            CourseNameTextBox.Size = new Size(131, 27);
            CourseNameTextBox.TabIndex = 9;
            // 
            // AcademyNameTextbox
            // 
            AcademyNameTextbox.Location = new Point(515, 106);
            AcademyNameTextbox.Name = "AcademyNameTextbox";
            AcademyNameTextbox.Size = new Size(131, 27);
            AcademyNameTextbox.TabIndex = 10;
            // 
            // ViewAverageGradeButton
            // 
            ViewAverageGradeButton.Location = new Point(172, 242);
            ViewAverageGradeButton.Name = "ViewAverageGradeButton";
            ViewAverageGradeButton.Size = new Size(136, 27);
            ViewAverageGradeButton.TabIndex = 11;
            ViewAverageGradeButton.Text = "View";
            ViewAverageGradeButton.UseVisualStyleBackColor = true;
            ViewAverageGradeButton.Click += ViewAverageGradeButton_Click;
            // 
            // ViewCoursesByMinGradeButton
            // 
            ViewCoursesByMinGradeButton.Location = new Point(538, 352);
            ViewCoursesByMinGradeButton.Name = "ViewCoursesByMinGradeButton";
            ViewCoursesByMinGradeButton.Size = new Size(136, 27);
            ViewCoursesByMinGradeButton.TabIndex = 12;
            ViewCoursesByMinGradeButton.Text = "View";
            ViewCoursesByMinGradeButton.UseVisualStyleBackColor = true;
            ViewCoursesByMinGradeButton.Click += ViewCoursesByMinGradeButton_Click;
            // 
            // ViewCoursesByAcademyButton
            // 
            ViewCoursesByAcademyButton.Location = new Point(538, 44);
            ViewCoursesByAcademyButton.Name = "ViewCoursesByAcademyButton";
            ViewCoursesByAcademyButton.Size = new Size(136, 27);
            ViewCoursesByAcademyButton.TabIndex = 13;
            ViewCoursesByAcademyButton.Text = "View";
            ViewCoursesByAcademyButton.UseVisualStyleBackColor = true;
            ViewCoursesByAcademyButton.Click += ViewCoursesByAcademyButton_Click;
            // 
            // ViewCoursesListBox
            // 
            ViewCoursesListBox.FormattingEnabled = true;
            ViewCoursesListBox.Location = new Point(37, 106);
            ViewCoursesListBox.Name = "ViewCoursesListBox";
            ViewCoursesListBox.Size = new Size(210, 64);
            ViewCoursesListBox.TabIndex = 14;
            ViewCoursesListBox.SelectedIndexChanged += ViewCoursesListBox_SelectedIndexChanged;
            // 
            // ViewCoursesByAcademyListBox
            // 
            ViewCoursesByAcademyListBox.FormattingEnabled = true;
            ViewCoursesByAcademyListBox.Location = new Point(299, 132);
            ViewCoursesByAcademyListBox.Name = "ViewCoursesByAcademyListBox";
            ViewCoursesByAcademyListBox.Size = new Size(209, 64);
            ViewCoursesByAcademyListBox.TabIndex = 15;
            ViewCoursesByAcademyListBox.SelectedIndexChanged += ViewCoursesByAcademyListBox_SelectedIndexChanged;
            // 
            // ViewAverageGradeListBox
            // 
            ViewAverageGradeListBox.FormattingEnabled = true;
            ViewAverageGradeListBox.Location = new Point(23, 325);
            ViewAverageGradeListBox.Name = "ViewAverageGradeListBox";
            ViewAverageGradeListBox.Size = new Size(256, 64);
            ViewAverageGradeListBox.TabIndex = 16;
            // 
            // ViewMinStudentslistBox
            // 
            ViewMinStudentslistBox.FormattingEnabled = true;
            ViewMinStudentslistBox.Location = new Point(307, 325);
            ViewMinStudentslistBox.Name = "ViewMinStudentslistBox";
            ViewMinStudentslistBox.Size = new Size(225, 64);
            ViewMinStudentslistBox.TabIndex = 17;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(214, 12);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(145, 55);
            MenuButton.TabIndex = 18;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // InfoCourseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 512);
            Controls.Add(MenuButton);
            Controls.Add(ViewMinStudentslistBox);
            Controls.Add(ViewAverageGradeListBox);
            Controls.Add(ViewCoursesByAcademyListBox);
            Controls.Add(ViewCoursesListBox);
            Controls.Add(ViewCoursesByAcademyButton);
            Controls.Add(ViewCoursesByMinGradeButton);
            Controls.Add(ViewAverageGradeButton);
            Controls.Add(AcademyNameTextbox);
            Controls.Add(CourseNameTextBox);
            Controls.Add(ViewMinCountTextBox);
            Controls.Add(MinCountLabel);
            Controls.Add(AcademyNameLabel);
            Controls.Add(AverageLabel);
            Controls.Add(MinStudentsButton);
            Controls.Add(AverageGradeButton);
            Controls.Add(CoursesByAcademyButton);
            Controls.Add(ViewCoursesButton);
            Margin = new Padding(2);
            Name = "InfoCourseForm";
            Text = "InfoCourseForm";
            Load += InfoCourseForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ViewCoursesButton;
        private Button CoursesByAcademyButton;
        private Button AverageGradeButton;
        private Button MinStudentsButton;
        private Label AverageLabel;
        private Label AcademyNameLabel;
        private Label MinCountLabel;
        private TextBox ViewMinCountTextBox;
        private TextBox CourseNameTextBox;
        private TextBox AcademyNameTextbox;
        private Button ViewAverageGradeButton;
        private Button ViewCoursesByMinGradeButton;
        private Button ViewCoursesByAcademyButton;
        private ListBox ViewCoursesListBox;
        private ListBox ViewCoursesByAcademyListBox;
        private ListBox ViewAverageGradeListBox;
        private ListBox ViewMinStudentslistBox;
        private Button MenuButton;
    }
}