using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace КоршиковТПБАИ2401Лаба1.Helper;
public class Notify : INotifyPropertyChanged {
 public event PropertyChangedEventHandler PropertyChanged;
 protected void Set<T>(ref T field,T value,[CallerMemberName] string name="") { field=value; PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name)); }
}