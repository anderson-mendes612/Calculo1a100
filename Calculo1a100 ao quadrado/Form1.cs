namespace Calculo1a100_ao_quadrado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();

            int i = 1;

            while (i <= 100)
            {
                lsbMostra.Items.Add(i + "² = " + (i * i));
                i++;
            }
        }

        private void btnDoWhile_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();

            int i = 1;

            do
            {
                lsbMostra.Items.Add(i + "² = " + (i * i));
                i++;
            }
            while (i <= 100);
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();

            for (int i = 1; i <= 100; i++)
            {
                lsbMostra.Items.Add(i + "² = " + (i * i));
            }
        }
    }
}
