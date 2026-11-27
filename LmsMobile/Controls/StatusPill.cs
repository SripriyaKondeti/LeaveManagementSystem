using LmsMobile.Converters;
using Microsoft.Maui.Controls.Shapes;

namespace LmsMobile.Controls;

// Rounded status chip (Pending / Approved / Rejected / Active / Inactive).
// The text is always shown, so status never relies on colour alone.
public class StatusPill : Border
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(StatusPill), "",
        propertyChanged: (b, _, v) => ((StatusPill)b).Update((string?)v));

    private readonly Label _label = new()
    {
        TextColor = Colors.White,
        FontSize = 12,
        FontFamily = "OpenSansSemibold",
        LineBreakMode = LineBreakMode.NoWrap,
        HorizontalTextAlignment = TextAlignment.Center
    };

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public StatusPill()
    {
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 12 };
        Padding = new Thickness(10, 3);
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        Content = _label;
    }

    private void Update(string? text)
    {
        _label.Text = text ?? "";
        BackgroundColor = StatusToColorConverter.ColorFor(text);
        SemanticProperties.SetDescription(this, $"Status: {text}");
    }
}
