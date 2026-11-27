using LmsMobile.ViewModels;

namespace LmsMobile.Views;

public partial class ForgotPasswordPage : ContentPage
{
    public ForgotPasswordPage(ForgotPasswordViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    // Enter in Username moves to the note.
    private void OnUsernameCompleted(object? sender, EventArgs e) => NoteEditor.Focus();
}
