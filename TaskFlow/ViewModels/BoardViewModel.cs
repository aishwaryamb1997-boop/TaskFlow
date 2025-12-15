using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TaskFlow.Commands;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public class BoardViewModel : BaseViewModel
    {
        public ObservableCollection<TaskItem> ToDoTasks { get; }
        public ObservableCollection<TaskItem> InProgressTasks { get; }
        public ObservableCollection<TaskItem> DoneTasks { get; }

        public ICommand AddTaskCommand { get; }
        public ICommand MoveForwardCommand { get; }
        public ICommand MoveBackCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand EditTaskCommand { get; }


        private readonly BoardPersistenceService _persistenceService;

        public BoardViewModel()
        {
            ToDoTasks = new ObservableCollection<TaskItem>();
            InProgressTasks = new ObservableCollection<TaskItem>();
            DoneTasks = new ObservableCollection<TaskItem>();
            EditTaskCommand = new RelayCommand(task => BeginEdit(task as TaskItem));


            _persistenceService = new BoardPersistenceService();

            AddTaskCommand = new RelayCommand(_ => AddTask());
            MoveForwardCommand = new RelayCommand(task => MoveForward(task as TaskItem));
            MoveBackCommand = new RelayCommand(task => MoveBack(task as TaskItem));
            SaveCommand = new RelayCommand(_ => SaveBoard());

            LoadBoard();
        }
        private void BeginEdit(TaskItem task)
        {
            if (task == null) return;
            task.IsEditing = true;
        }


        private void AddTask()
        {
            ToDoTasks.Add(new TaskItem
            {
                Title = "New Task",
                Description = "Describe your task",
                Status = TaskStatus.ToDo
            });
        }

        private void MoveForward(TaskItem task)
        {
            if (task == null) return;

            if (task.Status == TaskStatus.ToDo)
            {
                ToDoTasks.Remove(task);
                task.Status = TaskStatus.InProgress;
                InProgressTasks.Add(task);
            }
            else if (task.Status == TaskStatus.InProgress)
            {
                InProgressTasks.Remove(task);
                task.Status = TaskStatus.Done;
                DoneTasks.Add(task);
            }
        }

        private void MoveBack(TaskItem task)
        {
            if (task == null) return;

            if (task.Status == TaskStatus.InProgress)
            {
                InProgressTasks.Remove(task);
                task.Status = TaskStatus.ToDo;
                ToDoTasks.Add(task);
            }
            else if (task.Status == TaskStatus.Done)
            {
                DoneTasks.Remove(task);
                task.Status = TaskStatus.InProgress;
                InProgressTasks.Add(task);
            }
        }

        public void MoveTaskTo(TaskItem task, TaskStatus targetStatus)
        {
            if (task == null || task.Status == targetStatus)
                return;

            if (task.Status == TaskStatus.ToDo)
                ToDoTasks.Remove(task);
            else if (task.Status == TaskStatus.InProgress)
                InProgressTasks.Remove(task);
            else if (task.Status == TaskStatus.Done)
                DoneTasks.Remove(task);

            task.Status = targetStatus;

            if (targetStatus == TaskStatus.ToDo)
                ToDoTasks.Add(task);
            else if (targetStatus == TaskStatus.InProgress)
                InProgressTasks.Add(task);
            else if (targetStatus == TaskStatus.Done)
                DoneTasks.Add(task);
        }

        private void SaveBoard()
        {
            var state = new BoardState();

            state.Tasks.AddRange(ToDoTasks);
            state.Tasks.AddRange(InProgressTasks);
            state.Tasks.AddRange(DoneTasks);

            _persistenceService.Save(state);

            System.Windows.MessageBox.Show("Board saved successfully");
        }

        private void LoadBoard()
        {
            var state = _persistenceService.Load();

            ToDoTasks.Clear();
            InProgressTasks.Clear();
            DoneTasks.Clear();

            foreach (var task in state.Tasks)
            {
                if (task.Status == TaskStatus.ToDo)
                    ToDoTasks.Add(task);
                else if (task.Status == TaskStatus.InProgress)
                    InProgressTasks.Add(task);
                else if (task.Status == TaskStatus.Done)
                    DoneTasks.Add(task);
            }
        }
    }
}
