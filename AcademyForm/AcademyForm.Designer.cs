namespace AcademyForm
{
    partial class AcademyForm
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
            AcademyNamelabel = new Label();
            AcademyNametextBox = new TextBox();
            AcademyCitytextBox = new TextBox();
            AcademyCityLabel = new Label();
            AcademyYearLabel = new Label();
            YeartextBox = new TextBox();
            AcademyAdd = new Button();
            label1 = new Label();
            ExitButton = new Button();
            MenuButton = new Button();
            SuspendLayout();
            // 
            // AcademyNamelabel
            // 
            AcademyNamelabel.AutoSize = true;
            AcademyNamelabel.Location = new Point(18, 53);
            AcademyNamelabel.Name = "AcademyNamelabel";
            AcademyNamelabel.Size = new Size(151, 20);
            AcademyNamelabel.TabIndex = 0;
            AcademyNamelabel.Text = "Enter academy name:";
            AcademyNamelabel.Click += label1_Click;
            // 
            // AcademyNametextBox
            // 
            AcademyNametextBox.Location = new Point(189, 46);
            AcademyNametextBox.Name = "AcademyNametextBox";
            AcademyNametextBox.Size = new Size(161, 27);
            AcademyNametextBox.TabIndex = 1;
            // 
            // AcademyCitytextBox
            // 
            AcademyCitytextBox.Location = new Point(173, 100);
            AcademyCitytextBox.Name = "AcademyCitytextBox";
            AcademyCitytextBox.Size = new Size(161, 27);
            AcademyCitytextBox.TabIndex = 2;
            AcademyCitytextBox.TextChanged += textBox1_TextChanged;
            // 
            // AcademyCityLabel
            // 
            AcademyCityLabel.AutoSize = true;
            AcademyCityLabel.Location = new Point(18, 103);
            AcademyCityLabel.Name = "AcademyCityLabel";
            AcademyCityLabel.Size = new Size(131, 20);
            AcademyCityLabel.TabIndex = 3;
            AcademyCityLabel.Text = "Add academy city:";
            // 
            // AcademyYearLabel
            // 
            AcademyYearLabel.AutoSize = true;
            AcademyYearLabel.Location = new Point(18, 156);
            AcademyYearLabel.Name = "AcademyYearLabel";
            AcademyYearLabel.Size = new Size(215, 20);
            AcademyYearLabel.TabIndex = 4;
            AcademyYearLabel.Text = "Add academy year established:";
            // 
            // YeartextBox
            // 
            YeartextBox.Location = new Point(249, 149);
            YeartextBox.Name = "YeartextBox";
            YeartextBox.Size = new Size(126, 27);
            YeartextBox.TabIndex = 5;
            // 
            // AcademyAdd
            // 
            AcademyAdd.Location = new Point(63, 244);
            AcademyAdd.Name = "AcademyAdd";
            AcademyAdd.Size = new Size(218, 75);
            AcademyAdd.TabIndex = 6;
            AcademyAdd.Text = "Add";
            AcademyAdd.UseVisualStyleBackColor = true;
            AcademyAdd.Click += AcademyAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(112, 20);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 7;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(593, 381);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(195, 57);
            ExitButton.TabIndex = 8;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // MenuButton
            // 
            MenuButton.Location = new Point(593, 314);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(193, 61);
            MenuButton.TabIndex = 9;
            MenuButton.Text = "Back to menu";
            MenuButton.UseVisualStyleBackColor = true;
            MenuButton.Click += MenuButton_Click;
            // 
            // AcademyForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MenuButton);
            Controls.Add(ExitButton);
            Controls.Add(label1);
            Controls.Add(AcademyAdd);
            Controls.Add(YeartextBox);
            Controls.Add(AcademyYearLabel);
            Controls.Add(AcademyCityLabel);
            Controls.Add(AcademyCitytextBox);
            Controls.Add(AcademyNametextBox);
            Controls.Add(AcademyNamelabel);
            Name = "AcademyForm";
            Text = "Academy";
            Load += AcademyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label AcademyNamelabel;
        private TextBox AcademyNametextBox;
        private TextBox AcademyCitytextBox;
        private Label AcademyCityLabel;
        private Label AcademyYearLabel;
        private TextBox YeartextBox;
        private Button AcademyAdd;
        private Label label1;
        private Button ExitButton;
        private Button MenuButton;
    }
}