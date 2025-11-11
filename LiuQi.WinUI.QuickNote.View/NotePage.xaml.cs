using LiuQi.WinUI.QuickNote.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace LiuQi.WinUI.QuickNote.View
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class NotePage : Page
    {
        public Note Note { get; set; }

        public NotePage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Note note)
            {
                Note = note;
            }
            else
            {
                Note = new Note();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            await Note.SaveAsync();
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            await Note.DeleteAsync();
            // ¡ý Add this. ¡ý
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            // ¡ü Add this. ¡ü
        }
    }
}
