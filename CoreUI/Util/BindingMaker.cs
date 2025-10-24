using System.Windows;
using System.Windows.Data;

namespace CoreUI.Util;

public static class BindingMaker
{
    public static void Bind(
        DependencyObject target,
        DependencyProperty targetProp,
        DependencyObject source,
        DependencyProperty sourceProp,
        BindingMode mode = BindingMode.TwoWay,
        UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.PropertyChanged
    )
    {
        Binding binding = new()
        {
            Source = source,
            Path = new PropertyPath(sourceProp),
            Mode = mode,
            UpdateSourceTrigger = updateSourceTrigger,
        };

        BindingOperations.SetBinding(target, targetProp, binding);
    }

    public static void Bind(
        DependencyObject target,
        DependencyProperty targetProp,
        object source,
        string sourcePropName,
        BindingMode mode = BindingMode.TwoWay,
        UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.PropertyChanged
    )
    {
        Binding binding = new()
        {
            Source = source,
            Path = new PropertyPath(sourcePropName),
            Mode = mode,
            UpdateSourceTrigger = updateSourceTrigger,
        };

        BindingOperations.SetBinding(target, targetProp, binding);
    }
}
