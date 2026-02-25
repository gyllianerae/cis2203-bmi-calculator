using BMICalculatorMaui.Models;
using CommunityToolkit.Mvvm.Input;

namespace BMICalculatorMaui.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}