using TaskApp.Views;

namespace TaskApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute("taskdetail", typeof(TaskDetailPage));
        }
    }
}
