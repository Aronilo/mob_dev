namespace wfaVar20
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
            easyRadioButton = new RadioButton();
            normalRadioButton = new RadioButton();
            hardRadioButton = new RadioButton();
            startGameButton = new Button();
            SuspendLayout();
            // 
            // easyRadioButton
            // 
            easyRadioButton.AutoSize = true;
            easyRadioButton.Location = new Point(30, 15);
            easyRadioButton.Name = "easyRadioButton";
            easyRadioButton.Size = new Size(125, 19);
            easyRadioButton.TabIndex = 0;
            easyRadioButton.TabStop = true;
            easyRadioButton.Text = "Лёгкая сложность";
            easyRadioButton.UseVisualStyleBackColor = true;
            easyRadioButton.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // normalRadioButton
            // 
            normalRadioButton.AutoSize = true;
            normalRadioButton.Location = new Point(161, 15);
            normalRadioButton.Name = "normalRadioButton";
            normalRadioButton.Size = new Size(134, 19);
            normalRadioButton.TabIndex = 1;
            normalRadioButton.TabStop = true;
            normalRadioButton.Text = "Средняя сложность";
            normalRadioButton.UseVisualStyleBackColor = true;
            normalRadioButton.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // hardRadioButton
            // 
            hardRadioButton.AutoSize = true;
            hardRadioButton.Location = new Point(301, 15);
            hardRadioButton.Name = "hardRadioButton";
            hardRadioButton.Size = new Size(190, 19);
            hardRadioButton.TabIndex = 2;
            hardRadioButton.TabStop = true;
            hardRadioButton.Text = "Мама помоги мне сложность";
            hardRadioButton.UseVisualStyleBackColor = true;
            hardRadioButton.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // startGameButton
            // 
            startGameButton.Location = new Point(161, 68);
            startGameButton.Name = "startGameButton";
            startGameButton.Size = new Size(75, 23);
            startGameButton.TabIndex = 3;
            startGameButton.Text = "Начать игру";
            startGameButton.UseVisualStyleBackColor = true;
            startGameButton.Click += startGameButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(startGameButton);
            Controls.Add(hardRadioButton);
            Controls.Add(normalRadioButton);
            Controls.Add(easyRadioButton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton easyRadioButton;
        private RadioButton normalRadioButton;
        private RadioButton hardRadioButton;
        private Button startGameButton;
    }
}