namespace AcademyForm
{
    partial class InfoTeacherForm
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
            ViewAllTeachersButton = new Button();
            ViewAllTeachersListBox = new ListBox();
            MenuButton = new Button();
            GetTeachersWithExperienceButton = new Button();
            MinYearslabel = new Label();
            MinYearsTextBox = new TextBox();
            ShowTeachersMinExListBox = new ListBox();
            ViewTeachersMinExButton = new Button();
            GetTeacherInAcademybutton = new Button();
            AcademyIdlabel = new Label();
            IdtextBox = new TextBox();
            ShowTeacherInAcademylistBox = new ListBox();
            ViewTeacherInAcademybutton = new Button();
            SuspendLayout();
            // 
            // ViewAllTeachersButton
            // 
            ViewAllTeachersButton.Location = new Point(34, 12);
            ViewAllTeachersButton.Name = "ViewAllTeachersButton";
            ViewAllTeachersButton.Size = new Size(159, 61);
            ViewAllTeachersButton.TabIndex = 2;
            ViewAllTeachersButton.Text = "View all teachers";
            ViewAllTeachersButton.UseVisualStyleBackColor = true;
            ViewAllTeachersButton.Click += ViewAllTeachersButton_Click;
            // 
            // ViewAllTeachersListBox
            // 
            ViewAllTeachersListBox.FormattingEnabled = true;
            ViewAllTeachersListBox.Location = new Point(24, 79);
            ViewAllTeachersListBox.Name = "ViewAllTeachersListBox";
            ViewAllTeachersListBox.Size = new Size(333, 124);
            ViewAllTeachersListBox.TabIndex = 6;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(632, 374);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(145, 55);
            MenuButton.TabIndex = 24;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // GetTeachersWithExperienceButton
            // 
            GetTeachersWithExperienceButton.Location = new Point(495, 12);
            GetTeachersWithExperienceButton.Name = "GetTeachersWithExperienceButton";
            GetTeachersWithExperienceButton.Size = new Size(246, 80);
            GetTeachersWithExperienceButton.TabIndex = 25;
            GetTeachersWithExperienceButton.Text = "Get teachers with min years of experience";
            GetTeachersWithExperienceButton.UseVisualStyleBackColor = true;
            GetTeachersWithExperienceButton.Click += GetTeachersWithExperienceButton_Click;
            // 
            // MinYearslabel
            // 
            MinYearslabel.AutoSize = true;
            MinYearslabel.Location = new Point(495, 114);
            MinYearslabel.Name = "MinYearslabel";
            MinYearslabel.Size = new Size(113, 20);
            MinYearslabel.TabIndex = 26;
            MinYearslabel.Text = "Enter min years:";
            // 
            // MinYearsTextBox
            // 
            MinYearsTextBox.Location = new Point(632, 107);
            MinYearsTextBox.Name = "MinYearsTextBox";
            MinYearsTextBox.Size = new Size(131, 27);
            MinYearsTextBox.TabIndex = 27;
            // 
            // ShowTeachersMinExListBox
            // 
            ShowTeachersMinExListBox.FormattingEnabled = true;
            ShowTeachersMinExListBox.Location = new Point(441, 160);
            ShowTeachersMinExListBox.Name = "ShowTeachersMinExListBox";
            ShowTeachersMinExListBox.Size = new Size(248, 64);
            ShowTeachersMinExListBox.TabIndex = 28;
            // 
            // ViewTeachersMinExButton
            // 
            ViewTeachersMinExButton.Location = new Point(652, 176);
            ViewTeachersMinExButton.Name = "ViewTeachersMinExButton";
            ViewTeachersMinExButton.Size = new Size(136, 27);
            ViewTeachersMinExButton.TabIndex = 29;
            ViewTeachersMinExButton.Text = "View";
            ViewTeachersMinExButton.UseVisualStyleBackColor = true;
            ViewTeachersMinExButton.Click += ViewTeachersMinExButton_Click;
            // 
            // GetTeacherInAcademybutton
            // 
            GetTeacherInAcademybutton.Location = new Point(34, 242);
            GetTeacherInAcademybutton.Name = "GetTeacherInAcademybutton";
            GetTeacherInAcademybutton.Size = new Size(246, 80);
            GetTeacherInAcademybutton.TabIndex = 30;
            GetTeacherInAcademybutton.Text = "Get teacher in academy by id";
            GetTeacherInAcademybutton.UseVisualStyleBackColor = true;
            GetTeacherInAcademybutton.Click += GetTeacherInAcademybutton_Click;
            // 
            // AcademyIdlabel
            // 
            AcademyIdlabel.AutoSize = true;
            AcademyIdlabel.Location = new Point(34, 338);
            AcademyIdlabel.Name = "AcademyIdlabel";
            AcademyIdlabel.Size = new Size(127, 20);
            AcademyIdlabel.TabIndex = 31;
            AcademyIdlabel.Text = "Enter academy id:";
            // 
            // IdtextBox
            // 
            IdtextBox.Location = new Point(183, 335);
            IdtextBox.Name = "IdtextBox";
            IdtextBox.Size = new Size(131, 27);
            IdtextBox.TabIndex = 32;
            // 
            // ShowTeacherInAcademylistBox
            // 
            ShowTeacherInAcademylistBox.FormattingEnabled = true;
            ShowTeacherInAcademylistBox.Location = new Point(32, 374);
            ShowTeacherInAcademylistBox.Name = "ShowTeacherInAcademylistBox";
            ShowTeacherInAcademylistBox.Size = new Size(248, 64);
            ShowTeacherInAcademylistBox.TabIndex = 33;
            // 
            // ViewTeacherInAcademybutton
            // 
            ViewTeacherInAcademybutton.Location = new Point(251, 411);
            ViewTeacherInAcademybutton.Name = "ViewTeacherInAcademybutton";
            ViewTeacherInAcademybutton.Size = new Size(136, 27);
            ViewTeacherInAcademybutton.TabIndex = 34;
            ViewTeacherInAcademybutton.Text = "View";
            ViewTeacherInAcademybutton.UseVisualStyleBackColor = true;
            ViewTeacherInAcademybutton.Click += ViewTeacherInAcademybutton_Click;
            // 
            // InfoTeacherForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ViewTeacherInAcademybutton);
            Controls.Add(ShowTeacherInAcademylistBox);
            Controls.Add(IdtextBox);
            Controls.Add(AcademyIdlabel);
            Controls.Add(GetTeacherInAcademybutton);
            Controls.Add(ViewTeachersMinExButton);
            Controls.Add(ShowTeachersMinExListBox);
            Controls.Add(MinYearsTextBox);
            Controls.Add(MinYearslabel);
            Controls.Add(GetTeachersWithExperienceButton);
            Controls.Add(MenuButton);
            Controls.Add(ViewAllTeachersListBox);
            Controls.Add(ViewAllTeachersButton);
            Name = "InfoTeacherForm";
            Text = "InfoTeacherForm";
            Load += InfoTeacherForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ViewAllTeachersButton;
        private ListBox ViewAllTeachersListBox;
        private Button MenuButton;
        private Button GetTeachersWithExperienceButton;
        private Label MinYearslabel;
        private TextBox MinYearsTextBox;
        private ListBox ShowTeachersMinExListBox;
        private Button ViewTeachersMinExButton;
        private Button GetTeacherInAcademybutton;
        private Label AcademyIdlabel;
        private TextBox IdtextBox;
        private ListBox ShowTeacherInAcademylistBox;
        private Button ViewTeacherInAcademybutton;
    }
}