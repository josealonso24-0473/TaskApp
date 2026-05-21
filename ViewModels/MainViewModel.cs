using System.Collections.ObjectModel;
using TaskApp.Models;
using TaskApp.Services;

namespace TaskApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private ObservableCollection<TaskItem> _tasks = new();
        private TaskItem? _selectedTask;

        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set => SetProperty(ref _tasks, value);
        }

        public TaskItem? SelectedTask
        {
            get => _selectedTask;
            set => SetProperty(ref _selectedTask, value);
        }

        // ── Commands ─────────────────────────────────────────
        public RelayCommand LoadTasksCommand { get; }
        public RelayCommand AddTaskCommand { get; }
        public RelayCommand<TaskItem> SelectTaskCommand { get; }
        public RelayCommand<TaskItem> DeleteTaskCommand { get; }
        public RelayCommand<TaskItem> ToggleCompleteCommand { get; }

        public MainViewModel(DatabaseService db)
        {
            _db = db;
            Title = "Mis Tareas";

            LoadTasksCommand  = new RelayCommand(async () => await LoadTasksAsync());
            AddTaskCommand    = new RelayCommand(async () => await NavigateToAddAsync());
            SelectTaskCommand = new RelayCommand<TaskItem>(async t => await NavigateToEditAsync(t));
            DeleteTaskCommand = new RelayCommand<TaskItem>(async t => await DeleteTaskAsync(t));
            ToggleCompleteCommand = new RelayCommand<TaskItem>(async t => await ToggleCompleteAsync(t));
        }

        // ── Data Methods ─────────────────────────────────────
        public async Task LoadTasksAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var items = await _db.GetAllTasksAsync();
                Tasks = new ObservableCollection<TaskItem>(items);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudieron cargar las tareas: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task NavigateToAddAsync()
        {
            await Shell.Current.GoToAsync("taskdetail");
        }

        private async Task NavigateToEditAsync(TaskItem? task)
        {
            if (task is null) return;
            await Shell.Current.GoToAsync($"taskdetail?taskId={task.Id}");
        }

        private async Task DeleteTaskAsync(TaskItem? task)
        {
            if (task is null) return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Eliminar tarea",
                $"¿Deseas eliminar \"{task.Name}\"?",
                "Eliminar", "Cancelar");

            if (!confirm) return;

            try
            {
                await _db.DeleteTaskAsync(task);
                Tasks.Remove(task);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudo eliminar la tarea: {ex.Message}", "OK");
            }
        }

        private async Task ToggleCompleteAsync(TaskItem? task)
        {
            if (task is null) return;
            try
            {
                task.IsCompleted = !task.IsCompleted;
                await _db.UpdateTaskAsync(task);
                // Refresh to re-sort / refresh UI
                await LoadTasksAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudo actualizar la tarea: {ex.Message}", "OK");
            }
        }
    }
}
