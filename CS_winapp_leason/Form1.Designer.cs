namespace CS_winapp_leason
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
            LoginButton = new Button();
            CloseButton = new Button();
            LabelUsername = new Label();
            LabelPassword = new Label();
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            statusStrip1 = new StatusStrip();
            SuspendLayout();
            // 
            // LoginButton
            // 
            LoginButton.AutoSize = true;
            LoginButton.Location = new Point(12, 124);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(88, 25);
            LoginButton.TabIndex = 0;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // CloseButton
            // 
            CloseButton.AutoSize = true;
            CloseButton.Location = new Point(170, 124);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(86, 25);
            CloseButton.TabIndex = 1;
            CloseButton.Text = "Close";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // LabelUsername
            // 
            LabelUsername.AutoSize = true;
            LabelUsername.Location = new Point(21, 9);
            LabelUsername.Name = "LabelUsername";
            LabelUsername.Size = new Size(60, 15);
            LabelUsername.TabIndex = 2;
            LabelUsername.Text = "Username";
            LabelUsername.Click += label1_Click;
            // 
            // LabelPassword
            // 
            LabelPassword.AutoSize = true;
            LabelPassword.Location = new Point(24, 53);
            LabelPassword.Name = "LabelPassword";
            LabelPassword.Size = new Size(57, 15);
            LabelPassword.TabIndex = 3;
            LabelPassword.Text = "Password";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(12, 27);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(244, 23);
            textBoxUsername.TabIndex = 4;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(12, 71);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(244, 23);
            textBoxPassword.TabIndex = 5;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 161);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(313, 22);
            statusStrip1.TabIndex = 8;
            statusStrip1.Text = "statusStrip1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 183);
            Controls.Add(statusStrip1);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(LabelPassword);
            Controls.Add(LabelUsername);
            Controls.Add(CloseButton);
            Controls.Add(LoginButton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoginButton;
        private Button CloseButton;
        private Label LabelUsername;
        private Label LabelPassword;
        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private StatusStrip statusStrip1;
    }
}
