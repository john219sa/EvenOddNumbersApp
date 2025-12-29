namespace EvenOddNumbersApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(StartNum.Text);
            int num2 = Convert.ToInt32(endNum.Text);
            listBox1.Items.Clear();

            for (int i = num1; i <= num2; i++)
            {
                if (i % 2 == 0)
                {
                    listBox1.Items.Add(i.ToString());
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(StartNum.Text);
            int num2 = Convert.ToInt32(endNum.Text);
            listBox1.Items.Clear();

            for (int i = num1; i <= num2; i++)
            {
                if (i % 2 != 0)
                {
                    listBox1.Items.Add(i.ToString());
                }

            }

        }
    }
}
