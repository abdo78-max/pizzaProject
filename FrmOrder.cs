using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pizzaproject
{
    public partial class FrmOrder : Form
    {
        public FrmOrder()
        {
            InitializeComponent();
        }
        private float updateSizePrice()
        {
            if(rbSmall.Checked)
            {
                return float.TryParse(rbSmall.Tag.ToString(), out float price) ? (float)price : 00.00f;
            }
            else if(rbmedium.Checked)
            {
                return float.TryParse(rbmedium.Tag.ToString(), out float price) ? (float)price : 00.00f;
            }
            else if(rblarge.Checked)
            {
                return float.TryParse(rblarge.Tag.ToString(), out float price) ? (float)price : 00.00f;
            }
            return 0.00f;
        }
        private float updateCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return float.TryParse(rbThinCrust.Tag.ToString(), out float price) ? (float)price : 00.00f;
            }
            else if (rbThickCrust.Checked)
            {
                return float.TryParse(rbThickCrust.Tag.ToString(), out float price) ? (float)price : 00.00f;
            }
            return 0.00f;
        }
        private float updateToppingsPrice()
        {
            float totalToppingsPrice = 0.00f;
            if (chkExtraCheese.Checked)
            {
                totalToppingsPrice += float.TryParse(chkExtraCheese.Tag.ToString(), out float price) ? price : 00.00f;
            }
            if (chkmushroom.Checked)
            {
                totalToppingsPrice += float.TryParse(chkmushroom.Tag.ToString(), out float price) ? price : 00.00f;
            }
            if (chkTomatos.Checked)
            {
                totalToppingsPrice += float.TryParse(chkTomatos.Tag.ToString(), out float price) ? price : 00.00f;
            }
            if (chkOnion.Checked)
            {
                totalToppingsPrice += float.TryParse(chkOnion.Tag.ToString(), out float price) ? price : 00.00f;
            }
            if (chkOlives.Checked)
            {
                totalToppingsPrice += float.TryParse(chkOlives.Tag.ToString(), out float price) ? price :00.00f;
            }
            if (chkGreenpeppers.Checked)
            {
                totalToppingsPrice += float.TryParse(chkGreenpeppers.Tag.ToString(), out float price) ? price : 00.00f;
            }
            return totalToppingsPrice;
        }
        private float calculateTotalPrice()
        {
            return updateSizePrice() + updateCrustPrice() + updateToppingsPrice();  
        }  
        private void lbSizeChanged(string size)
        {
            lbSize.Text = size;
        }
        private void lbpriceChanged(double price)
        {
            lbTotalPrice.Text = price.ToString("0.00");
        }
        private void lbWhereToEatChanged(string whereToEat)
        {
            lbWhereToEat.Text = whereToEat;
        }
        private void lbCrustTypeChanged(string crustType)
        {
            lbCrustType.Text = crustType;
        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {

            selectedSize();
        }

        private void rbmedium_CheckedChanged(object sender, EventArgs e)
        {
            selectedSize();
        }

        private void rblarge_CheckedChanged(object sender, EventArgs e)
        {
            selectedSize();
        }
        private void selectedSize()
        {
            double total = calculateTotalPrice();
            if (rbSmall.Checked)
            {
                lbSizeChanged("Small");
                lbpriceChanged(total);
            }
            else if (rbmedium.Checked)
            {
                lbSizeChanged("Medium");
                lbpriceChanged(total);
            }
            else if (rblarge.Checked)
            {
                lbSizeChanged("Large");
                lbpriceChanged(total);
            }
        }
        private void selectedCrust()
        {
            double total = calculateTotalPrice();
            if (rbThinCrust.Checked)
            {
                lbCrustTypeChanged("Thin Crust");
                lbpriceChanged(total);
            }
            else if (rbThickCrust.Checked)
            {
                lbCrustTypeChanged("Thick Crust");
                lbpriceChanged(total);
            }
        }
        private void selectedWhereToEat()
        {
            if (rbEatIn.Checked)
            {
                lbWhereToEatChanged("Eat In");
            }
            else if (rbEatOut.Checked)
            {
                lbWhereToEatChanged("Eat Out");
            }
        }
        private void rbthinCrust_CheckedChanged(object sender, EventArgs e)
        {
             selectedCrust();
        }
        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
             selectedCrust();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            selectedWhereToEat();
        }

        private void rbEatOut_CheckedChanged(object sender, EventArgs e)
        {
            selectedWhereToEat();
        }

        private void updateToppings()
        {
            double total = calculateTotalPrice();
            string selectedToppings = "";
            if (chkExtraCheese.Checked)
            {
                selectedToppings = "Extra Cheese";
            }
            if (chkmushroom.Checked)
            {
                selectedToppings += ",Mushroom";
            }
            if (chkTomatos.Checked)
            {
                selectedToppings += ",Tomatos";
            }
            if (chkOnion.Checked)
            {
                selectedToppings += ",Onion";
            }
            if (chkOlives.Checked)
            {
                selectedToppings += ",Olives";
            }
            if (chkGreenpeppers.Checked)
            {
                selectedToppings += ",Green Peppers";
            }
            if (selectedToppings.StartsWith(","))
            {
                selectedToppings = selectedToppings.Substring(1, selectedToppings.Length - 1).Trim();
            }
            if (selectedToppings == "")
            {
                lbToppings.Text = "noToppings";
            }
            else
            {
                lbToppings.Text = selectedToppings;
            }
            lbpriceChanged(total);
        }
        //private void updateToppings(double price, string topping)
        //{
        //    if(lbToppings.Text.Equals("noToppings"))
        //    {
        //        lbToppings.Text = topping;
        //    }
        //    else
        //    {
        //        lbToppings.Text += ", " + topping;
        //    }
        //    toppingsPrice += price;
        //    selectedSize();
        //    lbTotalPrice.Text = (basePrice).ToString("0.00");
        //}
        //private void removeToppings(double price,string topping)
        //{
        //    if(lbToppings.Text.Contains(topping))
        //    {
        //        List<string> toppingsList = new List<string>(lbToppings.Text.Split(new string[] { ", " }, StringSplitOptions.None));
        //        toppingsList.Remove(topping);
        //        lbToppings.Text = string.Join(", ", toppingsList);
        //        if(lbToppings.Text.Length == 0)
        //        {
        //            lbToppings.Text = "noToppings";
        //        }
        //        toppingsPrice -= price;
        //        selectedSize();
        //        lbTotalPrice.Text = (basePrice).ToString("0.00");
        //    }
        //}
        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            //if(chkExtraCheese.Checked)
            //{
            //    updateToppings(5.00, "Extra Cheese");
            //}
            //else
            //{
            //    removeToppings(5.00, "Extra Cheese");
            //}
            updateToppings();
        }

        private void chkmushroom_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkmushroom.Checked)
            //{
            //    updateToppings(5.00, "Mushroom");
            //}
            //else
            //{
            //    removeToppings(5.00, "Mushroom");
            //}
            updateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            //if(chkTomatos.Checked)
            //{
            //    updateToppings(5.00, "Tomatos");
            //}
            //else
            //{
            //    removeToppings(5.00, "Tomatos");
            //}
            updateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            //if(chkOnion.Checked)
            //{
            //    updateToppings(5.00, "Onion");
            //}
            //else
            //{
            //    removeToppings(5.00, "Onion");
            //}
            updateToppings();
        }

        private void chbOlives_CheckedChanged(object sender, EventArgs e)
        {
            //if(chkOlives.Checked)
            //{
            //    updateToppings(5.00, "Olives");
            //}
            //else
            //{
            //    removeToppings(5.00, "Olives");
            //}
            updateToppings();
        }

        private void chkGreenpeppers_CheckedChanged(object sender, EventArgs e)
        {
            //if(chkGreenpeppers.Checked)
            //{
            //    updateToppings(5.00, "Green Peppers");
            //}
            //else
            //{
            //    removeToppings(5.00, "Green Peppers");
            //}
            updateToppings();
        }
        private void disableControls()
        {
            gbsize.Enabled = false;
            gpcrust.Enabled = false;
            gbToppings.Enabled = false;
            gbWhereToEat.Enabled = false;
            btnOrderPizza.Enabled = false;
        }
        private void enableControls()
        {
            gbsize.Enabled = true;
            gpcrust.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            btnOrderPizza.Enabled = true;
        }
        private void createConfirmOrderMessageBox()
        { 
            if(MessageBox.Show("Confirm Order", "Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MessageBox.Show("Order Confirmed!", "Order Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                disableControls();

            }
            else
            {
                MessageBox.Show("Order Cancelled.", "Order Cancellation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private bool checkOrderDetails()
        {
            if (!rbThinCrust.Checked && !rbThickCrust.Checked)
            {
                MessageBox.Show("Please select a crust type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!rbSmall.Checked && !rbmedium.Checked && !rblarge.Checked)
            {
                MessageBox.Show("Please select a pizza size.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!rbEatIn.Checked && !rbEatOut.Checked)
            {
                MessageBox.Show("Please select where to eat.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (lbToppings.Text.Equals("noToppings"))
            {
                MessageBox.Show("Please select at least one topping.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void disableChecks()
        {
            rbThinCrust.Checked = true;
            rbThickCrust.Checked = false;
            rbSmall.Checked = false;
            rbmedium.Checked = true;
            rblarge.Checked = false;
            rbEatIn.Checked = true;
            rbEatOut.Checked = false;
            chkExtraCheese.Checked = false;
            chkGreenpeppers.Checked = false;
            chkmushroom.Checked = false;
            chkOnion.Checked = false;
            chkOlives.Checked = false;
            chkTomatos.Checked = false;
        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (checkOrderDetails())
            {
                createConfirmOrderMessageBox();
            }   
        }
        private void btnRestFrom_Click(object sender, EventArgs e)
        {
            enableControls();
            disableChecks();
        }
        private void viewOrderDetails()
        {
            selectedSize();
            selectedCrust();
            updateToppings();
            selectedWhereToEat();
            calculateTotalPrice();
        }
        private void FrmOrder_Load(object sender, EventArgs e)
        {
            viewOrderDetails();
        }
    }
}

