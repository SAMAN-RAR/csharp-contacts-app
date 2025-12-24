using System.Windows.Forms;

namespace MyContacts
{
    public partial class AdOrEditFrm : Form
    {
        Contact_DBEntities db = new Contact_DBEntities();
        public int contactId = 0;

        public AdOrEditFrm()
        {
            InitializeComponent();
        }


        bool ValidateInputs()
        {

            if (txtName.Text == "")
            {
                MessageBox.Show("لطفا نام را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtFamily.Text == "")
            {
                MessageBox.Show("لطفا نام خانوادگی را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtEmail.Text == "")
            {
                MessageBox.Show("لطفا ایمیل را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtMobile.Text == "")
            {
                MessageBox.Show("لطفا موبایل را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            return true;
        }

        private void btnSubmit_Click(object sender, System.EventArgs e)
        {
            if (ValidateInputs())
            {

                if (contactId == 0)
                {
                    MyContact contact = new MyContact();
                    contact.Name = txtName.Text;
                    contact.Family = txtFamily.Text;
                    contact.Age = (int)AgeValue.Value;
                    contact.Address = txtAddress.Text;
                    contact.Email = txtEmail.Text;
                    contact.Mobile = txtMobile.Text;
                    db.MyContacts.Add(contact);

                }
                else
                {
                    var contact = db.MyContacts.Find(contactId);
                    contact.Name = txtName.Text;
                    contact.Family = txtFamily.Text;
                    contact.Age = (int)AgeValue.Value;
                    contact.Address = txtAddress.Text;
                    contact.Email = txtEmail.Text;
                    contact.Mobile = txtMobile.Text;
                }
                db.SaveChanges();

                MessageBox.Show("عملیات با موفقیت انجام شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;

            }
        }

        private void AdOrEditFrm_Load(object sender, System.EventArgs e)
        {
            if (contactId == 0)
            {
                this.Text = "افزودن شخص جدید";

            }
            else
            {
                this.Text = "ویرایش";
                MyContact contact = db.MyContacts.Find(contactId);
                txtName.Text = contact.Name;
                txtFamily.Text = contact.Family;
                txtMobile.Text = contact.Mobile;
                txtEmail.Text = contact.Email;
                AgeValue.Text = contact.Age.ToString();
                txtAddress.Text = contact.Address;
                btnSubmit.Text = "ویرایش";
            }
        }
    }
}
