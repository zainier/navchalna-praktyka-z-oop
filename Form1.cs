using System.Globalization;

namespace WindowsForms
{
    public partial class Form1 : Form
    {
        private double firstNumber;
        private string operation = string.Empty;
        private bool isOperationSelected;

        public Form1()
        {
            InitializeComponent();
        }

        private void NumberBtn_Click(object sender, EventArgs e)
        {
            string buttonText = ((Button)sender).Text;

            if (isOperationSelected)
            {
                lblDisplay.Text = string.Empty;
                isOperationSelected = false;
            }

            lblDisplay.Text += buttonText;
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            SelectOperation("+");
        }

        private void SubtractBtn_Click(object sender, EventArgs e)
        {
            SelectOperation("-");
        }

        private void MultiplyBtn_Click(object sender, EventArgs e)
        {
            SelectOperation("*");
        }

        private void DivideBtn_Click(object sender, EventArgs e)
        {
            SelectOperation("/");
        }

        private void SelectOperation(string selectedOperation)
        {
            firstNumber = double.Parse(lblDisplay.Text, CultureInfo.InvariantCulture);
            operation = selectedOperation;
            isOperationSelected = true;
        }

        private void EqualsBtn_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(lblDisplay.Text, CultureInfo.InvariantCulture);
            double result;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber == 0)
                    {
                        lblDisplay.Text = "Помилка: ділення на нуль";
                        return;
                    }

                    result = firstNumber / secondNumber;
                    break;
                default:
                    return;
            }

            lblDisplay.Text = result.ToString(CultureInfo.InvariantCulture);
        }
    }
}
