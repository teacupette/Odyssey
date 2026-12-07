using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;


namespace WpfDispatcherSimulationApp.View.UserControls
{
    /// <summary>
    /// Interaction logic for SelectableListObject.xaml
    /// </summary>
    /// 
    public partial class SelectableListObjectUniq<T> : SelectableListObject
    {
        private static SelectedObjectView? selectedObjectViewer;

        public SelectableListObjectUniq(string name, string iconPath) : base(name, iconPath, selectedObjectViewer)
        {

        }

        public static void setObjectViewer(SelectedObjectView ObjectViewer)
        {
            selectedObjectViewer = ObjectViewer;
        }
    }

    public partial class SelectableListObject : UserControl
    {

        
        private SelectedObjectView selectedObjectViewer;


        public SelectableListObject(string name, string iconPath, SelectedObjectView selectedObjectViewer)
        {
            InitializeComponent();
            unitname.Text = name;
            this.selectedObjectViewer = selectedObjectViewer;
            changeIcon(iconPath);
        }


       
        private void selectObjectButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedObjectViewer == null)
            {
                throw new Exception("SelectedObjectViewer is not set. Please set it before using this method.");
            }


            selectButton.Background = new SolidColorBrush(Color.FromRgb(0xBE, 0xE6, 0xFD));
            selectButton.BorderBrush = new SolidColorBrush(Color.FromRgb(0x3C, 0x7F, 0xB1));


            selectedObjectViewer.selectObject(this);
        }

        public void unselect()
        {
            selectButton.ClearValue(Control.BackgroundProperty);
            selectButton.ClearValue(Control.BorderBrushProperty);
        }



        //Made with AI (Because I had a lot of problems with Loading Assets and Paths)
        public void changeIcon(string iconPath)
        {
            string fullPackUri = $"pack://application:,,,/Assets/{iconPath}";

            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(fullPackUri, UriKind.Absolute);

            RenderOptions.SetBitmapScalingMode(bitmap, BitmapScalingMode.NearestNeighbor);

            bitmap.EndInit();

            icon.Source = bitmap;
        }
    }
}


