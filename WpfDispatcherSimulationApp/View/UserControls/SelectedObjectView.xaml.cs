using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.AccessControl;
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
    public partial class SelectedObjectView : UserControl
    {
        //Incident Handling
        public event EventHandler? SelectedIncidentTextChanged;
        TextBlock? textBlock;

        //Importent Station and Unit Handling
        SelectableListObject? oldSelectedObject;


        public SelectedObjectView()
        {
            InitializeComponent();
        }


        //Constructor for Incidents viewer
        public SelectedObjectView(TextBlock textBlock)
        {
            InitializeComponent();
            this.textBlock = textBlock;
        }


        public void selectObject(SelectableListObject currentSelectedObject)
        {
            if (oldSelectedObject == currentSelectedObject) return;
            if (oldSelectedObject != null && oldSelectedObject != currentSelectedObject) oldSelectedObject.unselect();
            nonselected_Text.Visibility = Visibility.Hidden;

            icon.Source = currentSelectedObject.icon.Source;

            if (textBlock != null){
                textBlock.Text = currentSelectedObject.unitname.Text;
                SelectedIncidentTextChanged?.Invoke(currentSelectedObject, EventArgs.Empty);
            }
            

            objectName.Text = currentSelectedObject.unitname.Text;

            oldSelectedObject = currentSelectedObject;
        }
    }
}
