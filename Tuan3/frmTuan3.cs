namespace Tuan3
{
    public partial class frmTuan3 : Form
    {
        public frmTuan3()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(textBox1.Text);
            item.SubItems.Add(textBox2.Text);
            item.SubItems.Add(textBox3.Text);
            listView1.Items.Add(item);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                item.SubItems[0].Text = textBox1.Text;
                item.SubItems[1].Text = textBox2.Text;
                item.SubItems[2].Text = textBox3.Text;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để sửa.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa.");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                string ho = item.SubItems[0].Text;
                string ten = item.SubItems[1].Text;
                string dt = item.SubItems[2].Text;
            }
        }
    }
}
