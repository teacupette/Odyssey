using Project.Core;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfDispatcherSimulationApp.View.UserControls
{
    /// <summary>
    /// Interaction logic for IncidentControlPanel.xaml
    /// </summary>
    public partial class IncidentControlPanel : UserControl
    {
        private DataIncident? incident;
        public IncidentControlPanel()
        {
            InitializeComponent();
            InputEnabled(false);
            this.Visibility = Visibility.Hidden;
        }

        private void InputEnabled(bool isOn)
        {
            EmergencyTypeComboBox.IsEnabled = isOn;
            PriorityComboBox.IsEnabled = isOn;
            DescriptionTextBox.IsEnabled = isOn;
            CheckAndSaveButton.IsEnabled = isOn;
        }

        public void ChangeIncident(DataIncident dataIncident)
        {
            incident = dataIncident;
            InputEnabled(true);
            this.Visibility = Visibility.Visible;

            if (incident.typeGuess == null || incident.priorityGuess == null || incident.description == "") 
            {
                EmergencyTypeComboBox.SelectedIndex = 0;
                PriorityComboBox.SelectedIndex = 0;
                DescriptionTextBox.Text = String.Empty;
                return; 
            }


            EmergencyTypeComboBox.SelectedIndex = ((int)incident.typeGuess + 1);
            PriorityComboBox.SelectedIndex = ((int)incident.priorityGuess + 1);
            DescriptionTextBox.Text = incident.description;
        }

        private void SaveNote_Click(object sender, RoutedEventArgs e)
        {
            string emergencyType = GetSelectedValue(EmergencyTypeComboBox);
            string priority = GetSelectedValue(PriorityComboBox);
            string description = DescriptionTextBox.Text.Trim();

            if (emergencyType == null)
            {
                MessageBox.Show(
                    "Please choose an emergency type.",
                    "Missing information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                EmergencyTypeComboBox.Focus();
                return;
            }

            if (priority == null)
            {
                MessageBox.Show(
                    "Please choose a priority.",
                    "Missing information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                PriorityComboBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Please enter a description.",
                    "Missing information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                DescriptionTextBox.Focus();
                return;
            }

            incident.typeGuess = (IncidentType)(EmergencyTypeComboBox.SelectedIndex-1);
            incident.priorityGuess = (IncidentPriority)(PriorityComboBox.SelectedIndex - 1);
            incident.description = DescriptionTextBox.Text;


            // TODO: Save these values to your model, database, or file.
            MessageBox.Show(
                $"Incident note saved.\n\nType: {emergencyType}\nPriority: {priority}\nDescription: {description}",
                "Saved",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private static string GetSelectedValue(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem item &&
                item.Content is string value &&
                !value.StartsWith("Choose"))
            {
                return value;
            }

            return null;
        }
    }
}
