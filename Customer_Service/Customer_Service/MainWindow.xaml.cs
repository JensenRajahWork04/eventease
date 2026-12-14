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

using System;
using System.IO; // Required for file operations
using System.Windows;

namespace Customer_Service
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Load the ASCII art as soon as the window opens
            ReadFromFile();
        }

        public void ReadFromFile()
        {
            // Relative path: searches the 'bin' folder where the .exe lives
            string path = "CyberBot Test.txt";

            try
            {
                if (File.Exists(path))
                {
                    AsciiDisplay.Text = File.ReadAllText(path);
                }
                else
                {
                    AsciiDisplay.Text = "ASCII Art File Not Found.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ASCII file: " + ex.Message);
            }
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            // Define the file name for the feedback log
            string path = "feedback.txt";

            try
            {
                string feedback = FeedbackInput.Text;

                // Validation to ensure the client actually typed something
                if (string.IsNullOrWhiteSpace(feedback))
                {
                    throw new Exception("Feedback cannot be empty!");
                }

                // AppendAllText creates the file if it doesn't exist 
                // and adds to it if it does.
                string logEntry = $"[{DateTime.Now}] {feedback}{Environment.NewLine}";
                File.AppendAllText(path, logEntry);

                MessageBox.Show("Feedback Submitted and saved to bin successfully!", "Success");
                FeedbackInput.Clear();
            }
            catch (IOException ioEx)
            {
                // Specifically catches errors if the file is open in another program
                MessageBox.Show("File Access Error: " + ioEx.Message);
            }
            catch (Exception ex)
            {
                // Catch-all for any other unexpected issues
                MessageBox.Show(ex.Message);
            }
        }
    }
}