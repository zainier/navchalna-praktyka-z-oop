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
            this.KeyPreview = true;
        }

        private void NumberBtn_Click(object sender, EventArgs e)
        {
            string buttonText = ((Button)sender).Text;
            AddNumberToDisplay(buttonText);
        }

        private void AddNumberToDisplay(string number)
        {
            if (isOperationSelected)
            {
                lblDisplay.Text = string.Empty;
                isOperationSelected = false;
            }

            lblDisplay.Text += number;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                string number = ((int)e.KeyCode - (int)Keys.D0).ToString();
                AddNumberToDisplay(number);
            }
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
