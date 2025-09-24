namespace AcademyForm
{
    partial class InfoAcademyForm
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
            button1 = new Button();
            FindAcademyByNamebutton = new Button();
            button3 = new Button();
            ViewAcademiesListBox = new ListBox();
            Namelabel = new Label();
            NameTextBox = new TextBox();
            AcademyByNamelistBox = new ListBox();
            AcademyVitylabel = new Label();
            CityTextBox = new TextBox();
            AcademyCitylistBox = new ListBox();
            ViewAcademyByNamebutton = new Button();
            ViewAcademyByCitybutton = new Button();
            MenuButton = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(28, 28);
            button1.Name = "button1";
            button1.Size = new Size(189, 65);
            button1.TabIndex = 0;
            button1.Text = "View all academies";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FindAcademyByNamebutton
            // 
            FindAcademyByNamebutton.Location = new Point(459, 28);
            FindAcademyByNamebutton.Name = "FindAcademyByNamebutton";
            FindAcademyByNamebutton.Size = new Size(209, 61);
            FindAcademyByNamebutton.TabIndex = 1;
            FindAcademyByNamebutton.Text = "Find academy by name";
            FindAcademyByNamebutton.UseVisualStyleBackColor = true;
            FindAcademyByNamebutton.Click += FindAcademyByNamebutton_Click;
            // 
            // button3
            // 
            button3.Location = new Point(381, 239);
            button3.Name = "button3";
            button3.Size = new Size(198, 70);
            button3.TabIndex = 2;
            button3.Text = "Find academy by city";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // ViewAcademiesListBox
            // 
            ViewAcademiesListBox.FormattingEnabled = true;
            ViewAcademiesListBox.Location = new Point(28, 119);
            ViewAcademiesListBox.Name = "ViewAcademiesListBox";
            ViewAcademiesListBox.Size = new Size(333, 124);
            ViewAcademiesListBox.TabIndex = 3;
            // 
            // Namelabel
            // 
            Namelabel.AutoSize = true;
            Namelabel.Location = new Point(459, 104);
            Namelabel.Name = "Namelabel";
            Namelabel.Size = new Size(151, 20);
            Namelabel.TabIndex = 4;
            Namelabel.Text = "Enter academy name:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(634, 101);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(131, 27);
            NameTextBox.TabIndex = 5;
            // 
            // AcademyByNamelistBox
            // 
            AcademyByNamelistBox.FormattingEnabled = true;
            AcademyByNamelistBox.Location = new Point(381, 156);
            AcademyByNamelistBox.Name = "AcademyByNamelistBox";
            AcademyByNamelistBox.Size = new Size(248, 64);
            AcademyByNamelistBox.TabIndex = 6;
            // 
            // AcademyVitylabel
            // 
            AcademyVitylabel.AutoSize = true;
            AcademyVitylabel.Location = new Point(474, 331);
            AcademyVitylabel.Name = "AcademyVitylabel";
            AcademyVitylabel.Size = new Size(137, 20);
            AcademyVitylabel.TabIndex = 7;
            AcademyVitylabel.Text = "Enter academy city:";
            // 
            // CityTextBox
            // 
            CityTextBox.Location = new Point(634, 331);
            CityTextBox.Name = "CityTextBox";
            CityTextBox.Size = new Size(131, 27);
            CityTextBox.TabIndex = 8;
            // 
            // AcademyCitylistBox
            // 
            AcademyCitylistBox.FormattingEnabled = true;
            AcademyCitylistBox.Location = new Point(506, 374);
            AcademyCitylistBox.Name = "AcademyCitylistBox";
            AcademyCitylistBox.Size = new Size(248, 64);
            AcademyCitylistBox.TabIndex = 9;
            // 
            // ViewAcademyByNamebutton
            // 
            ViewAcademyByNamebutton.Location = new Point(652, 175);
            ViewAcademyByNamebutton.Name = "ViewAcademyByNamebutton";
            ViewAcademyByNamebutton.Size = new Size(136, 27);
            ViewAcademyByNamebutton.TabIndex = 10;
            ViewAcademyByNamebutton.Text = "View";
            ViewAcademyByNamebutton.UseVisualStyleBackColor = true;
            ViewAcademyByNamebutton.Click += ViewAcademyByNamebutton_Click_1;
            // 
            // ViewAcademyByCitybutton
            // 
            ViewAcademyByCitybutton.Location = new Point(596, 237);
            ViewAcademyByCitybutton.Name = "ViewAcademyByCitybutton";
            ViewAcademyByCitybutton.Size = new Size(192, 74);
            ViewAcademyByCitybutton.TabIndex = 11;
            ViewAcademyByCitybutton.Text = "View";
            ViewAcademyByCitybutton.UseVisualStyleBackColor = true;
            ViewAcademyByCitybutton.Click += ViewAcademyByCitybutton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(110, 344);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(193, 61);
            MenuButton.TabIndex = 12;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // InfoAcademyForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MenuButton);
            Controls.Add(ViewAcademyByCitybutton);
            Controls.Add(ViewAcademyByNamebutton);
            Controls.Add(AcademyCitylistBox);
            Controls.Add(CityTextBox);
            Controls.Add(AcademyVitylabel);
            Controls.Add(AcademyByNamelistBox);
            Controls.Add(NameTextBox);
            Controls.Add(Namelabel);
            Controls.Add(ViewAcademiesListBox);
            Controls.Add(button3);
            Controls.Add(FindAcademyByNamebutton);
            Controls.Add(button1);
            Name = "InfoAcademyForm";
            Text = "InfoAcademyForm";
            Load += InfoAcademyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button FindAcademyByNamebutton;
        private Button button3;
        private ListBox ViewAcademiesListBox;
        private Label Namelabel;
        private TextBox NameTextBox;
        private ListBox AcademyByNamelistBox;
        private Label AcademyVitylabel;
        private TextBox CityTextBox;
        private ListBox AcademyCitylistBox;
        private Button ViewAcademyByNamebutton;
        private Button ViewAcademyByCitybutton;
        private Button MenuButton;
    }
}