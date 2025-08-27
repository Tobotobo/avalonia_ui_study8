using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Declarative;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Layout;

namespace DotNetStudy;

public class MainView : ComponentBase
{
    private Dictionary<Type, Control> Pages { get; } = new();
    private Control CurrentPage { get; set; } = default!;

    private void NavigateTo<TPage>() where TPage : Control
    {
        var pageType = typeof(TPage);
        if (!Pages.TryGetValue(pageType, out var page))
        {
            page = New<TPage>();
            Pages.Add(pageType, page);
        }
        if (CurrentPage != page)
        {
            CurrentPage = page;
            StateHasChanged();
        }
    }

    protected override void OnCreated()
    {
        base.OnCreated();
        NavigateTo<CounterPage>();
    }

    // protected override object Build()
    //     => New<SimpleComponent>() // creates Child SimpleComponent and injects it's dependencies into constructor
    //         .Name("MainView"); //set component name



    protected override object Build() =>
        new Grid().Cols("150, *")
            .BindClass(() => Bounds.Width < 400, "narrow")
            .Children(
                new StackPanel()
                    .Name("SideBar")
                    .Background(Brushes.CadetBlue)
                    .Children([
                        new TextBlock()
                            .Name("title")
                            .Margin(top: 16, left: 16) //partial margin defined with named arguments
                            .Text("Sidebar"),
                        // new Button()
                        //     .Content("SimpleComponent")
                        //     .OnClick(e => NavigateTo<SimpleComponent>()),
                        new Button()
                            .Content("Counter")
                            .OnClick(e => NavigateTo<CounterPage>()),
                        new Button()
                            .Content("TODO")
                            .OnClick(e => NavigateTo<TodoPage>()),
                    ]),
                new ContentControl().Col(1)
                    .Content(() => CurrentPage)
            );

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