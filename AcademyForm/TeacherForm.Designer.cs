namespace AcademyForm
{
    partial class TeacherForm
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
            NameTextBox = new TextBox();
            label2 = new Label();
            SurnameTextBox = new TextBox();
            label3 = new Label();
            AgeTextBox = new TextBox();
            label4 = new Label();
            CityTextBox = new TextBox();
            label5 = new Label();
            PhoneTextBox = new TextBox();
            label6 = new Label();
            YearsTextBox = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            AcademyIdTextBox = new TextBox();
            CourseIdTextBox = new TextBox();
            Addbutton = new Button();
            MenuButton = new Button();
            ExitButton = new Button();
            DatePick = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 35);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter teacher name:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(232, 28);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(145, 27);
            NameTextBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 79);
            label2.Name = "label2";
            label2.Size = new Size(159, 20);
            label2.TabIndex = 3;
            label2.Text = "Enter teacher surname:";
            // 
            // SurnameTextBox
            // 
            SurnameTextBox.Location = new Point(237, 79);
            SurnameTextBox.Name = "SurnameTextBox";
            SurnameTextBox.Size = new Size(140, 27);
            SurnameTextBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 126);
            label3.Name = "label3";
            label3.Size = new Size(128, 20);
            label3.TabIndex = 5;
            label3.Text = "Enter teacher age:";
            // 
            // AgeTextBox
            // 
            AgeTextBox.Location = new Point(222, 126);
            AgeTextBox.Name = "AgeTextBox";
            AgeTextBox.Size = new Size(140, 27);
            AgeTextBox.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 174);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 7;
            label4.Text = "Enter teacher city:";
            // 
            // CityTextBox
            // 
            CityTextBox.Location = new Point(197, 171);
            CityTextBox.Name = "CityTextBox";
            CityTextBox.Size = new Size(165, 27);
            CityTextBox.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 212);
            label5.Name = "label5";
            label5.Size = new Size(200, 20);
            label5.TabIndex = 9;
            label5.Text = "Enter teacher phone number:";
            // 
            // PhoneTextBox
            // 
            PhoneTextBox.Location = new Point(282, 208);
            PhoneTextBox.Name = "PhoneTextBox";
            PhoneTextBox.Size = new Size(165, 27);
            PhoneTextBox.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 253);
            label6.Name = "label6";
            label6.Size = new Size(186, 20);
            label6.TabIndex = 11;
            label6.Text = "Enter teacher date of birth:";
            // 
            // YearsTextBox
            // 
            YearsTextBox.Location = new Point(270, 302);
            YearsTextBox.Name = "YearsTextBox";
            YearsTextBox.Size = new Size(143, 27);
            YearsTextBox.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 305);
            label7.Name = "label7";
            label7.Size = new Size(209, 20);
            label7.TabIndex = 14;
            label7.Text = "Enter teaher years of teaching:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 348);
            label8.Name = "label8";
            label8.Size = new Size(127, 20);
            label8.TabIndex = 15;
            label8.Text = "Enter academy id:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(60, 396);
            label9.Name = "label9";
            label9.Size = new Size(110, 20);
            label9.TabIndex = 16;
            label9.Text = "Enter course id:";
            // 
            // AcademyIdTextBox
            // 
            AcademyIdTextBox.Location = new Point(262, 348);
            AcademyIdTextBox.Name = "AcademyIdTextBox";
            AcademyIdTextBox.Size = new Size(115, 27);
            AcademyIdTextBox.TabIndex = 17;
            // 
            // CourseIdTextBox
            // 
            CourseIdTextBox.Location = new Point(247, 396);
            CourseIdTextBox.Name = "CourseIdTextBox";
            CourseIdTextBox.Size = new Size(115, 27);
            CourseIdTextBox.TabIndex = 18;
            // 
            // Addbutton
            // 
            Addbutton.Location = new Point(506, 79);
            Addbutton.Name = "Addbutton";
            Addbutton.Size = new Size(169, 88);
            Addbutton.TabIndex = 19;
            Addbutton.Text = "Add";
            Addbutton.UseVisualStyleBackColor = true;
            Addbutton.Click += Addbutton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(579, 339);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(203, 29);
            MenuButton.TabIndex = 20;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(598, 396);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(184, 31);
            ExitButton.TabIndex = 21;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // DatePick
            // 
            DatePick.Location = new Point(262, 253);
            DatePick.Name = "DatePick";
            DatePick.Size = new Size(226, 27);
            DatePick.TabIndex = 22;
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DatePick);
            Controls.Add(ExitButton);
            Controls.Add(MenuButton);
            Controls.Add(Addbutton);
            Controls.Add(CourseIdTextBox);
            Controls.Add(AcademyIdTextBox);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(YearsTextBox);
            Controls.Add(label6);
            Controls.Add(PhoneTextBox);
            Controls.Add(label5);
            Controls.Add(CityTextBox);
            Controls.Add(label4);
            Controls.Add(AgeTextBox);
            Controls.Add(label3);
            Controls.Add(SurnameTextBox);
            Controls.Add(label2);
            Controls.Add(NameTextBox);
            Controls.Add(label1);
            Name = "TeacherForm";
            Text = "TeacherForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox NameTextBox;
        private Label label2;
        private TextBox SurnameTextBox;
        private Label label3;
        private TextBox AgeTextBox;
        private Label label4;
        private TextBox CityTextBox;
        private Label label5;
        private TextBox PhoneTextBox;
        private Label label6;
        private TextBox YearsTextBox;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox AcademyIdTextBox;
        private TextBox CourseIdTextBox;
        private Button Addbutton;
        private Button MenuButton;
        private Button ExitButton;
        private DateTimePicker DatePick;
    }
}