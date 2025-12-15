using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows;
using WpfApp1.model;

    namespace WpfApp1
    {
        public partial class AddEditPartnerWindow : Window
        {
            public event Action PartnerSaved;

            private Partner editingPartner;

            public AddEditPartnerWindow()
            {
                InitializeComponent();
                LoadTypes();
            }

            public AddEditPartnerWindow(Partner partner) : this()
            {
                using (var db = new proEntities())
                {
                    editingPartner = db.Partner
                        .Include("Director")
                        .Include("Address")
                        .FirstOrDefault(x => x.id == partner.id);
                }

                LoadData();
            }


            private void LoadTypes()
            {
                using (var db = new proEntities())
                {
                    TypeBox.ItemsSource = db.PartnerType.ToList();
                    TypeBox.DisplayMemberPath = "partner_type";
                    TypeBox.SelectedValuePath = "id";
                }
            }

            private void LoadData()
            {
                if (editingPartner == null) return;

                NameBox.Text = editingPartner.name;
                TypeBox.SelectedValue = editingPartner.type_id;
                RatingBox.Text = editingPartner.rating.ToString();
                PhoneBox.Text = editingPartner.phone;

                if (editingPartner.Director != null)
                {
                    EmailBox.Text = editingPartner.Director.email;
                    SurnameBox.Text = editingPartner.Director.surname;
                    NameDirectorBox.Text = editingPartner.Director.name;
                    PatronymicBox.Text = editingPartner.Director.patronymic;
                    INNBox.Text = editingPartner.inn;
                }

                if (editingPartner.Address != null)
                    AddressBox.Text = editingPartner.Address.address1;

            }

            private void Save_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Наименование обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(RatingBox.Text, out int rating) || rating < 0)
                {
                    MessageBox.Show("Рейтинг должен быть неотрицательным.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                                // Проверка ИНН
                if (string.IsNullOrWhiteSpace(INNBox.Text))
                {
                    MessageBox.Show("ИНН обязателен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (INNBox.Text.Length != 10 || !INNBox.Text.All(char.IsDigit))
                {
                    MessageBox.Show("ИНН должен состоять из 10 цифр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (var db = new proEntities())
                {
                    Partner partner;

                    if (editingPartner == null)
                    {
                        // Новый партнёр
                        partner = new Partner();

                        // Создаём связанные сущности заранее
                        partner.Director = new Director();
                        partner.Address = new Address();

                        db.Partner.Add(partner);
                        db.Director.Add(partner.Director);
                        db.Address.Add(partner.Address);
                    }
                    else
                    {
                        // Редактирование существующего
                        partner = db.Partner
                            .Include("Director")
                            .Include("Address")
                            .FirstOrDefault(x => x.id == editingPartner.id);

                        // Если вдруг что-то отсутствует — создаём
                        if (partner.Director == null)
                        {
                            partner.Director = new Director();
                            db.Director.Add(partner.Director);
                        }

                        if (partner.Address == null)
                        {
                            partner.Address = new Address();
                            db.Address.Add(partner.Address);
                        }
                    }

                    // Заполняем данные
                    partner.name = NameBox.Text;
                    partner.type_id = (int)TypeBox.SelectedValue;
                    partner.rating = rating;
                    partner.phone = PhoneBox.Text;
                    partner.inn = INNBox.Text;

                    
                    partner.Director.surname = SurnameBox.Text;
                    partner.Director.name = NameDirectorBox.Text;
                    partner.Director.patronymic = PatronymicBox.Text;
                    partner.Director.email = EmailBox.Text;

                    partner.Address.address1 = AddressBox.Text;

                try
                {
                    db.SaveChanges();
                }
                catch (DbEntityValidationException ex)
                {
                    string errors = "";

                    foreach (var err in ex.EntityValidationErrors)
                    {
                        foreach (var ve in err.ValidationErrors)
                        {
                            errors += $"{ve.PropertyName}: {ve.ErrorMessage}\n";
                        }
                    }

                    MessageBox.Show(errors, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }

            MessageBox.Show("Данные успешно сохранены.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);

                PartnerSaved?.Invoke();
                Close();
            }

        }
    }
