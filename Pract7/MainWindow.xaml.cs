using System.Collections.Specialized;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static Pract7.MainWindow;

namespace Pract7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private User CurrentUser = new User();
        private User DisplayUser = new User();
        private Patient DisplayPatient = new Patient();
        private Patient CurrentPatient = new Patient();
        private Patient ChangePatient = new Patient();
        private SystemState State = new SystemState();
        private string folder = "Users";
        private string folder2 = "Patients";
        private bool login = false;
        public MainWindow()
        {
            InitializeComponent();
            panel1.DataContext = CurrentUser;
            panel3.DataContext = DisplayUser;
            panel5.DataContext = DisplayPatient;
            panel6.DataContext = CurrentPatient;
            panel7.DataContext = ChangePatient;
            panel8.DataContext = State;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            if (!Directory.Exists(folder2))
            {
                Directory.CreateDirectory(folder2);
            }
            RandomId();
            calculationCount();
        }
        private void calculationCount()
        {
            int totalCount = 0;
            int userCount = 0;
            int patientCount = 0;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                userCount++;
            }
            foreach (string file in Directory.GetFiles(folder2, "*.json"))
            {
                patientCount++;
            }
            totalCount = userCount + patientCount;

            State.Count = totalCount;
            State.CountUsers = userCount;
            State.CountPatients = patientCount;

            State.OnPropertyChanged(nameof(State.Count));
            State.OnPropertyChanged(nameof(State.CountUsers));
            State.OnPropertyChanged(nameof(State.CountPatients));
        }
        private void RandomId()
        {
            Random random = new Random();
            bool idExists;
            string id;
            do
            {
                id = random.Next(10000, 100000).ToString();
                string filePath = System.IO.Path.Combine(folder, $"D_{id}.json");
                idExists = File.Exists(filePath);
            }while(idExists);
            CurrentUser.Id = id;
        }
        private string RandomId2()
        {
            Random random = new Random();
            bool idExists;
            string id;
            do
            {
                id = random.Next(1000000, 10000000).ToString();
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                idExists = File.Exists(filePath);
            } while (idExists);
            return id;
        }
        private void Registr(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.Password != TextBoxPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            if (string.IsNullOrWhiteSpace(CurrentUser.Name) || string.IsNullOrWhiteSpace(CurrentUser.LastName) || string.IsNullOrWhiteSpace(CurrentUser.MiddleName) || string.IsNullOrWhiteSpace(CurrentUser.Specialisation) || string.IsNullOrWhiteSpace(CurrentUser.Password))
            {
                MessageBox.Show("Заполните все поля для регистрации!");
                return;
            }
            var user = new
            {
                Id = CurrentUser.Id,
                Name = CurrentUser.Name,
                LastName = CurrentUser.LastName,
                MiddleName = CurrentUser.MiddleName,
                Specialisation = CurrentUser.Specialisation,
                Password = CurrentUser.Password
            };
            string json = JsonSerializer.Serialize(user);
            string filePath = System.IO.Path.Combine(folder, $"D_{CurrentUser.Id}.json");
            MessageBox.Show("ID пользователя: " + CurrentUser.Id);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Вы зарегистрированы!");
            calculationCount();
        }

        private void Input(object sender, RoutedEventArgs e)
        {
            string id = TextBoxId.Text;
            string password = PasswordTextBox.Text;
            if(string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля для входа!");
                return;
            }
            string filePath = System.IO.Path.Combine(folder, $"D_{id}.json");
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var user = JsonSerializer.Deserialize<User>(json);
                if (user.Password == password)
                {
                    DisplayUser.Id = user.Id;
                    DisplayUser.Name = user.Name;
                    DisplayUser.LastName = user.LastName;
                    DisplayUser.MiddleName = user.MiddleName;
                    DisplayUser.Specialisation = user.Specialisation;
                    DisplayUser.Password = user.Password;
                    MessageBox.Show("Вход выполнен успешно");
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.Id));
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.Name));
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.LastName));
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.MiddleName));
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.Specialisation));
                    DisplayUser.OnPropertyChanged(nameof(DisplayUser.Password));
                    login = true;
                }
                else
                {
                    MessageBox.Show("Неверный пароль");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Пользователь не зарегистрирован");
                return;
            }
        }

        private void Search(object sender, RoutedEventArgs e)
        {
            if (login)
            {
                string id = IdPat.Text; ;
                if (string.IsNullOrWhiteSpace(id))
                {
                    MessageBox.Show("Заполните id пациента для поиска");
                    return;
                }
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var patient = JsonSerializer.Deserialize<Patient>(json);
                    DisplayPatient.IdPatient = patient.IdPatient;
                    DisplayPatient.NamePatient = patient.NamePatient;
                    DisplayPatient.LastNamePatient = patient.LastNamePatient;
                    DisplayPatient.MiddleNamePatient = patient.MiddleNamePatient;
                    DisplayPatient.Birthday = patient.Birthday;
                    DisplayPatient.LastAppointment = patient.LastAppointment;
                    DisplayPatient.LastDoctor = patient.LastDoctor;
                    DisplayPatient.Diagnosis = patient.Diagnosis;
                    DisplayPatient.Recomendations = patient.Recomendations;

                    string docName = "-";
                    string filePath2 = System.IO.Path.Combine(folder, $"D_{patient.LastDoctor}.json");
                    if (File.Exists(filePath2))
                    {
                        string json2 = File.ReadAllText(filePath2);
                        var user = JsonSerializer.Deserialize<User>(json2);
                        docName = user.Name;
                    }
                    lastDocName.Text = docName;
                    MessageBox.Show("Пациент найден");
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.IdPatient));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.NamePatient));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.LastNamePatient));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.MiddleNamePatient));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.Birthday));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.LastAppointment));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.LastDoctor));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.Diagnosis));
                    DisplayPatient.OnPropertyChanged(nameof(DisplayPatient.Recomendations));

                    lastDocName2.Text = docName;

                    ChangePatient.IdPatient = DisplayPatient.IdPatient;
                    ChangePatient.NamePatient = DisplayPatient.NamePatient;
                    ChangePatient.LastNamePatient = DisplayPatient.LastNamePatient;
                    ChangePatient.MiddleNamePatient = DisplayPatient.MiddleNamePatient;
                    ChangePatient.Birthday = DisplayPatient.Birthday;
                    ChangePatient.LastAppointment = DisplayPatient.LastAppointment;
                    ChangePatient.LastDoctor = DisplayPatient.LastDoctor;
                    ChangePatient.Diagnosis = DisplayPatient.Diagnosis;
                    ChangePatient.Recomendations = DisplayPatient.Recomendations;

                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.IdPatient));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.NamePatient));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastNamePatient));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.MiddleNamePatient));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.Birthday));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastAppointment));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastDoctor));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.Diagnosis));
                    ChangePatient.OnPropertyChanged(nameof(ChangePatient.Recomendations));
                }
                else
                {
                    MessageBox.Show("Пациент с таким id не найден");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Выполните вход");
                return;
            }
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            if (login)
            {
                string id = RandomId2();
                if (string.IsNullOrWhiteSpace(CurrentPatient.NamePatient) || string.IsNullOrWhiteSpace(CurrentPatient.LastNamePatient) || string.IsNullOrWhiteSpace(CurrentPatient.MiddleNamePatient))
                {
                    MessageBox.Show("Заполните все поля для добавления!");
                    return;
                }
                var patient = new
                {
                    IdPatient = id,
                    NamePatient = CurrentPatient.NamePatient,
                    LastNamePatient = CurrentPatient.LastNamePatient,
                    MiddleNamePatient = CurrentPatient.MiddleNamePatient,
                    Birthday = CurrentPatient.Birthday,
                    LastAppointment = CurrentPatient.Birthday,
                    LastDoctor = CurrentUser.Id,
                    Diagnosis = "",
                    Recomendations = ""
                };
                string json = JsonSerializer.Serialize(patient);
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                MessageBox.Show("ID пользователя: " + id);
                File.WriteAllText(filePath, json);
                MessageBox.Show("Пациент добавлен!");
                calculationCount();

                string docName = "-";
                string filePath2 = System.IO.Path.Combine(folder, $"D_{patient.LastDoctor}.json");
                if (File.Exists(filePath2))
                {
                    string json2 = File.ReadAllText(filePath2);
                    var user = JsonSerializer.Deserialize<User>(json2);
                    docName = user.Name;
                }
                lastDocName2.Text = docName;

                ChangePatient.IdPatient  = CurrentPatient.IdPatient;
                ChangePatient.NamePatient = CurrentPatient.NamePatient;
                ChangePatient.LastNamePatient = CurrentPatient.LastNamePatient;
                ChangePatient.MiddleNamePatient = CurrentPatient.MiddleNamePatient;
                ChangePatient.Birthday = CurrentPatient.Birthday;
                ChangePatient.LastAppointment = CurrentPatient.LastAppointment;
                ChangePatient.LastDoctor = CurrentPatient.LastDoctor;
                ChangePatient.Diagnosis = CurrentPatient.Diagnosis;
                ChangePatient.Recomendations = CurrentPatient.Recomendations;

                ChangePatient.OnPropertyChanged(nameof(ChangePatient.IdPatient));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.NamePatient));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastNamePatient));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.MiddleNamePatient));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.Birthday));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastAppointment));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.LastDoctor));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.Diagnosis));
                ChangePatient.OnPropertyChanged(nameof(ChangePatient.Recomendations));
            }
            else
            {
                MessageBox.Show("Выполните вход");
                return;
            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (login)
            {
                string id = DisplayPatient.IdPatient;
                if (string.IsNullOrWhiteSpace(ChangePatient.NamePatient) || string.IsNullOrWhiteSpace(ChangePatient.LastNamePatient) || string.IsNullOrWhiteSpace(ChangePatient.MiddleNamePatient) || string.IsNullOrWhiteSpace(ChangePatient.LastDoctor) || string.IsNullOrWhiteSpace(ChangePatient.Diagnosis) || string.IsNullOrWhiteSpace(ChangePatient.Recomendations))
                {
                    MessageBox.Show("Заполните все поля для сохранения!");
                    return;
                }
                var patient = new
                {
                    IdPatient = id,
                    NamePatient = ChangePatient.NamePatient,
                    LastNamePatient = ChangePatient.LastNamePatient,
                    MiddleNamePatient = ChangePatient.MiddleNamePatient,
                    Birthday = ChangePatient.Birthday,
                    LastAppointment = ChangePatient.LastAppointment,
                    LastDoctor = CurrentUser.Id,
                    Diagnosis = ChangePatient.Diagnosis,
                    Recomendations = ChangePatient.Recomendations
                };
                string json = JsonSerializer.Serialize(patient);
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                MessageBox.Show("Изменения сохранены");
                File.WriteAllText(filePath, json);
            }
            else
            {
                MessageBox.Show("Выполните вход");
                return;
            }
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            if (login)
            {
                string id = DisplayPatient.IdPatient;
                var patient = new
                {
                    IdPatient = id,
                    NamePatient = "",
                    LastNamePatient = "",
                    MiddleNamePatient = "",
                    Birthday = "0001-01-01T00:00:00",
                    LastAppointment = "0001-01-01T00:00:00",
                    LastDoctor = "",
                    Diagnosis = "",
                    Recomendations = ""
                };
                string json = JsonSerializer.Serialize(patient);
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                MessageBox.Show("Данные сброшены");
                File.WriteAllText(filePath, json);
            }
            else
            {
                MessageBox.Show("Выполните вход");
                return;
            }
        }
    }
}