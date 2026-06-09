using System;
using System.Text.RegularExpressions;

namespace zd2_Sokolov2.Models
{
    public class Contact//шаблон одного контакта
    {
        private string _name;
        private string _phone;

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public string Phone
        {
            get => _phone;
            set => _phone = value;
        }

        public Contact()//конструктор без параметров
        {
            Name = "";
            Phone = "";
        }

        public Contact(string name, string phone)//конструктор с параметрами
        {
            Name = name;
            Phone = phone;
        }

        public static bool IsValidName(string name)//проверка корректности имени(Имя Фамилия)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // Удаляем лишние пробелы
            name = name.Trim();

            // Разделяем по пробелам
            string[] parts = name.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Должно быть минимум 2 части (Имя и Фамилия)
            if (parts.Length < 2)
                return false;

            // Проверяем, что каждая часть начинается с заглавной буквы и состоит только из букв
            foreach (string part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                    return false;

                // Первая буква должна быть заглавной, остальные - строчные
                if (!char.IsUpper(part[0]))
                    return false;

                // Проверяем, что все символы - буквы
                foreach (char c in part)
                {
                    if (!char.IsLetter(c))
                        return false;
                }
            }

            return true;
        }

        public static bool IsValidPhone(string phone)//проверка корректности телефона (10 цифр)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Удаляем все нецифровые символы
            string digitsOnly = Regex.Replace(phone, @"[^\d]", "");

            // Проверяем, что ровно 10 цифр
            return digitsOnly.Length == 10;
        }

        public static string GetDigitsOnly(string phone)//получение строки с 10 цифрами
        {
            if (string.IsNullOrWhiteSpace(phone))
                return "";

            return Regex.Replace(phone, @"[^\d]", "");
        }
    }
}