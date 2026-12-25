using DVLD_Buisness;
using System;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmAddEditUser : Form
    {
        private enum enMode { AddNew, Update};
        private enMode _Mode = enMode.AddNew;

        public event Action<int> OnUserSaved;

        protected virtual void UserSaved(int userID)
        {
            OnUserSaved?.Invoke(userID);
        }

        private int _UserID = -1;
        private clsUser _User;

        public frmAddEditUser()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
            btnPersonInfoNext.Enabled = false;
        }

        public frmAddEditUser(int userID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _UserID = userID;

            _User = clsUser.Find(userID);
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
            ctrlPersonCardWithFilter1.FilterEnabled = false;

            btnPersonInfoNext.Enabled = true;
        }

        private void frmAddEditUser_Shown(object sender, System.EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                btnPersonInfoNext.Enabled = false;
                return;
            }

            if (clsUser.IsUserExistForPersonID(ctrlPersonCardWithFilter1.PersonID) && _Mode == enMode.Update)
            {
                tcUserInfo.SelectedTab = tpLoginInfo;

                lblUserID.Text = _User.UserID.ToString();
                txtUserName.Text = _User.UserName;
                chkIsActive.Checked = _User.IsActive;

                btnSave.Enabled = true;
                return;
            }

            if (clsUser.IsUserExistForPersonID(ctrlPersonCardWithFilter1.PersonID))
            {
                MessageBox.Show("This person is already a user in the system. You can select another person!",
                    "Select Another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnPersonInfoNext.Enabled = false;
                return;
            }

            tcUserInfo.SelectedTab = tpLoginInfo;
            _User = new clsUser(ctrlPersonCardWithFilter1.PersonID);
            btnSave.Enabled = true;
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.OnPersonSelected += CtrlPersonCardWithFilter1_OnPersonSelected;
        }

        private void CtrlPersonCardWithFilter1_OnPersonSelected(int personID)
        {
            btnPersonInfoNext.Enabled = (personID != -1);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! Hover over the red icon(s) to see the error.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.IsActive = chkIsActive.Checked;

            if (_User.Save())
            {
                MessageBox.Show("Data is saved successfully.", "Saved", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                lblUserID.Text = _User.UserID.ToString();
                UserSaved(_User.UserID);
            }
            else
            {
                MessageBox.Show("Failure in saving!", "Failed", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text.Trim()))
            {
                if (_Mode == enMode.Update)
                {
                    return;
                }

                errorProvider1.SetError(txtConfirmPassword, "You must confirm the password!");
                e.Cancel = true;
                return;
            }

            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirmed password is different from password!");
                e.Cancel = true;
                return;
            }

            _User.Password = txtPassword.Text;
            errorProvider1.SetError(txtConfirmPassword, "");
            e.Cancel = false;
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text.Trim()))
            {
                if (_Mode == enMode.Update)
                {
                    return;
                }

                errorProvider1.SetError(txtPassword, "You must write a password!");
                e.Cancel = true;
                return;
            }

            if (txtPassword.Text.Length < 8)
            {
                errorProvider1.SetError(txtPassword, "The password must be at least 8 characters!");
                e.Cancel = true;
                return;
            }

            short upperCounter = 0;
            short lowerCounter = 0;
            short symbolCounter = 0;
            short digitCounter = 0;

            foreach (char ch in txtPassword.Text)
            {
                if (char.IsUpper(ch))
                    upperCounter++;
                else if (char.IsLower(ch))
                    lowerCounter++;
                else if (char.IsSymbol(ch) || char.IsPunctuation(ch))
                    symbolCounter++;
                else if (char.IsDigit(ch))
                    digitCounter++;

                if (upperCounter >= 1 && lowerCounter >= 1 && symbolCounter >= 1 && digitCounter >= 1)
                    break;
            }

            if (upperCounter < 1 || lowerCounter < 1 || symbolCounter < 1 || digitCounter < 1)
            {
                errorProvider1.SetError(txtPassword, "The password must be combination of small, capital, symbols and digits!");
                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtPassword, "");
            e.Cancel = false;
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text.Trim()))
            {
                errorProvider1.SetError(txtUserName, "You must write a username!");
                e.Cancel = true;
                return;
            }

            if (clsUser.IsUserExist(txtUserName.Text.Trim()) && _Mode != enMode.Update)
            {
                errorProvider1.SetError(txtUserName, "This username is already exist!");
                e.Cancel = true;
                return;
            }

            _User.UserName = txtUserName.Text.Trim();
            errorProvider1.SetError(txtUserName, "");
            e.Cancel = false;
        }
    }
}
