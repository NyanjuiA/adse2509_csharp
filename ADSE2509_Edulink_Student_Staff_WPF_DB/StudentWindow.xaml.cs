using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ADSE2509_Edulink_Student_Staff_WPF_DB
{
    /// <summary>
    /// Interaction logic for StudentWindow.xaml
    /// </summary>
    public partial class StudentWindow : Window
    {
        public StudentViewModel ViewModel { get; set; }
        public StudentWindow()
        {
            InitializeComponent();
            ViewModel = new StudentViewModel();
            DataContext = ViewModel;
        }

        // Event handling code for the UI buttons
        private void btnRefresh_Click(object sender, RoutedEventArgs e) => ViewModel.LoadData();
        private void btnNew_Click(object sender, RoutedEventArgs e) => ViewModel.PrepareNewStudent();
        private void btnAdd_Click(object sender, RoutedEventArgs e) => ViewModel.AddStudent();
        private void btnUpdate_Click(object sender, RoutedEventArgs e) => ViewModel.UpdateStudent();
        private void btnDelete_Click(object sender, RoutedEventArgs e) => ViewModel.DeleteStudent();
        private void btnFirst_Click(object sender, RoutedEventArgs e) => ViewModel.First();
        private void btnPrevious_Click(object sender, RoutedEventArgs e) => ViewModel.Previous();
        private void btnNext_Click(object sender, RoutedEventArgs e) => ViewModel.Next();
        private void btnLast_Click(object sender, RoutedEventArgs e) => ViewModel.Last();
    }
}
