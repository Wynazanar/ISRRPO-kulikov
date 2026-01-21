using System.Windows;

namespace EmploymentBureau
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ApplicationViewModel();
        }

        private void setFilters(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as ApplicationViewModel;
            if (vm == null)
                return;

            vm.ApplyFilters(
                vacancyBox.Text,
                qualificationBox.Text,
                experienceBox.Text,
                salaryBox.Text,
                socialInsuranceBox.Text,
                vacationDurationBox.Text
            );
        }
    }
}
