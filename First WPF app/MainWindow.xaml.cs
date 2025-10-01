using System.Windows;

namespace First_WPF_app
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            double weight = double.Parse(txtWeight.Text);
            double height = double.Parse(txtHeight.Text) / 100;
            double bmi = weight / (height * height);

            lblBmi.Text = bmi.ToString("0.00");

            if (bmi < 18.5)
                lblResult.Text = "Underweight";
            else if (bmi < 25)
                lblResult.Text = "Normal";
            else if (bmi < 30)
                lblResult.Text = "Overweight";
            else
                lblResult.Text = "Obese";
        }
    }
}
