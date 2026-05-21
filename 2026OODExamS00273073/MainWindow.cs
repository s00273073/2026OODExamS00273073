using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using _2026OODExamS00273073.Data;

namespace _2026OODExamS00273073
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

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Query DB for all members, ordered by Surname, and display in MembersListBox
            using (var db = new ClubData())
            {
                var displayList = db.Members
                    .OrderBy(m => m.Surname)
                    .Select(m => m.Surname + ", " + m.FirstName + " \u2013 " + m.ContactNumber)
                    .ToList();

               // MembersListBox.ItemsSource = displayList;
            }
        }

        private void AddSessionButton_Click(object sender, RoutedEventArgs e)
        {
            // Open the AddNewSession window as a modal dialog.
            var addWindow = new AddNewSession();
            addWindow.Owner = this;
            addWindow.ShowDialog();
        }
    }
}
