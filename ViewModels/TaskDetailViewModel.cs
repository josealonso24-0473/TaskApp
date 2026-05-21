using TaskApp.Models;
using TaskApp.Services;

namespace TaskApp.ViewModels
{
    [QueryProperty(nameof(TaskId), "taskId")]
    public class TaskDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private int _taskId;
        private string _name = string.Empty;
        private string _description = string.Empty;
        private bool _isCompleted;
        private bool _isNewTask = true;

        public int TaskId
        {
            get => _taskId;
            set
            {
                _taskId = value;
                if (value > 0)
                    LoadTaskCommand.Execute(null);
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                SetProperty(ref _name, value);
                SaveCommand.RaiseCanExecuteChanged();
            }
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set => SetProperty(ref _isCompleted, value);
        }

        public bool IsNewTask
        {
            get => _isNewTask;
            set => SetProperty(ref _isNewTask, value);
        }

        // ── Commands ─────────────────────────────────────────
        public RelayCommand LoadTaskCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public TaskDetailViewModel(DatabaseService db)
        {
            _db = db;

            LoadTaskCommand  = new RelayCommand(async () => await LoadTaskAsync());
            SaveCommand      = new RelayCommand(async () => await SaveTaskAsync(),
                                               () => !string.IsNullOrWhiteSpace(Name));
            CancelCommand    = new RelayCommand(async () => await CancelAsync());
        }

        private async Task LoadTaskAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var task = await _db.GetTaskByIdAsync(_taskId);
                if (task is not null)
                {
                    Name        = task.Name;
                    Description = task.Description;
                    IsCompleted = task.IsCompleted;
                    IsNewTask   = false;
                    Title       = "Editar Tarea";
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudo cargar la tarea: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SaveTaskAsync()
        {
            if (IsBusy) return;

            // Validación
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Validación",
                    "El nombre de la tarea es obligatorio.", "OK");
                return;
            }

            IsBusy = true;
            try
            {
                if (IsNewTask)
                {
                    var newTask = new TaskItem
                    {
                        Name        = Name.Trim(),
                        Description = Description.Trim(),
                        IsCompleted = IsCompleted
                    };
                    await _db.AddTaskAsync(newTask);
                }
                else
                {
                    var existing = await _db.GetTaskByIdAsync(_taskId);
                    if (existing is not null)
                    {
                        existing.Name        = Name.Trim();
                        existing.Description = Description.Trim();
                        existing.IsCompleted = IsCompleted;
                        await _db.UpdateTaskAsync(existing);
                    }
                }

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudo guardar la tarea: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
