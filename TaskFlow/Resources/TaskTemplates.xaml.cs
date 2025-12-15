using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaskFlow.Models;

namespace TaskFlow.Resources
{
    public partial class TaskTemplates : ResourceDictionary
    {
        public TaskTemplates()
        {
            InitializeComponent();
        }

        // Drag & Drop start
        private void TaskCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed &&
                sender is FrameworkElement element &&
                element.DataContext is TaskItem task)
            {
                DragDrop.DoDragDrop(element, task, DragDropEffects.Move);
            }
        }

        // Exit edit mode when textbox loses focus
        private void TitleBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && tb.DataContext is TaskItem task)
            {
                task.IsEditing = false;
            }
        }
    }
}
