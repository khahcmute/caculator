using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi07_TinhToan3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(300, 320);
            this.txtSo1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtSo2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtKq.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            this.btnTinh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;


            txtSo1.Text = txtSo2.Text = "0";
            radCong.Checked = true;             //đầu tiên chọn phép cộng
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Bạn có thực sự muốn thoát không?",
                                 "Thông báo", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
                this.Close();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSo1.Text))
            {
                MessageBox.Show("Vui lòng nhập số vào ô Số 1!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSo2.Text))
            {
                MessageBox.Show("Vui lòng nhập số vào ô Số 2!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                return;
            }
            double so1, so2, kq = 0;
            so1 = double.Parse(txtSo1.Text);
            so2 = double.Parse(txtSo2.Text);
            if (radCong.Checked) kq = so1 + so2;
            else if (radTru.Checked) kq = so1 - so2;
            else if (radNhan.Checked) kq = so1 * so2;
            else if (radChia.Checked && so2 != 0) kq = so1 / so2;
            else {
                MessageBox.Show("Không thể chia cho 0!", "Thông báo");
                txtKq.Text = null; return; 
            }
            txtKq.Text = kq.ToString("0.#############################");

        }

        private void txtSo1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '.' && !tb.Text.Contains('.'))
            {
                return;
            }

            e.Handled = true;
            MessageBox.Show("Chỉ được nhập số hoặc số thập phân (dùng dấu .)", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


    }
}
