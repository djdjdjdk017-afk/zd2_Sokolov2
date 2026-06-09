using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace zd2_Sokolov2.Models
{
    public class PhoneBook
    {
        private List<Contact> _contacts;

        public PhoneBook()//конструктор
        {
            _contacts = new List<Contact>();//создаёт новую телефонную книгу
        }

        public ObservableCollection<Contact> GetAllContacts()
        {
            return new ObservableCollection<Contact>(_contacts);//получение всех контактов
        }
        public List<Contact> SearchByName(string name)//поиск по имени
        {
            if (string.IsNullOrWhiteSpace(name))//проверка, если введена пустая строка, пробелы то возвращаем пустой список
                return new List<Contact>();

            return _contacts.Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();//поиск
        }

        public bool AddContact(Contact contact)//добавление контакта без параметров
        {
            //проверка на null
            if (contact == null)
                return false;

            //проверка имени (должно содержать Имя и Фамилию)
            if (!Contact.IsValidName(contact.Name))
                return false;

            //проверка телефона (должен содержать 10 цифр)
            if (!Contact.IsValidPhone(contact.Phone))
                return false;

            //проверяет есть контакт с таким же именем
            if (_contacts.Any(c => c.Name.Equals(contact.Name, StringComparison.OrdinalIgnoreCase)))
                return false;

            _contacts.Add(contact);//добавляет контакт
            return true;
        }

        public bool AddContact(string name, string phone)//перегрузка метода добавления контакта с параметрами
        {
            Contact newContact = new Contact(name, phone);//создает объект контакта из переданных данных
            return AddContact(newContact);//вызываем основной метод и передаём ему созданный объект
        }

        public bool RemoveContact(Contact contact)//удаление контакта
        {
            if (contact == null)//проверка на нулл
                return false;

            return _contacts.Remove(contact);//удаление контакта
        }

        public bool RemoveContact(string name)//перегрузка метода удаления по имени
        {
            var contact = _contacts.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));//ищет первый подходящий объект

            if (contact != null)//проверка, если найден, то удаляем, если нет, то возвращаем false
                return _contacts.Remove(contact);

            return false;
        }

        public int Count => _contacts.Count;//количество контактов

        public void Clear()//удаление всех контактов
        {
            _contacts.Clear();
        }

        public bool Contains(string name)//проверка существования контакта по имени
        {
            return _contacts.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}