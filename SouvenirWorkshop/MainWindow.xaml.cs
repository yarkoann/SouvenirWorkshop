using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using SouvenirWorkshop.Models;
using IO = System.IO;
using System.Diagnostics;
using System.Text.Unicode;


namespace SouvenirWorkshop
{
    public partial class MainWindow : Window
    {
        private Workshop workshop;
        private string dataFilePath;
        private SouvenirOrder editingOrder = null;

        public MainWindow()
        {
            InitializeComponent();

            dataFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "workshop_data.json");

            LoadDefaultMaterials();
            AutoLoadData();
            UpdateOrderList();
        }

        //данные
        private void LoadDefaultMaterials()
        {
            workshop = new Workshop();
            workshop.Materials.Add(new Material("Дерево (150 руб)", 150));
            workshop.Materials.Add(new Material("Фарфор (300 руб)", 300));
            workshop.Materials.Add(new Material("Ткань (80 руб)", 80));
            workshop.Materials.Add(new Material("Стекло (200 руб)", 200));
            workshop.Materials.Add(new Material("Металл (400 руб)", 400));

            MaterialCombo.ItemsSource = workshop.Materials;
            MaterialCombo.DisplayMemberPath = "Name";
            MaterialCombo.SelectedIndex = 0;
            DeadlinePicker.SelectedDate = DateTime.Now.AddDays(7);
        }

        //автозагрузка
        private void AutoLoadData()
        {
            try
            {
                if (System.IO.File.Exists(dataFilePath))
                {
                    StatusText.Text = "Загрузка данных...";
                    workshop = Workshop.LoadFromFile(dataFilePath);

                    StatusText.Text = $"Загружено {workshop.Orders.Count} заказов";


                    if (workshop.Materials == null || workshop.Materials.Count == 0)
                    {
                        workshop.Materials = new System.Collections.Generic.List<Material>();
                        workshop.Materials.Add(new Material("Дерево", 150));
                        workshop.Materials.Add(new Material("Фарфор", 300));
                        workshop.Materials.Add(new Material("Ткань", 80));
                        workshop.Materials.Add(new Material("Стекло", 200));
                        workshop.Materials.Add(new Material("Металл", 400));
                    }

                    MaterialCombo.ItemsSource = workshop.Materials;
                    MaterialCombo.SelectedIndex = 0;
                }
                else
                {
                    StatusText.Text = "Нет сохранённых данных. Создайте первый заказ.";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка загрузки данных";
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n\nБудут загружены материалы по умолчанию.",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        //добавлен
        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка имени
                if (string.IsNullOrWhiteSpace(ClientNameBox.Text))
                {
                    MessageBox.Show("Введите имя клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка телефона
                if (string.IsNullOrWhiteSpace(ClientPhoneBox.Text))
                {
                    MessageBox.Show("Введите телефон клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем имя ДО проверок
                string name = ClientNameBox.Text;

                // Обработка телефона - берём только последние 10 цифр
                string phoneDigits = "";
                foreach (char c in ClientPhoneBox.Text)
                {
                    if (char.IsDigit(c))
                        phoneDigits += c;
                }

                // Берём последние 10 цифр
                if (phoneDigits.Length >= 10)
                {
                    phoneDigits = phoneDigits.Substring(phoneDigits.Length - 10);
                }

                // Проверяем, что ровно 10 цифр
                if (phoneDigits.Length != 10)
                {
                    MessageBox.Show("Введите корректный номер телефона!\n\n" +
                                   "Номер должен содержать 10 цифр.\n" +
                                   "Пример: 9991234567",
                                   "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string phone = "+7" + phoneDigits;
                var material = MaterialCombo.SelectedItem as Material;

                if (material == null)
                {
                    MessageBox.Show("Выберите материал!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int quantity = int.Parse(QuantityBox.Text);

                // Проверка: количество должно быть больше 0
                if (quantity <= 0)
                {
                    MessageBox.Show("Количество должно быть больше 0!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal workPrice = decimal.Parse(WorkPriceBox.Text);

                // Проверка: цена работы не может быть отрицательной
                if (workPrice < 0)
                {
                    MessageBox.Show("Цена работы не может быть отрицательной!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime deadline = DeadlinePicker.SelectedDate ?? DateTime.Now.AddDays(7);


                var client = new Client(name, phone);
                int newNumber = workshop.Orders.Count + 1;
                var order = new SouvenirOrder(newNumber, client, deadline, material, quantity, workPrice);
                workshop.AddOrder(order);

                UpdateOrderList();
                ClearInputs();

                workshop.SaveToFile(dataFilePath);

                StatusText.Text = $"Заказ №{newNumber} добавлен и сохранён";
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода чисел (количество и цена)", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        //обнов статус
        private void UpdateOrderList()
        {
            OrdersListBox.Items.Clear();

            if (workshop == null || workshop.Orders == null || workshop.Orders.Count == 0)
            {
                OrdersListBox.Items.Add("Нет заказов. Добавьте первый заказ!");
                return;
            }

            foreach (var order in workshop.Orders)
            {
                if (order == null) continue;

                string statusSymbol = "";
                if (order.Status == "Новый")
                    statusSymbol = "🔵";
                else if (order.Status == "В работе")
                    statusSymbol = "⭕";
                else if (order.Status == "Готов")
                    statusSymbol = "✅";
                else if (order.Status == "Удалить")
                    statusSymbol = "🗑️";

                string clientInfo = order.Client?.GetInfo() ?? "Не указан";
                string materialName = order.Material?.Name ?? "Не указан";
                decimal cost = order.CalculateCost();

                // ВЕРТИКАЛЬНЫЙ контейнер для двух строк
                var mainPanel = new StackPanel() { Margin = new Thickness(5) };

                // СТРОКА 1: статус, номер, клиент, телефон, материал, количество
                var line1Text = new TextBlock()
                {
                    Text = $"{statusSymbol} Заказ №{order.OrderNumber} | {clientInfo} | {materialName} x{order.Quantity}",
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };

                // СТРОКА 2: стоимость, срок, статус + кнопки
                var line2Panel = new StackPanel() { Orientation = Orientation.Horizontal };

                var infoText = new TextBlock()
                {
                    Text = $"Стоимость: {cost:N0} руб. | Срок: {order.Deadline:dd.MM.yyyy} | Статус: {order.Status}",
                    FontSize = 12,
                    Foreground = System.Windows.Media.Brushes.Gray,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0)
                };

                line2Panel.Children.Add(infoText);

                // Кнопка "В работу"
                if (order.Status != "Готов" && order.Status != "В работе")
                {
                    var workButton = new Button()
                    {
                        Content = "В работу",
                        Width = 70,
                        Height = 25,
                        Margin = new Thickness(2),
                        Background = System.Windows.Media.Brushes.LightYellow,
                        Tag = order
                    };
                    workButton.Click += (s, e) =>
                    {
                        var ord = (s as Button).Tag as SouvenirOrder;
                        if (ord != null && ord.Status != "В работе")
                        {
                            ord.Status = "В работе";
                            UpdateOrderList();
                            workshop.SaveToFile(dataFilePath);
                            StatusText.Text = $"⭕ Заказ №{ord.OrderNumber} - В работе";
                        }
                    };
                    line2Panel.Children.Add(workButton);
                }

                // Кнопка "Готов"
                if (order.Status != "Готов")
                {
                    var readyButton = new Button()
                    {
                        Content = "Готов",
                        Width = 60,
                        Height = 25,
                        Margin = new Thickness(2),
                        Background = System.Windows.Media.Brushes.LightGreen,
                        Tag = order
                    };
                    readyButton.Click += (s, e) =>
                    {
                        var ord = (s as Button).Tag as SouvenirOrder;
                        if (ord != null && ord.Status != "Готов")
                        {
                            ord.Status = "Готов";
                            UpdateOrderList();
                            workshop.SaveToFile(dataFilePath);
                            StatusText.Text = $"Заказ №{ord.OrderNumber} - Готов";
                        }
                    };
                    line2Panel.Children.Add(readyButton);
                }

                // Кнопка удаления
                var deleteButton = new Button()
                {
                    Content = "🗑️",
                    Width = 35,
                    Height = 25,
                    Margin = new Thickness(2),
                    Background = System.Windows.Media.Brushes.LightCoral,
                    Tag = order,
                    ToolTip = "Удалить заказ"
                };
                deleteButton.Click += (s, e) =>
                {
                    var ord = (s as Button).Tag as SouvenirOrder;
                    if (ord != null)
                    {
                        var result = MessageBox.Show($"Удалить заказ №{ord.OrderNumber}?\n\nКлиент: {ord.Client?.Name}",
                                                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (result == MessageBoxResult.Yes)
                        {
                            workshop.Orders.Remove(ord);
                            UpdateOrderList();
                            workshop.SaveToFile(dataFilePath);
                            StatusText.Text = $"Заказ №{ord.OrderNumber} удалён";
                        }
                    }
                };
                line2Panel.Children.Add(deleteButton);

                // Добавляем строки в главную панель
                mainPanel.Children.Add(line1Text);
                mainPanel.Children.Add(line2Panel);

                var listBoxItem = new ListBoxItem()
                {
                    Content = mainPanel,
                    Tag = order,
                    Padding = new Thickness(5),
                    Margin = new Thickness(0, 2, 0, 2),
                    BorderBrush = System.Windows.Media.Brushes.LightGray,
                    BorderThickness = new Thickness(0, 0, 0, 1)
                };

                OrdersListBox.Items.Add(listBoxItem);
            }
        }
        //вывод сохранения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (workshop == null)
                {
                    MessageBox.Show("Нет данных для сохранения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                workshop.SaveToFile(dataFilePath);
                StatusText.Text = $"Сохранено {workshop.Orders.Count} заказов";
                MessageBox.Show($"Сохранено {workshop.Orders.Count} заказов!\n\nПуть: {dataFilePath}",
                              "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        //очистка списка
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить ВСЕ заказы?", "Подтверждение",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (workshop != null && workshop.Orders != null)
                {
                    workshop.Orders.Clear();
                    UpdateOrderList();
                    workshop.SaveToFile(dataFilePath);
                    StatusText.Text = "Все заказы удалены";
                }
            }
        }

        //очистка и ввод баз
        private void ClearInputs()
        {
            ClientNameBox.Clear();
            ClientPhoneBox.Clear();
            QuantityBox.Text = "1";
            WorkPriceBox.Text = "500";
            MaterialCombo.SelectedIndex = 0;
            DeadlinePicker.SelectedDate = DateTime.Now.AddDays(7);
        }

        // вспомогательный метод для поиска родительского элемента определённого типа
        private static T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null)
            {
                if (child is T parent)
                    return parent;
                child = VisualTreeHelper.GetParent(child);
            }
            return null;
        }

        private void OrdersListBox_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Получаем элемент под курсором
            var listBoxItem = FindVisualParent<ListBoxItem>(e.OriginalSource as DependencyObject);

            if (listBoxItem != null)
            {
                listBoxItem.IsSelected = true;
                OrdersListBox.SelectedItem = listBoxItem;

                if (listBoxItem.Tag is SouvenirOrder order)
                {
                    OrdersListBox.Tag = order;
                }
            }
        }

        //смена статуса - новый
        private void SetStatusNew_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersListBox.Tag is SouvenirOrder order)
            {
                order.Status = "Новый";
                UpdateOrderList();
                workshop.SaveToFile(dataFilePath); // Автосохранение
                StatusText.Text = $"✅ Статус заказа №{order.OrderNumber} изменён на 'Новый'";
            }
        }

        //смена статуса - в работе
        private void SetStatusWork_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersListBox.Tag is SouvenirOrder order)
            {
                order.Status = "В работе";
                UpdateOrderList();
                workshop.SaveToFile(dataFilePath);
                StatusText.Text = $"🟡 Статус заказа №{order.OrderNumber} изменён на 'В работе'";
            }
        }

        //смена статуса - готов
        private void SetStatusReady_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersListBox.Tag is SouvenirOrder order)
            {
                order.Status = "Готов";
                UpdateOrderList();
                workshop.SaveToFile(dataFilePath);
                StatusText.Text = $"✅ Статус заказа №{order.OrderNumber} изменён на 'Готов'";
            }
        }

        // смена статуса - удалить
        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersListBox.Tag is SouvenirOrder order)
            {
                var result = MessageBox.Show($"Удалить заказ №{order.OrderNumber}?\n\n" +
                                            $"Клиент: {order.Client?.Name}\n" +
                                            $"Материал: {order.Material?.Name} x{order.Quantity}\n" +
                                            $"Стоимость: {order.CalculateCost():N0} руб.",
                                            "Подтверждение удаления",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    workshop.Orders.Remove(order);
                    UpdateOrderList();
                    workshop.SaveToFile(dataFilePath);
                    StatusText.Text = $"Заказ №{order.OrderNumber} удалён";
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите заказ для удаления!", "Внимание",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        //ТЕЛЕФОН

        // ввод только цифр
        private void ClientPhoneBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Проверяем, что вводятся только цифры
            if (!System.Text.RegularExpressions.Regex.IsMatch(e.Text, @"^\d+$"))
            {
                e.Handled = true; // Запрещаем ввод
            }
        }

        // Разреш клавиши управления
        private void ClientPhoneBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Left ||
                e.Key == Key.Right || e.Key == Key.Tab || e.Key == Key.Enter)
            {
                return; // Разрешаем
            }
        }


        //  +7XXXXXXXXXX
        private void ClientPhoneBox_LostFocus(object sender, RoutedEventArgs e)
        {
            string text = ClientPhoneBox.Text;
            string digits = "";

            // Собираем только цифры
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                    digits += c;
            }

            // Если ровно 10 цифр - форматируем как +7XXXXXXXXXX
            if (digits.Length == 10)
            {
                ClientPhoneBox.Text = $"+7{digits}";
            }

            // Если меньше 10 - оставляем как есть (пользователь увидит ошибку при добавлении)
        }

        private void EditClientPhoneBox_LostFocus(object sender, RoutedEventArgs e)
        {
            string text = EditClientPhoneBox.Text;
            string digits = "";

            foreach (char c in text)
            {
                if (char.IsDigit(c))
                    digits += c;
            }

            if (digits.Length == 10)
            {
                EditClientPhoneBox.Text = digits;  // Показываем только цифры
            }
        }



        // РЕДАКТ
        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранный заказ
            SouvenirOrder order = null;

            if (OrdersListBox.SelectedItem is ListBoxItem listItem && listItem.Tag is SouvenirOrder itemOrder)
                order = itemOrder;
            else if (OrdersListBox.SelectedItem is SouvenirOrder directOrder)
                order = directOrder;
            else if (OrdersListBox.Tag is SouvenirOrder tagOrder)
                order = tagOrder;

            if (order == null)
            {
                MessageBox.Show("Сначала выберите заказ для редактирования!", "Внимание",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверяем статус
            if (order.Status == "Готов")
            {
                MessageBox.Show("Нельзя редактировать выполненный заказ!", "Предупреждение",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            editingOrder = order;  // ← ВАЖНО! Сохраняем заказ

            // Заполняем поля
            EditClientNameBox.Text = order.Client?.Name ?? "";

            // Телефон: показываем только 10 цифр (без +7)
            string phone = order.Client?.Phone ?? "";
            string digits = "";
            foreach (char c in phone)
            {
                if (char.IsDigit(c))
                    digits += c;
            }
            // Берём последние 10 цифр
            if (digits.Length >= 10)
            {
                digits = digits.Substring(digits.Length - 10);
            }
            EditClientPhoneBox.Text = digits;

            EditQuantityBox.Text = order.Quantity.ToString();
            EditWorkPriceBox.Text = order.WorkPrice.ToString();
            EditDeadlinePicker.SelectedDate = order.Deadline;

            // Материалы
            EditMaterialCombo.ItemsSource = workshop.Materials;
            EditMaterialCombo.DisplayMemberPath = "Name";
            EditMaterialCombo.SelectedItem = order.Material;

            EditStatusText.Text = "";

            // Показываем диалог
            Overlay.Visibility = Visibility.Visible;
            EditDialog.Visibility = Visibility.Visible;
        }

        // сохран редактирования
        private void SaveEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, есть ли заказ
                if (editingOrder == null)
                {
                    EditStatusText.Text = "Ошибка: заказ не выбран";
                    return;
                }

                // Проверяем имя
                if (string.IsNullOrWhiteSpace(EditClientNameBox.Text))
                {
                    EditStatusText.Text = "Введите имя клиента!";
                    return;
                }

                // Проверка телефона (только 10 цифр)
                string phoneDigits = "";
                foreach (char c in EditClientPhoneBox.Text)
                {
                    if (char.IsDigit(c))
                        phoneDigits += c;
                }

                // Проверяем, что ровно 10 цифр
                if (phoneDigits.Length != 10)
                {
                    EditStatusText.Text = "Введите 10 цифр телефона (без +7)!";
                    return;
                }

                // Проверяем материал
                if (EditMaterialCombo.SelectedItem == null)
                {
                    EditStatusText.Text = "Выберите материал!";
                    return;
                }
                Material material = EditMaterialCombo.SelectedItem as Material;

                // Проверяем количество
                if (!int.TryParse(EditQuantityBox.Text, out int quantity) || quantity <= 0)
                {
                    EditStatusText.Text = "Количество должно быть больше 0!";
                    return;
                }

                // Проверяем цену работы
                if (!decimal.TryParse(EditWorkPriceBox.Text, out decimal workPrice) || workPrice < 0)
                {
                    EditStatusText.Text = "Цена работы не может быть отрицательной!";
                    return;
                }

                DateTime deadline = EditDeadlinePicker.SelectedDate ?? DateTime.Now.AddDays(7);

                // Проверяем статус
                if (editingOrder.Status == "Готов")
                {
                    EditStatusText.Text = "Нельзя редактировать выполненный заказ!";
                    return;
                }

                // СОХРАНЯЕМ ИЗМЕНЕНИЯ
                editingOrder.Client.Name = EditClientNameBox.Text;
                editingOrder.Client.Phone = "+7" + phoneDigits;  // Добавляем +7
                editingOrder.Material = material;
                editingOrder.Quantity = quantity;
                editingOrder.WorkPrice = workPrice;
                editingOrder.Deadline = deadline;

                // Закрываем диалог
                Overlay.Visibility = Visibility.Collapsed;
                EditDialog.Visibility = Visibility.Collapsed;

                // Обновляем список
                UpdateOrderList();

                // Сохраняем в файл
                workshop.SaveToFile(dataFilePath);

                StatusText.Text = $"✏️ Заказ №{editingOrder.OrderNumber} отредактирован";

                // Очищаем переменную
                editingOrder = null;
            }
            catch (Exception ex)
            {
                EditStatusText.Text = $"Ошибка: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Ошибка редактирования: {ex.Message}");
            }
        }

        // отмена редактирования
        private void CancelEdit_Click(object sender, RoutedEventArgs e)
        {
            Overlay.Visibility = Visibility.Collapsed;
            EditDialog.Visibility = Visibility.Collapsed;
            editingOrder = null;
        }

        // закрытие диалога
        private void Overlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            CancelEdit_Click(sender, e);
        }







    }
}
