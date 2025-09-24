using AcademyForm.Properties;

namespace AcademyForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            button1 = new Button();
            AddDate = new RadioButton();
            ShowInfo = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Resources.badge;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(134, 131);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Resources.music;
            pictureBox2.Location = new Point(653, 312);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(135, 126);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 28F);
            label1.Location = new Point(254, 51);
            label1.Name = "label1";
            label1.Size = new Size(354, 54);
            label1.TabIndex = 2;
            label1.Text = "Music Academy";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Lavender;
            button1.Font = new Font("Segoe UI", 16F);
            button1.ForeColor = Color.MediumSlateBlue;
            button1.ImageKey = "(none)";
            button1.Location = new Point(540, 208);
            button1.Name = "button1";
            button1.Size = new Size(181, 62);
            button1.TabIndex = 8;
            button1.Text = "Open";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AddDate
            // 
            AddDate.AutoSize = true;
            AddDate.BackColor = Color.MistyRose;
            AddDate.Font = new Font("Segoe UI", 17F);
            AddDate.ForeColor = Color.MediumSlateBlue;
            AddDate.Location = new Point(195, 181);
            AddDate.Name = "AddDate";
            AddDate.Size = new Size(156, 44);
            AddDate.TabIndex = 3;
            AddDate.TabStop = true;
            AddDate.Text = "Add data";
            AddDate.UseVisualStyleBackColor = false;
            AddDate.CheckedChanged += AddDate_CheckedChanged;
            // 
            // ShowInfo
            // 
            ShowInfo.AutoSize = true;
            ShowInfo.BackColor = Color.MistyRose;
            ShowInfo.Font = new Font("Microsoft Sans Serif", 16.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ShowInfo.ForeColor = Color.MediumSlateBlue;
            ShowInfo.Location = new Point(195, 291);
            ShowInfo.Name = "ShowInfo";
            ShowInfo.Size = new Size(299, 37);
            ShowInfo.TabIndex = 4;
            ShowInfo.TabStop = true;
            ShowInfo.Text = "Show all information";
            ShowInfo.UseVisualStyleBackColor = false;
            ShowInfo.CheckedChanged += ShowInfo_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumSlateBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(ShowInfo);
            Controls.Add(label1);
            Controls.Add(AddDate);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            ForeColor = SystemColors.GradientInactiveCaption;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "MainForm";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
        private Button button1;
        private RadioButton AddDate;
        private RadioButton ShowInfo;
    }
}
