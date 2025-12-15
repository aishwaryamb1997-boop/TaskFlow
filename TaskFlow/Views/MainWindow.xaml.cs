using System;
using System.Windows;
using System.Windows.Input;
using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new BoardViewModel();
        }


        private void TaskCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                FrameworkElement element = sender as FrameworkElement;
                if (element?.DataContext is TaskItem task)
                {
                    DragDrop.DoDragDrop(element, task, DragDropEffects.Move);
                }
            }
        }
        private void Column_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TaskItem)))
                return;

            TaskItem task = e.Data.GetData(typeof(TaskItem)) as TaskItem;
            if (task == null)
                return;

            BoardViewModel vm = DataContext as BoardViewModel;
            if (vm == null)
                return;

            FrameworkElement target = sender as FrameworkElement;
            if (target == null || target.Tag == null)
                return;

            TaskStatus targetStatus;
            if (Enum.TryParse(target.Tag.ToString(), out targetStatus))
            {
                vm.MoveTaskTo(task, targetStatus);
            }
        }

        private void Column_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TaskItem)))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }

            e.Handled = true;
        }


    }
}