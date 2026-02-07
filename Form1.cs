using System.Text;

namespace Calculator
{
   
    public partial class Form1 : Form
    {
        static StringBuilder historyString = new StringBuilder();
        // Boolean values used to track when to calculate user input
        bool hasNum1 = false;
        bool hasNum2 = false;
        bool hasOperator = false;
        bool hasOperator2 = false;
        // Holds current values
        StringBuilder stringBuilder = new StringBuilder();
        double total = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // ALl my number btns come here when clicked
        private void NumberButton_Click(object sender, EventArgs e)
        {
            // cast sender object to Button object
            Button clickedButton = (Button)sender;
            tbCalculate.Text = tbCalculate.Text + clickedButton.Text;
        }
        double? firstValue = null;
        string currentOperator = "";
        private void OperatorBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (!string.IsNullOrEmpty(tbCalculate.Text))
            {
                if (firstValue == null)
                {
                    // First number entered ->store it
                    firstValue = double.Parse(tbCalculate.Text);
                }
                else
                {
                    // We already have a first number, so calculate result
                    double secondValue = double.Parse(tbCalculate.Text);
                    PerformCalculation(secondValue);
                }

                currentOperator = btn.Text;
                tbCalculate.Clear(); // Clear input for the next number
                historyString.Append(" " + currentOperator + " ");
                tbHistory.Text = historyString.ToString();
            }

        }
        private void PerformCalculation(double secondValue)
        {
            ICalculator calculator = new MyMath();
            try
            {
            switch (currentOperator)
            {
                case "+": firstValue = calculator.Add(firstValue.Value, secondValue); break;
                case "-": firstValue = calculator.Subtract(firstValue.Value, secondValue); break;
                case "X": firstValue = calculator.Multiply(firstValue.Value, secondValue); break;
                case "\\": firstValue = calculator.Divide(firstValue.Value, secondValue); break;
            }
            tbResults.Text = firstValue.ToString();

            }
            catch(Exception e) 
            {
                MessageBox.Show(e.Message);
                tbHistory.Clear();
                tbCalculate.Clear();
                tbResults.Clear();

                firstValue = null;
                currentOperator = "";
                historyString.Clear();
                total = 0;

                hasNum1 = false;
                hasNum2 = false;
                hasOperator = false;
                hasOperator2 = false;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbHistory.Clear();
            tbCalculate.Clear();
            tbResults.Clear();
                    
            firstValue = null;
            currentOperator = "";
            historyString.Clear();
            total = 0; 

            hasNum1 = false;
            hasNum2 = false;
            hasOperator = false;
            hasOperator2 = false;

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (tbCalculate.Text.Length > 0)
            {
                int length = tbCalculate.Text.Length;
                tbCalculate.Text = tbCalculate.Text.Remove(length - 1);
            }

        }

        private void EqualBtn_Clicked(object sender, EventArgs e)
        {
            if (firstValue != null && !string.IsNullOrEmpty(tbCalculate.Text))
            {
                double secondValue = double.Parse(tbCalculate.Text);

                PerformCalculation(secondValue);

                historyString.Append(" = " + firstValue.ToString());
                tbHistory.Text = historyString.ToString();

                firstValue = null;
                currentOperator = "";
                tbCalculate.Clear();
            }
        }           

        private void button19_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

       
        private void tbCalculate_TextChanged(object sender, EventArgs e)
        {
            if(tbCalculate.Text.Length > 0)
            {
                string s = tbCalculate.Text;
                historyString.Append(s[s.Length - 1]);
                tbHistory.Text = historyString.ToString();
            }
           
        }
    }
}
