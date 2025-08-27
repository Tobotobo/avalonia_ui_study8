using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Declarative;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Layout;
using System.Diagnostics;

namespace DotNetStudy;

public class CounterPage : ComponentBase
{
    private int count = 0;

    protected override object Build() =>
        new StackPanel()
            .Children(
                new TextBlock()
                    .Text(() => $"Count: {count}"),
                new Button()
                    .Content("Click me")
                    .OnClick(e =>
                    {
                        count++;
                        StateHasChanged();
                    })
            );
}