using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kamulalu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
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

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int n1, n2, n3, n4, n5, n6, n7, sum;
            n1 = int.Parse(txtNum1.Text);
            n2 = int.Parse(txtNum2.Text);
            n3 = int.Parse(txtNum3.Text);
            n4 = int.Parse(txtNum3.Text);
            n5 = int.Parse(txtNum4.Text);
            n6 = int.Parse(txtNum5.Text);
            n7 = int.Parse(txtNum6.Text);
            sum = n1 + n2 + n3 + n4 + n5 + n6 + n7;
            txtTotal.Text = sum.ToString();
        }
    }
}
