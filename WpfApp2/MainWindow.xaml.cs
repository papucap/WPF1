using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using WpfApp2;

namespace EvidenceKnih
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Book> books = new();

        public MainWindow()
        {
            InitializeComponent();
            BooksList.ItemsSource = books;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(YearBox.Text, out int year))
            {
                MessageBox.Show("Rok musí být číslo.");
                return;
            }

            books.Add(new Book
            {
                Title = TitleBox.Text,
                Author = AuthorBox.Text,
                Year = year
            });

            TitleBox.Text = AuthorBox.Text = YearBox.Text = "";
        }

        private void BooksList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (BooksList.SelectedItem is Book book)
            {
                DetailText.Text = $"Název: {book.Title}\nAutor: {book.Author}\nRok: {book.Year}";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string json = JsonSerializer.Serialize(books);
            File.WriteAllText("books.json", json);
            MessageBox.Show("Data uložena.");
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists("books.json")) return;

            string json = File.ReadAllText("books.json");
            var loaded = JsonSerializer.Deserialize<ObservableCollection<Book>>(json);

            books.Clear();
            foreach (var b in loaded)
                books.Add(b);
        }

        private void TitleBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}













