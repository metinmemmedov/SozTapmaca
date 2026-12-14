namespace SozTapmaca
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button1 = new Button();
            maskedTextBox1 = new MaskedTextBox();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Viner Hand ITC", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(216, 0);
            label1.Name = "label1";
            label1.Size = new Size(145, 57);
            label1.TabIndex = 0;
            label1.Text = "SözTap";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(104, 96);
            label2.Name = "label2";
            label2.Size = new Size(64, 86);
            label2.TabIndex = 1;
            label2.Text = "_";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(184, 96);
            label3.Name = "label3";
            label3.Size = new Size(64, 86);
            label3.TabIndex = 2;
            label3.Text = "_";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(264, 96);
            label4.Name = "label4";
            label4.Size = new Size(64, 86);
            label4.TabIndex = 3;
            label4.Text = "_";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(344, 96);
            label5.Name = "label5";
            label5.Size = new Size(64, 86);
            label5.TabIndex = 4;
            label5.Text = "_";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(424, 96);
            label6.Name = "label6";
            label6.Size = new Size(64, 86);
            label6.TabIndex = 5;
            label6.Text = "_";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(96, 200);
            label7.Name = "label7";
            label7.Size = new Size(107, 45);
            label7.TabIndex = 6;
            label7.Text = "Can: 5";
            label7.Click += label7_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.RosyBrown;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(472, 296);
            button1.Name = "button1";
            button1.Size = new Size(112, 48);
            button1.TabIndex = 7;
            button1.Text = "Yeni Söz";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            maskedTextBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            maskedTextBox1.Location = new Point(264, 256);
            maskedTextBox1.Mask = "a";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(48, 33);
            maskedTextBox1.TabIndex = 8;
            maskedTextBox1.KeyDown += maskedTextBox1_KeyDown;
            maskedTextBox1.KeyPress += maskedTextBox1_KeyPress_1;
            // 
            // button2
            // 
            button2.BackColor = Color.Coral;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(232, 296);
            button2.Name = "button2";
            button2.Size = new Size(112, 48);
            button2.TabIndex = 9;
            button2.Text = "Yoxla";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 361);
            Controls.Add(button2);
            Controls.Add(maskedTextBox1);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Söz Tapmaca";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;
        private MaskedTextBox maskedTextBox1;
        private Button button2;
    }
}
