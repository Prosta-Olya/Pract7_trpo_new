using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Patient : INotifyPropertyChanged
{

    private string _idPatient = "0000000";
    public string IdPatient
    {
        get => _idPatient;
        set
        {
            if (_idPatient != value)
            {
                _idPatient = value;
                OnPropertyChanged();
            }
        }
    }
    private string _namePatient = "Имя";
    public string NamePatient
    {
        get => _namePatient;
        set
        {
            if (_namePatient != value)
            {
                _namePatient = value;
                OnPropertyChanged();
            }
        }
    }
    private string _lastNamePatient = "Фамилия";
    public string LastNamePatient
    {
        get => _lastNamePatient;
        set
        {
            if (_lastNamePatient != value)
            {
                _lastNamePatient = value;
                OnPropertyChanged();
            }
        }
    }
    private string _middleNamePatient = "Отчество";
    public string MiddleNamePatient
    {
        get => _middleNamePatient;
        set
        {
            if (_middleNamePatient != value)
            {
                _middleNamePatient = value;
                OnPropertyChanged();
            }
        }
    }
    private DateTime _birthday;
    public DateTime Birthday
    {
        get => _birthday;
        set
        {
            if (_birthday != value)
            {
                _birthday = value;
                OnPropertyChanged();
            }
        }
    }
    private DateTime _LastAppointment;
    public DateTime LastAppointment
    {
        get => _LastAppointment;
        set
        {
            if (_LastAppointment != value)
            {
                _LastAppointment = value;
                OnPropertyChanged();
            }
        }
    }
    private string _lastDoc = "00000";
    public string LastDoctor
    {
        get => _lastDoc;
        set
        {
            if (_lastDoc != value)
            {
                _lastDoc = value;
                OnPropertyChanged();
            }
        }
    }
    private string _diagnosis = "Диагноз";
    public string Diagnosis
    {
        get => _diagnosis;
        set
        {
            if (_diagnosis != value)
            {
                _diagnosis = value;
                OnPropertyChanged();
            }
        }
    }
    private string _recomendations = "Рекомендации";
    public string Recomendations
    {
        get => _recomendations;
        set
        {
            if (_recomendations != value)
            {
                _recomendations = value;
                OnPropertyChanged();
            }
        }
    }
    public Patient()
	{
	}

    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged([CallerMemberName] string? propName =
    null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
