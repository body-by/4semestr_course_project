using lab4_5_wpf_.Pages;
using MyRecipies_DAL;
using System.Collections.ObjectModel;
using System.IO;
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

namespace lab4_5_wpf_
{   
    public static class UserSession
    {
        public static string Username { get; set; }
        public static string Role { get; set; }  // "Admin" или "User"
        public static bool IsAdmin => Role == "Admin";
        public static string BlackList { get; set; } = string.Empty;
    }

    public static class AppData
    {
        static AppData()
        {
            repo = Repository.Create(CS);

            AllRecipes = new ObservableCollection<Recipe>(AppData.repo.GetAllRecipes().Data);
            AllUsers = new ObservableCollection<User>(AppData.repo.GetAllUsers().Data);
            AllTags = new ObservableCollection<Tag>(AppData.repo.GetAllTags().Data);
            AllComments = new ObservableCollection<Comment>(AppData.repo.GetAllComments().Data);
            AllSteps = new ObservableCollection<Step>(AppData.repo.GetAllSteps().Data);
        }

        public static string CurrentLanguage { get; set; } = "en";

        private static string CS = @"Server=(localdb)\mssqllocaldb; Database=MyRecipeAppTest; Trusted_Connection=True;";
        public static IRepository repo;

        public static ObservableCollection<Recipe> AllRecipes { get; set; }
        public static ObservableCollection<User> AllUsers { get; set; }
        public static ObservableCollection<Tag> AllTags { get; set; }
        public static ObservableCollection<Comment> AllComments { get; set; }
        public static ObservableCollection<Step> AllSteps { get; set; }

        public static void SaveChanges()
        {
            AllRecipes = new ObservableCollection<Recipe>(AppData.repo.GetAllRecipes().Data);
            AllUsers = new ObservableCollection<User>(AppData.repo.GetAllUsers().Data);
            AllTags = new ObservableCollection<Tag>(AppData.repo.GetAllTags().Data);
            AllComments = new ObservableCollection<Comment>(AppData.repo.GetAllComments().Data);
            AllSteps = new ObservableCollection<Step>(AppData.repo.GetAllSteps().Data);
        }

    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage3(MainFrame));

            //курсор
            var cursorStream = new FileStream("D:\\concept-3_929c3ad285_VSTHEMES-ORG\\light/arrow.cur", FileMode.Open);
            this.Cursor = new Cursor(cursorStream);
            cursorStream.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}