namespace BT_Buoi4
{
    public partial class Form1 : Form
    {

        public delegate void delPassData(TextBox text);

        public Form1()
        {
            InitializeComponent();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            Form2 frm = new Form2();
            delPassData del = new delPassData(frm.funData);
            del(this.textBox1);
            frm.Show();

        }
    }
}
