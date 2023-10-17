namespace wfaTimer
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
            components = new System.ComponentModel.Container();
            buUp = new Button();
            buUpPause = new Button();
            pbUpSec = new ProgressBar();
            pbUpMs = new ProgressBar();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // button1
            // 
            buUp.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            buUp.Location = new Point(16, 13);
            buUp.Name = "button1";
            buUp.Size = new Size(419, 101);
            buUp.TabIndex = 0;
            buUp.Text = "00:00:00.000";
            buUp.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            buUpPause.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            buUpPause.Location = new Point(455, 12);
            buUpPause.Name = "button2";
            buUpPause.Size = new Size(134, 100);
            buUpPause.TabIndex = 1;
            buUpPause.Text = "⏸️";
            buUpPause.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            pbUpSec.Location = new Point(618, 13);
            pbUpSec.Name = "progressBar1";
            pbUpSec.Size = new Size(432, 40);
            pbUpSec.TabIndex = 2;
            // 
            // progressBar2
            // 
            pbUpMs.Location = new Point(618, 59);
            pbUpMs.Name = "progressBar2";
            pbUpMs.Size = new Size(432, 40);
            pbUpMs.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 450);
            Controls.Add(pbUpMs);
            Controls.Add(pbUpSec);
            Controls.Add(buUpPause);
            Controls.Add(buUp);
            Name = "Form1";
            Text = "wfaTimer";
            ResumeLayout(false);
        }

        #endregion

        private Button buUp;
        private Button buUpPause;
        private ProgressBar pbUpSec;
        private ProgressBar pbUpMs;
        private System.Windows.Forms.Timer timer1;
    }
}