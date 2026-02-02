using CInema.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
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

namespace CInema
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CinemaContext db = new CinemaContext();

        ObservableCollection<Film>? films = new ObservableCollection<Film>();
        public MainWindow()
        {
            InitializeComponent(); // Инициализация компонентов окна из XAML

            // Загружаем товары из БД в локальный кэш EF
            db.Films.Load();

            // Берём локальные данные EF как ObservableCollection для привязки к ListView/ListBox
            films = db.Films.Local.ToObservableCollection();

            // Привязываем список товаров к элементу интерфейса
            ProductsList.ItemsSource = films;
        }

        // Кнопка "Добавить товар"
        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            // Создаём новый объект товара
            Film p = new Film();

            // Открываем окно добавления/редактирования товара
            AddFilmWindow w = new AddFilmWindow();

            // Передаём товар в DataContext, чтобы окно работало с ним через привязку
            w.DataContext = p;

            // Показываем окно как модальное (пока оно открыто — главное окно недоступно)
            w.ShowDialog();

            // Если пользователь нажал "Сохранить" и окно вернуло DialogResult=true
            if (w.DialogResult == true)
            {
                // Добавляем новый товар в коллекцию (UI обновится автоматически)
                films.Add(p);

                // Сохраняем изменения в базу
                db.SaveChanges();
            }
        }

        // Обработка клика мыши по элементу "Редактировать" (например, иконка/панель в шаблоне)
        private void Edit_MouseDown(object sender, MouseButtonEventArgs e)
        {

            // Пытаемся получить товар из DataContext элемента, по которому кликнули
            if ((sender as StackPanel).DataContext is Film p)
            {
                // Открываем окно редактирования
                AddFilmWindow w = new AddFilmWindow();
                w.DataContext = p;
                w.ShowDialog();

                // После закрытия окна сохраняем изменения в БД
                db.SaveChanges();
            }
        }

        // Кнопка "Заказы" — открывает окно заказов
        private void Tickets_Click(object sender, RoutedEventArgs e)
        {
            HallsWindow w = new HallsWindow();
            w.ShowDialog();
        }

        // Поиск по товарам при изменении текста в поле поиска
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Если строка поиска пустая — показываем весь список
            if (txtSearch.Text == "")
            {
                ProductsList.ItemsSource = films;
            }

            // Фильтруем товары по имени/описанию/производителю без учёта регистра
            var list = films.Where(
                p => p.FilmName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)
                ).ToList();

            // Отображаем отфильтрованный список
            ProductsList.ItemsSource = list;
        }
    }
}