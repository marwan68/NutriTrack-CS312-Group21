namespace NutriTrack
{
    partial class LoginForm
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
            this.pnlLoginRight = new System.Windows.Forms.Panel();
            this.pnlLoginLeft = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.lblWelcomeBack = new System.Windows.Forms.Label();
            this.lblLoginSubtitle = new System.Windows.Forms.Label();
            this.pnlEmailBorder = new System.Windows.Forms.Panel();
            this.pnlEmail = new System.Windows.Forms.Panel();
            this.picEmailIcon = new System.Windows.Forms.PictureBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.pnlPasswordBorder = new System.Windows.Forms.Panel();
            this.pnlPassword = new System.Windows.Forms.Panel();
            this.picPasswordIcon = new System.Windows.Forms.PictureBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.picPasswordEye = new System.Windows.Forms.PictureBox();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.lnkForgotPassword = new System.Windows.Forms.LinkLabel();
            this.lnkTeamAccess = new System.Windows.Forms.LinkLabel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblOr = new System.Windows.Forms.Label();
            this.btnGoToRegister = new System.Windows.Forms.Button();
            this.pnlLoginRight.SuspendLayout();
            this.pnlLoginLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlEmailBorder.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmailIcon)).BeginInit();
            this.pnlPasswordBorder.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPasswordIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPasswordEye)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLoginRight
            // 
            this.pnlLoginRight.Controls.Add(this.lblWelcomeBack);
            this.pnlLoginRight.Controls.Add(this.lblLoginSubtitle);
            this.pnlLoginRight.Controls.Add(this.pnlEmailBorder);
            this.pnlLoginRight.Controls.Add(this.pnlPasswordBorder);
            this.pnlLoginRight.Controls.Add(this.chkRememberMe);
            this.pnlLoginRight.Controls.Add(this.lnkForgotPassword);
            this.pnlLoginRight.Controls.Add(this.lnkTeamAccess);
            this.pnlLoginRight.Controls.Add(this.btnLogin);
            this.pnlLoginRight.Controls.Add(this.lblOr);
            this.pnlLoginRight.Controls.Add(this.btnGoToRegister);
            this.pnlLoginRight.BackColor = System.Drawing.Color.White;
            this.pnlLoginRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoginRight.Name = "pnlLoginRight";
            this.pnlLoginRight.TabIndex = 0;
            // 
            // pnlLoginLeft
            // 
            this.pnlLoginLeft.Controls.Add(this.picLogo);
            this.pnlLoginLeft.Controls.Add(this.lblBrand);
            this.pnlLoginLeft.Controls.Add(this.lblTagline);
            this.pnlLoginLeft.Controls.Add(this.lblCopyright);
            this.pnlLoginLeft.BackgroundImage = global::NutriTrack.Properties.Resources.login_side;
            this.pnlLoginLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlLoginLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLoginLeft.Size = new System.Drawing.Size(380, 560);
            this.pnlLoginLeft.Name = "pnlLoginLeft";
            this.pnlLoginLeft.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::NutriTrack.Properties.Resources.logo;
            this.picLogo.Location = new System.Drawing.Point(130, 120);
            this.picLogo.Size = new System.Drawing.Size(120, 120);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.Name = "picLogo";
            // 
            // lblBrand
            // 
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.lblBrand.Location = new System.Drawing.Point(0, 250);
            this.lblBrand.Size = new System.Drawing.Size(380, 52);
            this.lblBrand.Text = "NutriTrack";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.TabIndex = 2;
            // 
            // lblTagline
            // 
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(84)))), ((int)(((byte)(72)))));
            this.lblTagline.Location = new System.Drawing.Point(0, 302);
            this.lblTagline.Size = new System.Drawing.Size(380, 26);
            this.lblTagline.Text = "Eat Healthy .. Live Better";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.TabIndex = 3;
            // 
            // lblCopyright
            // 
            this.lblCopyright.BackColor = System.Drawing.Color.Transparent;
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(112)))));
            this.lblCopyright.Location = new System.Drawing.Point(0, 524);
            this.lblCopyright.Size = new System.Drawing.Size(380, 20);
            this.lblCopyright.Text = "© 2026 NutriTrack";
            this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.TabIndex = 4;
            // 
            // lblWelcomeBack
            // 
            this.lblWelcomeBack.AutoSize = true;
            this.lblWelcomeBack.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(41)))), ((int)(((byte)(35)))));
            this.lblWelcomeBack.Location = new System.Drawing.Point(78, 64);
            this.lblWelcomeBack.Text = "Welcome Back!";
            this.lblWelcomeBack.Name = "lblWelcomeBack";
            this.lblWelcomeBack.TabIndex = 5;
            // 
            // lblLoginSubtitle
            // 
            this.lblLoginSubtitle.AutoSize = true;
            this.lblLoginSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(112)))));
            this.lblLoginSubtitle.Location = new System.Drawing.Point(82, 110);
            this.lblLoginSubtitle.Text = "Login to continue";
            this.lblLoginSubtitle.Name = "lblLoginSubtitle";
            this.lblLoginSubtitle.TabIndex = 6;
            // 
            // pnlEmailBorder
            // 
            this.pnlEmailBorder.Controls.Add(this.pnlEmail);
            this.pnlEmailBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(214)))), ((int)(((byte)(205)))));
            this.pnlEmailBorder.Location = new System.Drawing.Point(80, 156);
            this.pnlEmailBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlEmailBorder.Size = new System.Drawing.Size(360, 44);
            this.pnlEmailBorder.Name = "pnlEmailBorder";
            this.pnlEmailBorder.TabIndex = 7;
            // 
            // pnlEmail
            // 
            this.pnlEmail.Controls.Add(this.picEmailIcon);
            this.pnlEmail.Controls.Add(this.txtEmail);
            this.pnlEmail.BackColor = System.Drawing.Color.White;
            this.pnlEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmail.Name = "pnlEmail";
            this.pnlEmail.TabIndex = 8;
            // 
            // picEmailIcon
            // 
            this.picEmailIcon.Image = global::NutriTrack.Properties.Resources.in_email;
            this.picEmailIcon.Location = new System.Drawing.Point(12, 12);
            this.picEmailIcon.Size = new System.Drawing.Size(18, 18);
            this.picEmailIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picEmailIcon.Name = "picEmailIcon";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(42, 11);
            this.txtEmail.PlaceholderText = "Email Address or User ID";
            this.txtEmail.Size = new System.Drawing.Size(304, 20);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 9;
            // 
            // pnlPasswordBorder
            // 
            this.pnlPasswordBorder.Controls.Add(this.pnlPassword);
            this.pnlPasswordBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(214)))), ((int)(((byte)(205)))));
            this.pnlPasswordBorder.Location = new System.Drawing.Point(80, 214);
            this.pnlPasswordBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlPasswordBorder.Size = new System.Drawing.Size(360, 44);
            this.pnlPasswordBorder.Name = "pnlPasswordBorder";
            this.pnlPasswordBorder.TabIndex = 10;
            // 
            // pnlPassword
            // 
            this.pnlPassword.Controls.Add(this.picPasswordIcon);
            this.pnlPassword.Controls.Add(this.txtPassword);
            this.pnlPassword.Controls.Add(this.picPasswordEye);
            this.pnlPassword.BackColor = System.Drawing.Color.White;
            this.pnlPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPassword.Name = "pnlPassword";
            this.pnlPassword.TabIndex = 11;
            // 
            // picPasswordIcon
            // 
            this.picPasswordIcon.Image = global::NutriTrack.Properties.Resources.in_lock;
            this.picPasswordIcon.Location = new System.Drawing.Point(12, 12);
            this.picPasswordIcon.Size = new System.Drawing.Size(18, 18);
            this.picPasswordIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPasswordIcon.Name = "picPasswordIcon";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(42, 11);
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.Size = new System.Drawing.Size(272, 20);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 12;
            // 
            // picPasswordEye
            // 
            this.picPasswordEye.Image = global::NutriTrack.Properties.Resources.in_eye;
            this.picPasswordEye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picPasswordEye.Location = new System.Drawing.Point(324, 12);
            this.picPasswordEye.Size = new System.Drawing.Size(22, 18);
            this.picPasswordEye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPasswordEye.Name = "picPasswordEye";
            this.picPasswordEye.Click += new System.EventHandler(this.picPasswordEye_Click);
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRememberMe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(41)))), ((int)(((byte)(35)))));
            this.chkRememberMe.Location = new System.Drawing.Point(80, 274);
            this.chkRememberMe.Text = "Remember Me";
            this.chkRememberMe.UseVisualStyleBackColor = true;
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.TabIndex = 13;
            // 
            // lnkForgotPassword
            // 
            this.lnkForgotPassword.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(79)))));
            this.lnkForgotPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkForgotPassword.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkForgotPassword.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.lnkForgotPassword.Location = new System.Drawing.Point(280, 275);
            this.lnkForgotPassword.Size = new System.Drawing.Size(160, 20);
            this.lnkForgotPassword.Text = "Forgot Password?";
            this.lnkForgotPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkForgotPassword.Name = "lnkForgotPassword";
            this.lnkForgotPassword.TabIndex = 14;
            this.lnkForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgotPassword_LinkClicked);
            // 
            // lnkTeamAccess
            // 
            this.lnkTeamAccess.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(79)))));
            this.lnkTeamAccess.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkTeamAccess.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkTeamAccess.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.lnkTeamAccess.Location = new System.Drawing.Point(80, 292);
            this.lnkTeamAccess.Size = new System.Drawing.Size(360, 20);
            this.lnkTeamAccess.Text = "Team Access (DEV)";
            this.lnkTeamAccess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkTeamAccess.Name = "lnkTeamAccess";
            this.lnkTeamAccess.TabIndex = 15;
            this.lnkTeamAccess.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkTeamAccess_LinkClicked);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(79)))));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Location = new System.Drawing.Point(80, 316);
            this.btnLogin.Size = new System.Drawing.Size(360, 46);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Tag = "round";
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.TabIndex = 16;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblOr
            // 
            this.lblOr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(112)))));
            this.lblOr.Location = new System.Drawing.Point(80, 372);
            this.lblOr.Size = new System.Drawing.Size(360, 22);
            this.lblOr.Text = "or";
            this.lblOr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOr.Name = "lblOr";
            this.lblOr.TabIndex = 17;
            // 
            // btnGoToRegister
            // 
            this.btnGoToRegister.BackColor = System.Drawing.Color.White;
            this.btnGoToRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.btnGoToRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(243)))), ((int)(((byte)(232)))));
            this.btnGoToRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(94)))), ((int)(((byte)(62)))));
            this.btnGoToRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToRegister.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoToRegister.Location = new System.Drawing.Point(80, 400);
            this.btnGoToRegister.Size = new System.Drawing.Size(360, 44);
            this.btnGoToRegister.Text = "Don't have an account? Register";
            this.btnGoToRegister.UseVisualStyleBackColor = false;
            this.btnGoToRegister.Name = "btnGoToRegister";
            this.btnGoToRegister.TabIndex = 18;
            this.btnGoToRegister.Click += new System.EventHandler(this.btnGoToRegister_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.pnlLoginRight);
            this.Controls.Add(this.pnlLoginLeft);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AcceptButton = this.btnLogin;
            this.Icon = global::NutriTrack.Properties.Resources.app;
            this.Name = "LoginForm";
            this.Text = "NutriTrack - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPasswordEye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPasswordIcon)).EndInit();
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlPasswordBorder.ResumeLayout(false);
            this.pnlPasswordBorder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmailIcon)).EndInit();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.pnlEmailBorder.ResumeLayout(false);
            this.pnlEmailBorder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlLoginLeft.ResumeLayout(false);
            this.pnlLoginLeft.PerformLayout();
            this.pnlLoginRight.ResumeLayout(false);
            this.pnlLoginRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLoginRight;
        private System.Windows.Forms.Panel pnlLoginLeft;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblCopyright;
        private System.Windows.Forms.Label lblWelcomeBack;
        private System.Windows.Forms.Label lblLoginSubtitle;
        private System.Windows.Forms.Panel pnlEmailBorder;
        private System.Windows.Forms.Panel pnlEmail;
        private System.Windows.Forms.PictureBox picEmailIcon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel pnlPasswordBorder;
        private System.Windows.Forms.Panel pnlPassword;
        private System.Windows.Forms.PictureBox picPasswordIcon;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.PictureBox picPasswordEye;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private System.Windows.Forms.LinkLabel lnkTeamAccess;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblOr;
        private System.Windows.Forms.Button btnGoToRegister;
    }
}
