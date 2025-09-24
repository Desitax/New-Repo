namespace AcademyForm
{
    partial class AddForm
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
            Menu = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(332, 46);
            label1.Name = "label1";
            label1.Size = new Size(255, 41);
            label1.TabIndex = 0;
            label1.Text = "Choose an option";
            // 
            // Menu
            // 
            Menu.Location = new Point(782, 449);
            Menu.Name = "Menu";
            Menu.Size = new Size(119, 52);
            Menu.TabIndex = 2;
            Menu.Text = "Back to menu";
            Menu.UseVisualStyleBackColor = true;
            Menu.Click += Menu_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSlateGray;
            button1.Font = new Font("Segoe UI", 12F);
            button1.ForeColor = Color.MintCream;
            button1.Location = new Point(130, 129);
            button1.Name = "button1";
            button1.Size = new Size(238, 68);
            button1.TabIndex = 3;
            button1.Text = "Academy";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSlateGray;
            button2.Font = new Font("Segoe UI", 12F);
            button2.ForeColor = Color.MintCream;
            button2.Location = new Point(585, 129);
            button2.Name = "button2";
            button2.Size = new Size(238, 68);
            button2.TabIndex = 4;
            button2.Text = "Course";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSlateGray;
            button3.Font = new Font("Segoe UI", 12F);
            button3.ForeColor = Color.MintCream;
            button3.Location = new Point(358, 233);
            button3.Name = "button3";
            button3.Size = new Size(238, 74);
            button3.TabIndex = 5;
            button3.Text = "Subject";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkSlateGray;
            button4.Font = new Font("Segoe UI", 12F);
            button4.ForeColor = Color.MintCream;
            button4.Location = new Point(130, 347);
            button4.Name = "button4";
            button4.Size = new Size(238, 68);
            button4.TabIndex = 6;
            button4.Text = "Student";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkSlateGray;
            button5.Font = new Font("Segoe UI", 12F);
            button5.ForeColor = Color.MintCream;
            button5.Location = new Point(585, 350);
            button5.Name = "button5";
            button5.Size = new Size(238, 65);
            button5.TabIndex = 7;
            button5.Text = "Teacher";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(900, 500);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Menu);
            Controls.Add(label1);
            Name = "AddForm";
            Text = "AddForm";
            Load += AddForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Menu;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}