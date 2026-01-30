namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;
            return n * RecursiveFactorial(n - 1);
        }
        private void btnCalculateFactorial_Click(object sender, EventArgs e)
        {
            int number = int.Parse(txtInput.Text);
            int result = RecursiveFactorial(number);
            lblFactorialResult.Text = $"Factorial: {result}";
        }

        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return (n) + RecursiveSum(numbers, n - 1);
        }
        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            int[] numbers = txtInput.Text.Split(',').Select(int.Parse).ToArray();
            int result = RecursiveSum(numbers, numbers.Length - 1);
            lblSumResult.Text = $"Sum: {result}";
        }

        private void lblFactorialResult_Click(object sender, EventArgs e)
        {

        }
        public int RecursiveFibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return RecursiveFibonacci(n - 1) + RecursiveFibonacci(n - 2);
        }

        private void btnCalculateFibonacci_Click(object sender, EventArgs e)
        {
            int number = int.Parse(txtFibInput.Text);
            int result = RecursiveFibonacci(number);
            lblFibResult.Text = $"Fibonacci: {result}";
        }
        public double RecursivePower(double x, int n)
        {
            if (n == 0) return 1;
            return x * RecursivePower(x, n - 1);
        }

        private void btnCalculatePower_Click(object sender, EventArgs e)
        {
            double baseNum = double.Parse(txtBase.Text);
            int exponent = int.Parse(txtExponent.Text);
            double result = RecursivePower(baseNum, exponent);
            lblPowerResult.Text = $"Power: {result}";
        }

        private void txtInput2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


