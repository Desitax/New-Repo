namespace AcademyForm
{
    partial class StudentForm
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
            StudentNameLabel = new Label();
            NameTextBox = new TextBox();
            SurnameTextBox = new TextBox();
            SurnameLabel = new Label();
            AgeLabel = new Label();
            AgeTextBox = new TextBox();
            CityTextBox = new TextBox();
            CityLabel = new Label();
            DateLabel = new Label();
            IdLabel = new Label();
            IdTextBox = new TextBox();
            Addbutton = new Button();
            MenuButton = new Button();
            ExitButton = new Button();
            StudentDateTimePicker = new DateTimePicker();
            SuspendLayout();
            // 
            // StudentNameLabel
            // 
            StudentNameLabel.AutoSize = true;
            StudentNameLabel.Location = new Point(32, 53);
            StudentNameLabel.Name = "StudentNameLabel";
            StudentNameLabel.Size = new Size(140, 20);
            StudentNameLabel.TabIndex = 0;
            StudentNameLabel.Text = "Enter student name:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(210, 46);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(145, 27);
            NameTextBox.TabIndex = 1;
            // 
            // SurnameTextBox
            // 
            SurnameTextBox.Location = new Point(221, 101);
            SurnameTextBox.Name = "SurnameTextBox";
            SurnameTextBox.Size = new Size(140, 27);
            SurnameTextBox.TabIndex = 2;
            // 
            // SurnameLabel
            // 
            SurnameLabel.AutoSize = true;
            SurnameLabel.Location = new Point(40, 103);
            SurnameLabel.Name = "SurnameLabel";
            SurnameLabel.Size = new Size(159, 20);
            SurnameLabel.TabIndex = 3;
            SurnameLabel.Text = "Enter student surname:";
            // 
            // AgeLabel
            // 
            AgeLabel.AutoSize = true;
            AgeLabel.Location = new Point(42, 154);
            AgeLabel.Name = "AgeLabel";
            AgeLabel.Size = new Size(128, 20);
            AgeLabel.TabIndex = 4;
            AgeLabel.Text = "Enter student age:";
            // 
            // AgeTextBox
            // 
            AgeTextBox.Location = new Point(221, 154);
            AgeTextBox.Name = "AgeTextBox";
            AgeTextBox.Size = new Size(140, 27);
            AgeTextBox.TabIndex = 5;
            // 
            // CityTextBox
            // 
            CityTextBox.Location = new Point(225, 212);
            CityTextBox.Name = "CityTextBox";
            CityTextBox.Size = new Size(165, 27);
            CityTextBox.TabIndex = 6;
            // 
            // CityLabel
            // 
            CityLabel.AutoSize = true;
            CityLabel.Location = new Point(37, 208);
            CityLabel.Name = "CityLabel";
            CityLabel.Size = new Size(126, 20);
            CityLabel.TabIndex = 7;
            CityLabel.Text = "Enter student city:";
            // 
            // DateLabel
            // 
            DateLabel.AutoSize = true;
            DateLabel.Location = new Point(32, 260);
            DateLabel.Name = "DateLabel";
            DateLabel.Size = new Size(186, 20);
            DateLabel.TabIndex = 8;
            DateLabel.Text = "Enter student date of birth:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(46, 317);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(127, 20);
            IdLabel.TabIndex = 10;
            IdLabel.Text = "Enter academy id:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(221, 314);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(162, 27);
            IdTextBox.TabIndex = 11;
            // 
            // Addbutton
            // 
            Addbutton.Location = new Point(466, 135);
            Addbutton.Name = "Addbutton";
            Addbutton.Size = new Size(151, 59);
            Addbutton.TabIndex = 12;
            Addbutton.Text = "Add";
            Addbutton.UseVisualStyleBackColor = true;
            Addbutton.Click += Addbutton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(598, 308);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(172, 61);
            MenuButton.TabIndex = 13;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(589, 380);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(199, 58);
            ExitButton.TabIndex = 14;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += button2_Click;
            // 
            // StudentDateTimePicker
            // 
            StudentDateTimePicker.Location = new Point(235, 260);
            StudentDateTimePicker.Name = "StudentDateTimePicker";
            StudentDateTimePicker.Size = new Size(208, 27);
            StudentDateTimePicker.TabIndex = 15;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(StudentDateTimePicker);
            Controls.Add(ExitButton);
            Controls.Add(MenuButton);
            Controls.Add(Addbutton);
            Controls.Add(IdTextBox);
            Controls.Add(IdLabel);
            Controls.Add(DateLabel);
            Controls.Add(CityLabel);
            Controls.Add(CityTextBox);
            Controls.Add(AgeTextBox);
            Controls.Add(AgeLabel);
            Controls.Add(SurnameLabel);
            Controls.Add(SurnameTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(StudentNameLabel);
            Name = "StudentForm";
            Text = "StudentForm";
            Load += StudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label StudentNameLabel;
        private TextBox NameTextBox;
        private TextBox SurnameTextBox;
        private Label SurnameLabel;
        private Label AgeLabel;
        private TextBox AgeTextBox;
        private TextBox CityTextBox;
        private Label CityLabel;
        private Label DateLabel;
        private Label IdLabel;
        private TextBox IdTextBox;
        private Button Addbutton;
        private Button MenuButton;
        private Button ExitButton;
        private DateTimePicker StudentDateTimePicker;
    }
}