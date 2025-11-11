using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class SystemState : INotifyPropertyChanged
{
    private int _count = 0;
    public int Count
    {
        get => _count;
        set
        {
            if (_count != value)
            {
                _count = value;
                OnPropertyChanged();
            }
        }
    }
    private int _countUsers = 0;
    public int CountUsers
    {
        get => _countUsers;
        set
        {
            if (_countUsers != value)
            {
                _countUsers = value;
                OnPropertyChanged();
            }
        }
    }
    private int _countPatients = 0;
    public int CountPatients
    {
        get => _countPatients;
        set
        {
            if (_countPatients != value)
            {
                _countPatients = value;
                OnPropertyChanged();
            }
        }
    }
    public SystemState()
	{
	}
    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged([CallerMemberName] string? propName =
    null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
