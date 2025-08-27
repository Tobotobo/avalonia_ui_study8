using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Declarative;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Layout;
using System.Diagnostics;

namespace DotNetStudy;

public class TodoPage : ComponentBase
{
    private TodoState state { get; } = new();

    protected override object Build() =>
        new StackPanel()
            .VerticalAlignment(VerticalAlignment.Center)
            .HorizontalAlignment(HorizontalAlignment.Center)
            .Children([
                new TextBox()
                    .Text(() => state.InputTodo.Title, onChanged: text =>
                    {
                        state.UpdateInputTodo(state.InputTodo with { Title = text });
                        StateHasChanged();
                    }),
                new Button()
                    .Content("追加").FontFamily("Inter")
                    .OnClick(e =>
                    {
                        state.AddTodo();
                        StateHasChanged();
                    }),
                new ListBox()
                    .ItemsSource(() => state.Todos),
                // new DataGrid()
                //     .AutoGenerateColumns(true)
                //     .ItemsSource(() => state.Todos)
            ]);

    protected override StyleGroup? BuildStyles() =>
    [
        new Style<Button>(x => x.Class(":pointerover").Descendant())
            .Background(Brushes.LightBlue),

        new Style<Button>()
            .Margin(6)
            .Background(Brushes.DarkSalmon),

        new Style<TextBlock>(s => s.OfType<StackPanel>().Name("SideBar").Descendant())
            .FontSize(16)
            .Foreground(Brushes.White),

        new StyleGroup(x => x.Class("narrow").Descendant())
        {
            new Style<StackPanel>(s => s.Name("SideBar"))
                .IsVisible(false)
        }
    ];
}