namespace OnTap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            string tk, mk, tb;
            tk = ttk.Text;
            mk = tmk.Text;
            tb = "Sai mk";

            KN kn = new KN();
            bool kq = kn.dangnhap(tk, mk, ref tb);
            if (kq)
            {
                MessageBox.Show("Dang nhap thanh cong");
                FMAIN f = new FMAIN();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("sai " + tb);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tmk_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDN.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
