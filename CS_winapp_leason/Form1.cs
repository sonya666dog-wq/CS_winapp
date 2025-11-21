namespace CS_winapp_leason
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (textBoxUsername.Text == "Atirox" && textBoxPassword.Text == "111")
            {

                // MessageBox.Show("Hi");
                HelloWinApp win = new HelloWinApp();
                this.Hide();
                win.ShowDialog();
            }
            else
            {
                MessageBox.Show("You need to write correct Username and Password");
            }

        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
