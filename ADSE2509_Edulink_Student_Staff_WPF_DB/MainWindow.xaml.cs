using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ADSE2509_Edulink_Student_Staff_WPF_DB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Code to handle the OpenStaff button's click event
        private void btnStaff_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var staffWindow = new StaffWindow { Owner = this };
                staffWindow.Show();
            }
            catch(System.Exception ex)
            {
                MessageBox.Show(
                    $"Opening the staff window failed.\n\n{ex}",
                    "Staff Window Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }
        // Code to handle the OpenStudent button's click event
        private void btnStudent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var studentWindow = new StudentWindow { Owner = this };
                studentWindow.Show();
            }
            catch(System.Exception ex)
            {
                MessageBox.Show(
                    $"Opening the student window failed.\n\n{ex}",
                    "Staff Window Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }
    }
}