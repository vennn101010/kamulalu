using System.Diagnostics;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace kamulalu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbSelect1.Items.Add(" ₱300 Flat Tire Vulcanizing");
            cbSelect1.Items.Add("₱300 Battery Replacement");
            cbSelect1.Items.Add("₱900 Aircon Cleaning/ Repair");
            cbSelect1.Items.Add("₱500 Brake Service");
            cbSelect1.Items.Add("₱650 Wheel Alignment;");

            cbSelect2.Items.Add(" ₱400 Car Inspection (Secondhand): ");
            cbSelect2.Items.Add("₱500 General Body Repair: ");
            cbSelect2.Items.Add("₱600 Paint Job (Wash Over): ");
            cbSelect2.Items.Add("₱200 Buffing/Polishing:  ");

            cbSelect3.Items.Add("₱800 Goodyear Assurance Triplemax: ");
            cbSelect3.Items.Add("₱800 Goodyear Assurance:");
            cbSelect3.Items.Add("₱100 Goodyear Wrangler: ");
            cbSelect3.Items.Add("₱300 Michelin LTX Trail :");
            cbSelect3.Items.Add("₱900 Continental EcoContac: ");

            cbSelect4.Items.Add("₱500 Windshield Replacement:  ");
            cbSelect4.Items.Add("₱650 Windshield Chip/Crack Repair:  ");
            cbSelect4.Items.Add("₱400 Rain Repellent/Glass Coating: ");

            cbSelect5.Items.Add("₱200 Minor Repairs:  ");
            cbSelect5.Items.Add("₱250 Motor/Folding Repair:");
            cbSelect5.Items.Add("₱300 Professional Replacement: ");
    
            cbSelect6.Items.Add("₱400 Fiberglass Replacement Bumper: ");
            cbSelect6.Items.Add("₱600 Casa/Dealer Replacement: ");

            cbSelect7.Items.Add("₱180 Small (Sedan/Hatchback):");
            cbSelect7.Items.Add("₱350 Medium/Large (SUV/Pick-up):");
            cbSelect7.Items.Add("₱900 Snow Foam/Detailer Wash:");
            cbSelect7.Items.Add("₱400 Engine Wash: ");
            cbSelect7.Items.Add("₱350 Under Chassis Wash:");
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            var GOTOPAYMENT = new Form2();
            GOTOPAYMENT.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
