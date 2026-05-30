namespace WinFormsApp4
{
    public partial class frmAuto : Form
    {
        public frmAuto()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmAuto_Load(object sender, EventArgs e)
        {
            cmbBenz.Items.Add("A92");
            cmbBenz.Items.Add("A95");
            cmbBenz.Items.Add("A98");

            cmbBenz.Items.Add("ƒœ");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

      
         private void btnCalc_Click(object sender, EventArgs e)
        {
            int n = cmbBenz.SelectedIndex;
            double price, sum, litres;

            switch (n)
            {
                case 0:
                    price = 23.45;
                    break;

                case 1:
                    price = 23.95;
                    break;

                case 2:
                    price = 27.30;
                    break;

                case 3:
                    price = 22.00;
                    break;

                default:
                    price = 0.00;
                    break;
            }

            if (price == 0.0 || txtSum.Text == "")
            {
                lblPrice.Text = "";
                lblLitr.Text = "¬‚Â‰≥Ú¸ ‰‡Ì≥";
            }
            else
            {
                lblPrice.Text = price.ToString("F");

                sum = double.Parse(txtSum.Text);

                litres = sum / price;

                lblLitr.Text = litres.ToString("F1");
            }
        }
    
    
    }
}
