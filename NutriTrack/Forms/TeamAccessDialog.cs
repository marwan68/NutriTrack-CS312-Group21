#if DEBUG
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    // This dialog is not included in Release builds.
    internal sealed class TeamAccessDialog : Form
    {
        private readonly TextBox txtUniversityID;
        private readonly Button btnContinue;
        internal string MemberName { get; private set; }

        internal TeamAccessDialog()
        {
            Text = "NutriTrack - Team Access";
            ClientSize = new Size(470, 265);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Font;

            var title = new Label
            {
                Text = "Team Access",
                Location = new Point(28, 20), Size = new Size(410, 38),
                Font = new Font("Segoe UI", 19f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 41, 35)
            };
            var description = new Label
            {
                Text = "Group 21 • Development mode\nEnter your university ID to open your separate test account.",
                Location = new Point(30, 65), Size = new Size(410, 45),
                ForeColor = Color.FromArgb(105, 115, 106)
            };
            var label = new Label
            {
                Text = "University ID", Location = new Point(30, 121),
                Size = new Size(410, 23), Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 94, 62)
            };
            txtUniversityID = new TextBox
            {
                Location = new Point(30, 147), Size = new Size(410, 34),
                Font = new Font("Segoe UI", 12f), PlaceholderText = "Enter your 9-digit university ID",
                MaxLength = 9, TabIndex = 0
            };
            var btnCancel = CreateButton("Cancel", new Point(210, 202), 105, false);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 2;
            btnContinue = CreateButton("Continue", new Point(330, 202), 110, true);
            btnContinue.TabIndex = 1;
            btnContinue.Click += BtnContinue_Click;
            Controls.AddRange(new Control[] { title, description, label, txtUniversityID, btnCancel, btnContinue });
            AcceptButton = btnContinue;
            CancelButton = btnCancel;
            Shown += (sender, args) => txtUniversityID.Focus();
        }

        private void BtnContinue_Click(object sender, EventArgs e)
        {
            if (!InputValidation.Check(this, () => InputValidation.UniversityID(txtUniversityID.Text))) return;

            try
            {
                btnContinue.Enabled = false;
                if (!DevelopmentTeamAccess.TryLogin(txtUniversityID.Text, out string name, out string message))
                {
                    MessageBox.Show(this, message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUniversityID.SelectAll();
                    txtUniversityID.Focus();
                    return;
                }
                MemberName = name;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Team login database error:\n" + DatabaseErrors.Describe(ex), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, DatabaseErrors.DescribeUnexpected(ex), "Team Access", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnContinue.Enabled = true;
            }
        }

        private static Button CreateButton(string text, Point location, int width, bool primary)
        {
            var button = new Button
            {
                Text = text, Location = location, Size = new Size(width, 40), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Color.FromArgb(46, 94, 62) : Color.FromArgb(238, 246, 234),
                ForeColor = primary ? Color.White : Color.FromArgb(46, 94, 62),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }
    }
}
#endif
