
using System;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtFullName.MaxLength = 100;
            txtRegEmail.MaxLength = 254;
        }

        // Securely hash the password using PBKDF2
        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return "PBKDF2$600000$" +
                   Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(hash);
        }

        private void picRegPasswordEye_Click(object sender, EventArgs e)
        {
            txtRegPassword.UseSystemPasswordChar =
                !txtRegPassword.UseSystemPasswordChar;
        }

        private void picConfirmPasswordEye_Click(object sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar =
                !txtConfirmPassword.UseSystemPasswordChar;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string password = txtRegPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            int createdUserID = 0;

            // 1. Check empty fields
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!InputValidation.Check(this, () =>
            {
                InputValidation.Required(fullName, 100, "Full name");
                InputValidation.Email(email);
            })) return;

            // 3. Check password length
            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // 4. Confirm password
            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // 5. Check Terms and Conditions
            if (!chkAgreeTerms.Checked)
            {
                MessageBox.Show(
                    "Please agree to the Terms and Conditions.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                string passwordHash = HashPassword(password);

                using (SqlConnection con =
                       DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Insert user and retrieve generated UserID
                            string userQuery = @"
                                INSERT INTO dbo.Users
                                    (FullName, Email, PasswordHash)
                                VALUES
                                    (@FullName, @Email, @PasswordHash);

                                SELECT CAST(SCOPE_IDENTITY() AS INT);
                            ";

                            using (SqlCommand cmd =
                                   new SqlCommand(userQuery, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@FullName",
                                    System.Data.SqlDbType.NVarChar,
                                    100
                                ).Value = fullName;

                                cmd.Parameters.Add(
                                    "@Email",
                                    System.Data.SqlDbType.NVarChar,
                                    254
                                ).Value = email;

                                cmd.Parameters.Add(
                                    "@PasswordHash",
                                    System.Data.SqlDbType.NVarChar,
                                    512
                                ).Value = passwordHash;

                                createdUserID = Convert.ToInt32(
                                    cmd.ExecuteScalar()
                                );
                            }

                            // Create default goals for the new user
                            // SQL Server automatically applies the default goals
                            string goalQuery = @"
                                INSERT INTO dbo.UserGoals (UserID)
                                VALUES (@UserID);
                            ";

                            using (SqlCommand cmd =
                                   new SqlCommand(goalQuery, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@UserID",
                                    System.Data.SqlDbType.Int
                                ).Value = createdUserID;

                                int goalRows = cmd.ExecuteNonQuery();
                                if (goalRows != 1)
                                    throw new InvalidOperationException("Default goals could not be created for the new account.");
                            }

                            // Save both operations together
                            transaction.Commit();
                        }
                        catch
                        {
                            DatabaseErrors.TryRollback(transaction);
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Your account has been created successfully!\n\n" +
                    "Your NutriTrack User ID is: " + createdUserID + "\n" +
                    "Keep this ID. You can use it or your email with your password on the normal Login screen.",
                    "Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Navigator.Go(this, new LoginForm());
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    "This email or another unique value is already registered. Please check your details.\n" + DatabaseErrors.Describe(ex),
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Registration failed:\n" + DatabaseErrors.Describe(ex),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration failed:\n" + DatabaseErrors.DescribeUnexpected(ex),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lnkLogin_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Navigator.Go(this, new LoginForm());
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
        }
    }
}
