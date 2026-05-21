using TaskApp.ViewModels;

namespace TaskApp.Views
{
    public partial class TaskDetailPage : ContentPage
    {
        public TaskDetailPage(TaskDetailViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;

            // Set default title for new tasks
            if (vm.IsNewTask)
                vm.Title = "Nueva Tarea";
        }
    }
}
