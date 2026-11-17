using System;
using System.Windows.Forms;
using System.ComponentModel;
using Project_Klp_9.Models;
using Project_Klp_9.Presenter;
using Project_Klp_9.Views;

namespace Project_Klp_9
{
    public partial class LoginForm : Form, IView
    {
        private LoginPresenters presenter;

        public LoginForm()
        {
            InitializeComponent();

            UserRepository repo = new UserRepository();
            presenter = new LoginPresenters(this, repo);

            button1.Click += delegate
            {
                LoginEvent?.Invoke(this, EventArgs.Empty);
                if (users != null && Password != null && role != null)
                {
                    Program.currentUser = repo.authenticate(users, Password, role);
                }
                ShowResult();
            };
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string users
        {
            get => textBox1.Text;
            set => textBox1.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Password
        {
            get => txt_Password.Text;
            set => txt_Password.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string role
        {
            get => comboBox1.Text;
            set => comboBox1.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Message { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool isLoginSuccesful { get; set; }

        public event EventHandler LoginEvent;

        //public void ShowResult()
        //{
        //    //if (isLoginSuccesful)
        //    //{
        //    //    MessageBox.Show(Message, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //    //    dashboard mainForm = new dashboard();
        //    //    mainForm.Show();
        //    //    this.Hide();
        //    //}
        //    //else
        //    //{
        //    //    MessageBox.Show(Message, "Gagal Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    //}
        //}

        private void ShowResult()
        {
            if (isLoginSuccesful && comboBox1.Text == "Siswa")
            {
                MessageBox.Show(Message, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dashboardsiswa mainSiswa = new dashboardsiswa();
                mainSiswa.Show();
                this.Hide();


            }
            else if (isLoginSuccesful && comboBox1.Text == "Guru")
            {
                MessageBox.Show(Message, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dashboard mainGuru = new dashboard();
                mainGuru.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(Message, "Gagal Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}