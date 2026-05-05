namespace ЛАБ8_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double L, x, a, c, CH, ZN;
            x = Convert.ToDouble(txtx.Text);
            a = Convert.ToDouble(txta.Text);
            c = Convert.ToDouble(txtc.Text);
            CH = Math.Sqrt(Math.Exp(x) - Math.Pow(Math.Cos(Math.Pow(x, 2) * Math.Pow(a, 5)), 4) + Math.Pow(Math.Atan(a - Math.Pow(x, 5)), 4));
            ZN = Math.Exp(1) * Math.Sqrt(Math.Abs(a + x * Math.Pow(c, 4)));
            L = CH / ZN;

            label1.Text = "x =" + x.ToString("F3") + "a =" + a.ToString("F4") + "c =" + c.ToString("F5");
        }

        private void cmdEnd_Click_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
