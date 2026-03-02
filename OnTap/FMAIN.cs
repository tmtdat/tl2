using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnTap
{
    public partial class FMAIN : Form
    {
        public FMAIN()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FMAIN_Load(object sender, EventArgs e)
        {
            htdt();
        }
        void htdt()
        {
            string caulenh = "select * from T_LK";
            KN kn = new KN();
            dataGridView1.DataSource = kn.laydl(caulenh);
            kn.close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ma, ten, gia;
            ma = textBox1.Text;
            ten = textBox2.Text;
            gia = textBox3.Text;

            string clthem = @"insert into T_LK values ('" + ma + "',N'" + ten + "','" + gia + "') ";
            KN kn = new KN();
            bool kq = kn.themlk(clthem);
            if (kq)
            {
                MessageBox.Show("Thêm dl tc");
            }
            else
            {
                MessageBox.Show("Chưa thêm được");
            }

            kn.close();
            htdt();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ma = textBox1.Text;
            string slxoa = @"delete from T_LK where MaLK = '" + ma + "'";
            KN kn = new KN();
            bool kq = kn.themlk(slxoa);
            if (kq)
            {
                MessageBox.Show("Đã xóa thành công");
            }
            else
            {
                MessageBox.Show("Xóa không được");
            }
            kn.close();
            htdt();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string ma, ten, gia;
            ma = textBox1.Text;
            ten = textBox2.Text;
            gia = textBox3.Text;

            string clsua = @"update  T_LK set tenLK = N'" + ten + "',gia = '" + gia + "'where malk = '"+ma+"' ";
            KN kn = new KN();
            bool kq = kn.themlk(clsua);
            if (kq)
            {
                MessageBox.Show("Cập nhật thành công");
            }
            else
            {
                MessageBox.Show("Chưa sửa được");
            }

            kn.close();
            htdt();
        }
    }
}
