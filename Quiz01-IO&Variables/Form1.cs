namespace Quiz01_IO_Variables
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void q2SExampleButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Go Jays!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("6");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("To output two decimal places use F2");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("4 items at 2.25 each with tax will be $10.17");
        }

        private void q01Button_Click(object sender, EventArgs e)
        {
            q1OutputLabel.Text = "Go Bears!!!";
        }

        private void q02Button_Click(object sender, EventArgs e)
        {
            string textBoxOutput = q2TextBox.Text;
            q2OutputLabel.Text = "Go " + textBoxOutput + "!!!!!";
        }

        private void q03Button_Click(object sender, EventArgs e)
        {
            try
            {
                int Number1 = Convert.ToInt32(num1Box.Text);
                int Number2 = Convert.ToInt32(num2Box.Text);
                int result = Number1 * Number2;
                q3OutputLabel.Text = Number1 + " X " + Number2 + " = " + result;
            }
            catch
            {
                q3OutputLabel.Text = "Please input only integers";
            }
        }

        private void q04Button_Click(object sender, EventArgs e)
        {
            try
            {
                double itemAmount = Convert.ToDouble(noItemsBox.Text);
                double itemCost = Convert.ToDouble(costBox.Text);
                double total = itemAmount * itemCost;
                double tax = total * 1.13;
                q4OutputLabel.Text = "Your total without tax is $" + total.ToString("f2") + "\n\n Your total plus tax is $" + tax.ToString("f2");
            }
            catch
            {
                q4OutputLabel.Text = "Please only input numbers";
            }
        }
    }
}
