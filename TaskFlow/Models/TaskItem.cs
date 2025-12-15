using System;
using System.Runtime.Serialization;
using System.ComponentModel;

namespace TaskFlow.Models
{
    [DataContract]
    public class TaskItem : INotifyPropertyChanged
    {
        private string _title;
        private bool _isEditing;

        [DataMember]
        public Guid Id { get; set; } = Guid.NewGuid();

        [DataMember]
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public TaskStatus Status { get; set; }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged(nameof(IsEditing));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }

    public enum TaskStatus
    {
        ToDo,
        InProgress,
        Done
    }
}
