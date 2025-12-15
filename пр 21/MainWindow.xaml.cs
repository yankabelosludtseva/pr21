using System.Collections.Generic;
using System.Windows;
using пр_21.Classes;

namespace пр_21
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow init;
        public List<DocumentContext> AllDocuments = new DocumentContext().AllDocuments();
        public enum pages
        {
            main,
            add
        }
        public MainWindow()
        {
            InitializeComponent();
            init = this;
            OpenPages(pages.main);
        }
        public void OpenPages(pages _pages)
        {
            if (_pages == pages.main)
                frame.Navigate(new Pages.Main());
            else if (_pages == pages.add)
                frame.Navigate(new Pages.Add());

        }
    }
}
