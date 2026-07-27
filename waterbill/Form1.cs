using System.Diagnostics.Eventing.Reader;

namespace waterbill
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            inputNumberOfPeople.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            String customerType = comboCustomerType.SelectedItem.ToString();
            if (customerType == "Household customer")
            {
                inputNumberOfPeople.Enabled = true;
            }
            else
            {
                inputNumberOfPeople.Enabled = false;
            }
        }

        private void inputNumberOfPeople_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int waterConsumption = int.Parse(inputThisMonth.Text) - int.Parse(inputLastMonth.Text);
            String customerType = comboCustomerType.SelectedItem.ToString();
            double basePrice = 0;
            double EnvFee = 0;
            if (customerType == "Household customer")
            {
                int numberOfPeople = int.Parse(inputNumberOfPeople.Text);
                double consumptionPerPeople = waterConsumption / numberOfPeople;
                if (consumptionPerPeople < 10)
                {
                    basePrice = 5973;
                    EnvFee = 597.3;
                }
                else if (consumptionPerPeople >= 10 && consumptionPerPeople < 20)
                {
                    basePrice = 7052;
                    EnvFee = 705.2;
                }
                else if (consumptionPerPeople >= 20 && consumptionPerPeople < 30)
                {
                    basePrice = 8699;
                    EnvFee = 866.90;
                }
                else
                {
                    basePrice = 15929;
                    EnvFee = 1592.9;
                }

            }
            else if (customerType == "Administrative agency, public services")
            {
                basePrice = 9955;
                EnvFee = 995.50;
            }
            else if (customerType == "Production units")
            {
                basePrice = 11615;
                EnvFee = 1161.5;
            }
            else if (customerType == "Business services")
            {
                basePrice = 22068;
                EnvFee = 2206.80;
            }
        }
    }
}
