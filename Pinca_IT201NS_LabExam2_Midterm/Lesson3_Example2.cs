namespace Pinca_IT201NS_LabExam2_Midterm;

public partial class Lesson3_Example2 : Form
{
    private int qty;
    private double price;
    private double discount_amt;
    private double discounted_amt;
    private double cash_rendered;
    private double change;

    public Lesson3_Example2()
    {
        InitializeComponent();
    }

    private void quantityTxtbox()
    {
        quantitytxtbox.Clear();
        quantitytxtbox.Focus();
    }

    private void quantity_price_Convert()
    {
        qty = Convert.ToInt32(quantitytxtbox.Text);
        price = Convert.ToDouble(pricetextbox.Text);
    }

    private void computation_Formula_and_DisplayData()
    {
        discounted_amt = (qty * price) - discount_amt;
        discounttxtbox.Text = discount_amt.ToString("n");
        discountedtxtbox.Text = discounted_amt.ToString("n");
    }

    public void price_item_TextValue(string itemname, string price)
    {
        itemnametxtbox.Text = itemname;
        pricetextbox.Text = price;
    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {
        price_item_TextValue("Combo Meal A", "89.50");
        quantityTxtbox();
    }

    private void pictureBox2_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name2lbl.Text, "101.50");
        quantityTxtbox();
    }

    private void pictureBox3_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name3lbl.Text, "100.50");
        quantityTxtbox();
    }

    private void pictureBox4_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name4lbl.Text, "111.50");
        quantityTxtbox();
    }

    private void pictureBox5_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name5lbl.Text, "120.50");
        quantityTxtbox();
    }

    private void pictureBox6_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name6lbl.Text, "90.50");
        quantityTxtbox();
    }

    private void pictureBox7_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name7lbl.Text, "101.50");
        quantityTxtbox();
    }

    private void pictureBox8_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name8lbl.Text, "123.50");
        quantityTxtbox();
    }

    private void pictureBox9_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name9lbl.Text, "188.00");
        quantityTxtbox();
    }

    private void pictureBox10_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name10lbl.Text, "680.50");
        quantityTxtbox();
    }

    private void pictureBox11_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name11lbl.Text, "199.50");
        quantityTxtbox();
    }

    private void pictureBox12_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name12lbl.Text, "99.00");
        quantityTxtbox();
    }

    private void pictureBox13_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name13lbl.Text, "190.50");
        quantityTxtbox();
    }

    private void pictureBox14_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name14lbl.Text, "121.50");
        quantityTxtbox();
    }

    private void pictureBox15_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name15lbl.Text, "599.50");
        quantityTxtbox();
    }

    private void pictureBox16_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name16lbl.Text, "91.50");
        quantityTxtbox();
    }

    private void pictureBox17_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name17lbl.Text, "81.50");
        quantityTxtbox();
    }

    private void pictureBox18_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name18lbl.Text, "71.50");
        quantityTxtbox();
    }

    private void pictureBox19_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name19lbl.Text, "211.50");
        quantityTxtbox();
    }

    private void pictureBox20_Click(object sender, EventArgs e)
    {
        price_item_TextValue(name20lbl.Text, "576.00");
        quantityTxtbox();
    }

    private void radioButton1_Click(object sender, EventArgs e)
    {
        try
        {
            quantity_price_Convert();
            discount_amt = (qty * price) * 0.30;
            computation_Formula_and_DisplayData();
            regularRbtn.Checked = false;
            EmployeeRdbtn.Checked = false;
            noTaxRdbtn.Checked = false;
        }
        catch (Exception)
        {
            MessageBox.Show("Input is invalid");
            quantityTxtbox();
        }
    }

    private void withDiscCardRbtn_Click(object sender, EventArgs e)
    {
        try
        {
            quantity_price_Convert();
            discount_amt = (qty * price) * 0.30;
            computation_Formula_and_DisplayData();
            regularRbtn.Checked = false;
            EmployeeRdbtn.Checked = false;
            noTaxRdbtn.Checked = false;
        }
        catch (Exception)
        {
            MessageBox.Show("Input is invalid");
            quantityTxtbox();
        }
    }

    private void EmployeeRdbtn_Click(object sender, EventArgs e)
    {
        try
        {
            quantity_price_Convert();
            discount_amt = (qty * price) * 0.15;
            computation_Formula_and_DisplayData();
            radioButton1.Checked = false;
            regularRbtn.Checked = false;
            noTaxRdbtn.Checked = false;
        }
        catch (Exception)
        {
            MessageBox.Show("Invalid data input in quantity");
            quantityTxtbox();
        }
    }

    private void noTaxRdbtn_Click(object sender, EventArgs e)
    {
        try
        {
            quantity_price_Convert();
            discount_amt = (qty * price) * 0;
            computation_Formula_and_DisplayData();
            radioButton1.Checked = false;
            regularRbtn.Checked = false;
            EmployeeRdbtn.Checked = false;
        }
        catch (Exception)
        {
            MessageBox.Show("Invalid data input in quantity");
            quantityTxtbox();
        }
    }

    private void button1_Click(object sender, EventArgs e)
    {
        double.TryParse(cashrenderedtxtbox.Text, out cash_rendered);
        change = cash_rendered - discounted_amt;
        changetxtbox.Text = Math.Round(change, 2).ToString(); //my own code cuz calculate need func
    }
}
