using DVLD.GlobalHelpers;
using DVLD_Buisness;
using System;
using System.Windows.Forms;

namespace DVLD
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int personID)
        {
            OnPersonSelected?.Invoke(personID);
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectedPersonInfo; }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int personID)
        {
            errorProvider1.SetError(txtFilterValue, "");

            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = personID.ToString();
            _FindNow();
        }

        private void _FindNow()
        {
            if (cbFilterBy.Text == "Person ID")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int personID))
                {
                    ctrlPersonCard1.LoadPersonInfo(personID);
                }
            }

            if (FilterEnabled)
            {
                PersonSelected(ctrlPersonCard1.PersonID);    
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! Put the mouse over the red icon(s) to see the error!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FindNow();
        }
        
        public void FilterFocus()
        {
            if(txtFilterValue.Visible && txtFilterValue.Enabled)
            {
                txtFilterValue.Focus();
                txtFilterValue.Select();
            }
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidation.AllowOnlyNumbers(e);   
        }

        private void txtFilterValue_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "You should write a person ID!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, "");
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtFilterValue, "");

            frmAddEditPerson frm = new frmAddEditPerson();
            frm.DataBack += Frm_DataBack;
            frm.ShowDialog();
        }

        private void Frm_DataBack(object sender, int personID)
        {
            if(personID != -1)
                LoadPersonInfo(personID);
        }
    }
}

