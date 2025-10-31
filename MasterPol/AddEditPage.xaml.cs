using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Data.Entity;

namespace MasterPol
{
    public partial class AddEditPartnerPage : Page
    {
        private Partners _currentPartner = new Partners();
        private bool _isNewPartner = true;

        public AddEditPartnerPage(Partners selectedPartner)
        {
            InitializeComponent();

            // Загружаем типы партнеров из базы данных
            LoadTypeOfPartners();

            if (selectedPartner != null)
            {
                _currentPartner = selectedPartner;
                _isNewPartner = false;
            }

            DataContext = _currentPartner;
        }

        private void LoadTypeOfPartners()
        {
            try
            {
                using (var context = new MasterPolEntities())
                {
                    var typeOfPartnersList = context.TypeOfPartners.ToList();
                    TypeComboBox.ItemsSource = typeOfPartnersList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке типов партнеров: {ex.Message}");
            }
          
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

           
            if (string.IsNullOrWhiteSpace(_currentPartner.CompanyName))
                errors.AppendLine("Укажите наименование компании");

            if (_currentPartner.Type <= 0)
                errors.AppendLine("Выберите тип партнера");

            if (_currentPartner.Rating < 0)
                errors.AppendLine("Рейтинг должен быть неотрицательным числом");

            if (string.IsNullOrWhiteSpace(_currentPartner.LegalAddress))
                errors.AppendLine("Укажите юридический адрес");

            if (string.IsNullOrWhiteSpace(_currentPartner.DirectorLastName) ||
                string.IsNullOrWhiteSpace(_currentPartner.DirectorFirstName))
                errors.AppendLine("Укажите фамилию и имя директора");

            if (string.IsNullOrWhiteSpace(_currentPartner.Phone))
                errors.AppendLine("Укажите телефон компании");
            else
            {
                string ph = _currentPartner.Phone.Replace("(", "").Replace(")", "").Replace("-", "").Replace("+", "").Replace(" ", "");

                // Проверяем, что номер достаточно длинный для проверки
                if (ph.Length < 2)
                {
                    errors.AppendLine("Телефон слишком короткий");
                }
                else
                {
                    
                    // - Если номер начинается с 7,8 - должен быть 11 цифр (79001234567)
                    // - Если номер начинается с 3 - должен быть 12 цифр (375001234567)
                    // - Все остальные случаи - неверный формат

                    bool isValidFormat = false;

                    if (ph[0] == '7' || ph[0] == '8')
                    {
                        isValidFormat = (ph.Length == 11);
                    }
                    else if (ph[0] == '3')
                    {
                        isValidFormat = (ph.Length == 12);
                    }

                    if (!isValidFormat)
                    {
                        errors.AppendLine("Неверный формат телефона. Российские номера: 11 цифр (начинаются с 9,4,8), международные: 12 цифр (начинаются с 3)");
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(_currentPartner.Email))
                errors.AppendLine("Укажите email компании");

            if (string.IsNullOrWhiteSpace(_currentPartner.INN))
                errors.AppendLine("Укажите ИНН компании");
            else if (_currentPartner.INN.Length != 10 && _currentPartner.INN.Length != 12)
                errors.AppendLine("ИНН должен содержать 10 или 12 цифр");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                using (var context = new MasterPolEntities())
                {
                    if (_isNewPartner)
                    {
                        // Проверяем уникальность ИНН
                        if (context.Partners.Any(p => p.INN == _currentPartner.INN))
                        {
                            MessageBox.Show("Партнер с таким ИНН уже существует");
                            return;
                        }

                        // Добавляем нового партнера
                        context.Partners.Add(_currentPartner);
                    }
                    else
                    {
                        // Находим партнера в БД и обновляем
                        var existingPartner = context.Partners
                            .FirstOrDefault(p => p.PartnersID == _currentPartner.PartnersID);

                        if (existingPartner != null)
                        {
                            // Проверяем ИНН
                            if (context.Partners.Any(p => p.INN == _currentPartner.INN &&
                                                         p.PartnersID != _currentPartner.PartnersID))
                            {
                                MessageBox.Show("Партнер с таким ИНН уже существует");
                                return;
                            }

                            // Обновляем ВСЕ поля
                            existingPartner.CompanyName = _currentPartner.CompanyName;
                            existingPartner.Type = _currentPartner.Type;
                            existingPartner.Rating = _currentPartner.Rating;
                            existingPartner.LegalAddress = _currentPartner.LegalAddress;
                            existingPartner.DirectorFirstName = _currentPartner.DirectorFirstName;
                            existingPartner.DirectorLastName = _currentPartner.DirectorLastName;
                            existingPartner.DirectorPatronymic = _currentPartner.DirectorPatronymic;
                            existingPartner.Phone = _currentPartner.Phone;
                            existingPartner.Email = _currentPartner.Email;
                            existingPartner.INN = _currentPartner.INN;
                        }
                    }

                    context.SaveChanges();
                 

                    MessageBox.Show("Информация сохранена");
                   
                    NavigationService.GoBack();
                 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }



        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    
    }
}