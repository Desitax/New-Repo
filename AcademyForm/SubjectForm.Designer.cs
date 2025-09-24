namespace AcademyForm
{
    partial class SubjectForm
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
            NameLabel = new Label();
            NameTextBox = new TextBox();
            PriceTextBox = new TextBox();
            PriceLabel = new Label();
            label1 = new Label();
            DurationTextBox = new TextBox();
            AddButton = new Button();
            MenuButton = new Button();
            ExitButton = new Button();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(26, 46);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(138, 20);
            NameLabel.TabIndex = 0;
            NameLabel.Text = "Enter subject name:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(197, 43);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(159, 27);
            NameTextBox.TabIndex = 1;
            // 
            // PriceTextBox
            // 
            PriceTextBox.Location = new Point(195, 104);
            PriceTextBox.Name = "PriceTextBox";
            PriceTextBox.Size = new Size(161, 27);
            PriceTextBox.TabIndex = 2;
            // 
            // PriceLabel
            // 
            PriceLabel.AutoSize = true;
            PriceLabel.Location = new Point(34, 104);
            PriceLabel.Name = "PriceLabel";
            PriceLabel.Size = new Size(134, 20);
            PriceLabel.TabIndex = 3;
            PriceLabel.Text = "Enter subject price:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 159);
            label1.Name = "label1";
            label1.Size = new Size(157, 20);
            label1.TabIndex = 4;
            label1.Text = "Enter subject duration:";
            // 
            // DurationTextBox
            // 
            DurationTextBox.Location = new Point(222, 160);
            DurationTextBox.Name = "DurationTextBox";
            DurationTextBox.Size = new Size(179, 27);
            DurationTextBox.TabIndex = 5;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(129, 266);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(227, 64);
            AddButton.TabIndex = 6;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(568, 314);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(202, 58);
            MenuButton.TabIndex = 7;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(563, 383);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(207, 55);
            ExitButton.TabIndex = 8;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // SubjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExitButton);
            Controls.Add(MenuButton);
            Controls.Add(AddButton);
            Controls.Add(DurationTextBox);
            Controls.Add(label1);
            Controls.Add(PriceLabel);
            Controls.Add(PriceTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(NameLabel);
            Name = "SubjectForm";
            Text = "SubjectForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NameLabel;
        private TextBox NameTextBox;
        private TextBox PriceTextBox;
        private Label PriceLabel;
        private Label label1;
        private TextBox DurationTextBox;
        private Button AddButton;
        private Button MenuButton;
        private Button ExitButton;
    }
}