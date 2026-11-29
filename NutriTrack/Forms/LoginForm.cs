using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtEmail.MaxLength = 254;
        }

        private void picPasswordEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !txtPassword.UseSystemPasswordChar;
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "A password reset link will be sent to your email address.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string identifier = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your email address or User ID and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!InputValidation.Check(this, () => InputValidation.Login(identifier, password))) return;

            try
            {
                if (!NutriTrackRepository.TryAuthenticate(identifier, password, out string message))
                {
                    MessageBox.Show(
                        message,
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                MessageBox.Show(
                    "Welcome back, " + TrackingData.CurrentUserName + "!",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Navigator.Go(this, new DashboardForm());
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Login error:\n" + DatabaseErrors.Describe(ex),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error:\n" + DatabaseErrors.DescribeUnexpected(ex),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lnkTeamAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
#if DEBUG
            using (TeamAccessDialog dialog = new TeamAccessDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show(this, $"Welcome, {dialog.MemberName}!",
                        "Team Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Navigator.Go(this, new DashboardForm());
                }
            }
#endif
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new RegisterForm());
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
#if DEBUG
            lnkTeamAccess.Visible = true;
#else
            lnkTeamAccess.Visible = false;
            lnkTeamAccess.Enabled = false;
#endif
        }
    }
}
