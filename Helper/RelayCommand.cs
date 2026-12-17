using System.Windows.Input;
namespace КоршиковТПБАИ2401Лаба1.Helper;
public class RelayCommand : ICommand {
 readonly Action action; readonly Func<bool> allowed;
 public RelayCommand(Action action, Func<bool> allowed=null) {this.action=action;this.allowed=allowed;}
 public bool CanExecute(object parameter)=>allowed?.Invoke()??true;
 public void Execute(object parameter)=>action();
 public event EventHandler CanExecuteChanged {add {CommandManager.RequerySuggested+=value;} remove {CommandManager.RequerySuggested-=value;}}
}