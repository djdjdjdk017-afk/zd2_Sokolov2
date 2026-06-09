using System;
using System.IO;
using System.Linq;

namespace zd2_Sokolov2.Models
{
    public static class PhoneBookLoader//статический класс для загрузки и сохранения телефонной книги в cvs файл
    {
        public static void Load(PhoneBook phoneBook, string fileName)//загрузка файлов из cvs
        {
            // Проверка на null
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook), "Телефонная книга не может быть null");

            // Проверка на пустое имя файла
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));

            // Если файл не существует, очищаем книгу и выходим
            if (!File.Exists(fileName))
            {
                phoneBook.Clear();
                return;
            }

            try
            {
                // Читаем все строки из файла
                var lines = File.ReadAllLines(fileName);

                // Обрабатываем каждую строку
                foreach (var line in lines)
                {
                    // Пропускаем пустые строки
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Разделяем строку по разделителю ; (точка с запятой)
                    var parts = line.Split(';');

                    // Проверяем, что строка содержит имя и телефон
                    if (parts.Length >= 2)
                    {
                        string name = parts[0].Trim();
                        string phone = parts[1].Trim();

                        // Добавляем контакт, если имя и телефон не пустые
                        if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(phone))
                        {
                            phoneBook.AddContact(name, phone);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при загрузке файла {fileName}: {ex.Message}", ex);
            }
        }

        public static void Save(PhoneBook phoneBook, string fileName)
        {
            // Проверка на null
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook), "Телефонная книга не может быть null");

            // Проверка на пустое имя файла
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));

            try
            {
                // Получаем все контакты из телефонной книги
                var contacts = phoneBook.GetAllContacts();

                // Преобразуем каждый контакт в строку формата "Имя;Телефон"
                var lines = contacts.Select(c => $"{c.Name};{c.Phone}").ToArray();

                // Записываем все строки в файл
                File.WriteAllLines(fileName, lines);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при сохранении файла {fileName}: {ex.Message}", ex);
            }
        }
    }
}