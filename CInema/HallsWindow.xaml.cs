using CInema.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;

namespace CInema
{
    public partial class HallsWindow : Window
    {
        CinemaContext db = new CinemaContext();

        ObservableCollection<Hall> halls = new ObservableCollection<Hall>();

        public HallsWindow()
        {
            InitializeComponent();

            db.Halls.Include(o => o.Sessions).Load();

            // Берём локальные данные EF (кэш) и превращаем в ObservableCollection
            halls = db.Halls.Local.ToObservableCollection();

            // Привязываем список заказов к элементу интерфейса
            OrdersList.ItemsSource = halls;

        }

        // Кнопка "Добавить заказ"
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Создаём новый заказ
            Hall o = new Hall();

            // Открываем окно добавления/редактирования заказа
            AddHallWindow w = new AddHallWindow();

            // Передаём объект заказа в DataContext (для привязки полей в XAML)
            w.DataContext = o;

            // Показываем окно как диалог и проверяем результат
            if (w.ShowDialog() == true)
            {
                // Добавляем заказ в коллекцию (UI обновится)
                halls.Add(o);

                // Сохраняем изменения в базу данных
                db.SaveChanges();
            }
        }

        // Обработка клика по заказу в списке (например, для редактирования)
        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {

            // Получаем заказ из DataContext элемента, по которому кликнули
            if ((sender as StackPanel).DataContext is Ticket o)
            {
                // Окно редактирования заказа
                AddHallWindow w = new AddHallWindow();

                // Передаём выбранный заказ в окно
                w.DataContext = o;

                // Открываем окно редактирования
                w.ShowDialog();

                // Сохраняем изменения после закрытия окна
                db.SaveChanges();
            }
        }
    }
}
