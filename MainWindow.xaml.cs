using System;
using System.IO;
using System.Windows;

using Microsoft.Win32;

using zd2_Sokolov2.Models;

namespace zd2_Sokolov2
{
    public partial class MainWindow : Window
    {
        private PhoneBook _phoneBook;
        private string _currentFileName;
        private Contact _selectedContactForDelete;

        public MainWindow()
        {
            InitializeComponent();
            InitializePhoneBook();
            ShowAllContacts_Click(null, null);
        }

        private void InitializePhoneBook()
        {
            _phoneBook = new PhoneBook();//создание новой телефонной книги
            _currentFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "contacts.csv");

            try
            {
                if (File.Exists(_currentFileName))//проверка существует ли файл
                {
                    PhoneBookLoader.Load(_phoneBook, _currentFileName);//если да то читаем файл, лоад читает, разбирает строки и добавляет контакты в телефонную книгу
                    txtStatus.Text = $"Загружено {_phoneBook.Count} контактов";
                }
                else
                {
                    txtStatus.Text = "Файл contacts.csv не найден. Телефонная книга пуста.";//если файла нет выводим сообщение
                }

                UpdateStatus();//обновляем количество контактов
                UpdateAllContactsList();//обновляет список контактов все контакты
                UpdateRemoveContactsList();//обновляет список контактов удаление
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK);
            }
        }

        private void HideAllPanels()//скрываем все панели
        {
            panelAllContacts.Visibility = Visibility.Collapsed;
            panelSearch.Visibility = Visibility.Collapsed;
            panelAddContact.Visibility = Visibility.Collapsed;
            panelRemoveContact.Visibility = Visibility.Collapsed;
            panelAddContactOverload.Visibility = Visibility.Collapsed;
            panelRemoveContactOverload.Visibility = Visibility.Collapsed;
        }

        private void UpdateStatus()//количество контактов
        {
            txtCount.Text = $"Контактов: {_phoneBook.Count}";
        }

        private void UpdateAllContactsList()//обновляет список контактов на панели все контакты
        {
            lstAllContacts.ItemsSource = _phoneBook.GetAllContacts();
        }

        private void UpdateRemoveContactsList()//обновляет список контактов на панели удаления
        {
            lstRemoveContacts.ItemsSource = _phoneBook.GetAllContacts();
        }

        // 1. Вывод всех контактов
        private void ShowAllContacts_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelAllContacts.Visibility = Visibility.Visible;
            txtTitle.Text = "Все контакты";
            txtStatus.Text = "Отображены все контакты";
            UpdateAllContactsList();
        }

        // 2. Поиск по имени
        private void SearchContact_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelSearch.Visibility = Visibility.Visible;
            txtTitle.Text = "Поиск по имени";
            txtStatus.Text = "Введите имя для поиска";
            txtSearchName.Text = "";
            lstSearchResults.ItemsSource = null;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)//поиск
        {
            if (string.IsNullOrWhiteSpace(txtSearchName.Text))//введено ли сообщение
            {
                MessageBox.Show("Введите имя для поиска", "Предупреждение",
                    MessageBoxButton.OK);
                return;
            }

            var results = _phoneBook.SearchByName(txtSearchName.Text.Trim());//выполняет поиск
            lstSearchResults.ItemsSource = results;//показывает результаты
            txtStatus.Text = $"Найдено контактов: {results.Count}";

            if (results.Count == 0)//если ничего не найдено
            {
                MessageBox.Show("Контакты не найдены", "Информация",
                    MessageBoxButton.OK);
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)//очищение поиска
        {
            txtSearchName.Text = "";
            lstSearchResults.ItemsSource = null;
            txtStatus.Text = "Поиск очищен";
        }

        // 3. Добавление контакта
        private void AddContact_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelAddContact.Visibility = Visibility.Visible;
            txtTitle.Text = "Добавление контакта";
            txtStatus.Text = "Введите данные нового контакта";
            txtAddName.Text = "";
            txtAddPhone.Text = "";
        }

        private void BtnAddContact_Click(object sender, RoutedEventArgs e)
        {
            string name = txtAddName.Text.Trim();//получаем данные
            string phone = txtAddPhone.Text.Trim();

            // Проверка имени
            if (!Contact.IsValidName(name))
            {
                MessageBox.Show("Имя должно содержать Имя и Фамилию!\nПример: Иван Петров",
                    "Ошибка", MessageBoxButton.OK);
                return;
            }

            // Проверка телефона (только 10 цифр, без форматирования)
            if (!Contact.IsValidPhone(phone))
            {
                MessageBox.Show("Телефон должен содержать 10 цифр!\nПример: 9327979493",
                    "Ошибка", MessageBoxButton.OK);
                return;
            }

            // Получаем только цифры
            string digitsOnly = Contact.GetDigitsOnly(phone);

            if (_phoneBook.AddContact(name, digitsOnly))
            {
                txtAddName.Text = "";//очищение полей
                txtAddPhone.Text = "";
                UpdateStatus();//обновляем количество контактов
                UpdateAllContactsList();//обновляет список контактов все контакты
                UpdateRemoveContactsList();//обновляет список контактов удаление
                txtStatus.Text = "Контакт успешно добавлен";
                MessageBox.Show("Контакт успешно добавлен!", "Успех",
                    MessageBoxButton.OK);
            }
            else
            {
                if (_phoneBook.Contains(name))//ошибка добавления
                    MessageBox.Show($"Контакт с именем '{name}' уже существует!", "Ошибка",
                        MessageBoxButton.OK);
                else
                    MessageBox.Show("Ошибка при добавлении контакта!", "Ошибка",
                        MessageBoxButton.OK);
            }
        }

        // 4. Удаление контакта
        private void RemoveContact_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelRemoveContact.Visibility = Visibility.Visible;
            txtTitle.Text = "Удаление контакта";
            txtStatus.Text = "Выберите контакт для удаления";
            UpdateRemoveContactsList();//обновляет список контактов удаление
            btnDeleteContact.IsEnabled = false;
            _selectedContactForDelete = null;
        }

        private void LstRemoveContacts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)//выбор контакта из списка
        {
            _selectedContactForDelete = lstRemoveContacts.SelectedItem as Contact;//получаем выбранный контакт
            btnDeleteContact.IsEnabled = _selectedContactForDelete != null;//если выбран, кнопка активна, нет значит нет
        }

        private void BtnDeleteContact_Click(object sender, RoutedEventArgs e)//кнопка удаления 
        {
            if (_selectedContactForDelete == null)//выбран ли контакт
            {
                MessageBox.Show("Выберите контакт для удаления", "Предупреждение",
                    MessageBoxButton.OK);
                return;
            }

            var result = MessageBox.Show($"Удалить контакт '{_selectedContactForDelete.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo);//подтверждение

            if (result == MessageBoxResult.Yes && _phoneBook.RemoveContact(_selectedContactForDelete))//если нажал да, удаляем
            {
                UpdateStatus();//обновляем количество контактов
                UpdateAllContactsList();//обновляет список контактов все контакты
                UpdateRemoveContactsList();//обновляет список контактов удаление
                _selectedContactForDelete = null;
                btnDeleteContact.IsEnabled = false;
                txtStatus.Text = "Контакт успешно удален";
                MessageBox.Show("Контакт успешно удален!", "Успех",
                    MessageBoxButton.OK);
            }
        }

        // 5. Добавление контакта (перегрузка)
        private void AddContactOverload_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelAddContactOverload.Visibility = Visibility.Visible;
            txtTitle.Text = "Добавление контакта (перегрузка)";
            txtStatus.Text = "Введите данные нового контакта";
            txtAddOverloadName.Text = "";
            txtAddOverloadPhone.Text = "";
        }

        private void BtnAddContactOverload_Click(object sender, RoutedEventArgs e)//кнопка добавления
        {
            string name = txtAddOverloadName.Text.Trim();//получаем данные
            string phone = txtAddOverloadPhone.Text.Trim();

            // Проверка имени
            if (!Contact.IsValidName(name))
            {
                MessageBox.Show("Имя должно содержать Имя и Фамилию!\nПример: Иван Петров",
                    "Ошибка", MessageBoxButton.OK);
                return;
            }

            // Проверка телефона (только 10 цифр, без форматирования)
            if (!Contact.IsValidPhone(phone))
            {
                MessageBox.Show("Телефон должен содержать 10 цифр!\nПример: 9327979493",
                    "Ошибка", MessageBoxButton.OK);
                return;
            }

            // Получаем только цифры
            string digitsOnly = Contact.GetDigitsOnly(phone);
            Contact newContact = new Contact(name, digitsOnly);

            if (_phoneBook.AddContact(newContact))
            {
                txtAddOverloadName.Text = "";//очищаем поля
                txtAddOverloadPhone.Text = "";
                UpdateStatus();//обновляем количество контактов
                UpdateAllContactsList();//обновляет список контактов все контакты
                UpdateRemoveContactsList();//обновляет список контактов удаление
                txtStatus.Text = "Контакт успешно добавлен";
                MessageBox.Show("Контакт успешно добавлен (перегрузка)!", "Успех",
                    MessageBoxButton.OK);
            }
            else
            {//ошибка добавления
                if (_phoneBook.Contains(name))
                    MessageBox.Show($"Контакт с именем '{name}' уже существует!", "Ошибка",
                        MessageBoxButton.OK);
                else
                    MessageBox.Show("Ошибка при добавлении контакта!", "Ошибка",
                        MessageBoxButton.OK);
            }
        }

        // 6. Удаление контакта (перегрузка)
        private void RemoveContactOverload_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            panelRemoveContactOverload.Visibility = Visibility.Visible;
            txtTitle.Text = "Удаление контакта (перегрузка)";
            txtStatus.Text = "Введите имя контакта для удаления";
            txtRemoveOverloadName.Text = "";
        }

        private void BtnRemoveContactOverload_Click(object sender, RoutedEventArgs e)//кнопка удаления
        {
            string name = txtRemoveOverloadName.Text.Trim();//получаем из поля

            if (string.IsNullOrWhiteSpace(name))//введено ли имя
            {
                MessageBox.Show("Введите имя контакта для удаления", "Ошибка",
                    MessageBoxButton.OK);
                return;
            }

            var result = MessageBox.Show($"Удалить контакт '{name}'?",
                "Подтверждение", MessageBoxButton.YesNo);//подтверждение удаления

            if (result == MessageBoxResult.Yes && _phoneBook.RemoveContact(name))//если выбрал да, удаляем
            {
                txtRemoveOverloadName.Text = "";
                UpdateStatus();//обновляем количество контактов
                UpdateAllContactsList();//обновляет список контактов все контакты
                UpdateRemoveContactsList();//обновляет список контактов удаление
                txtStatus.Text = "Контакт успешно удален";
                MessageBox.Show("Контакт успешно удален!", "Успех",
                    MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show($"Контакт '{name}' не найден!", "Ошибка",
                    MessageBoxButton.OK);
            }
        }

        // 7. Сохранение в файл
        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();//настройка диалога сохранения
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.DefaultExt = "csv";
                saveDialog.FileName = "contacts.csv";

                if (saveDialog.ShowDialog() == true)//нажал ли пользователь сохранить
                {
                    PhoneBookLoader.Save(_phoneBook, saveDialog.FileName);//сохраняем в выбранный файл
                    _currentFileName = saveDialog.FileName;//сохраняем путь к файлу
                    txtStatus.Text = $"Сохранено {_phoneBook.Count} контактов";
                    MessageBox.Show("Телефонная книга сохранена!", "Информация",
                        MessageBoxButton.OK);
                }
            }
            catch (Exception ex)
            {//ошибка
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK);
            }
        }

        // 8. Выход
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Выход",
                MessageBoxButton.YesNo);//подтверждение выхода

            if (result == MessageBoxResult.Yes)//если нажал да закрываем
            {
                try//автоматическое сохранение
                {
                    PhoneBookLoader.Save(_phoneBook, _currentFileName);
                }
                catch { }
                Close();//закрываем
            }
        }
    }
}