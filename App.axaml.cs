using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;
using BookTrack.Views;
using System;

namespace BookTrack;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var library = new Library();
            library.AddItem(new Comic("Люди Икс", "Джек Кирби", 3));
            library.AddItem(new Comic("Железный человек", "Стив Дитко", 4));
            library.AddItem(new Comic("Супермен", "Джим Ли", 5));
            library.AddItem(new Comic("Фантастическая четвёрка", "Джек Кирби", 6));
            library.AddItem(new Book("Мёртвые души", "Николай Гоголь", 352, "Сатира", "978-5-17-098901-2"));
            library.AddItem(new Book("Преступление и наказание", "Федор Достоевский", 672, "Драма", "978-5-17-099012-3"));
            library.AddItem(new Book("Шинель", "Николай Гоголь", 96, "Повесть", "978-5-17-100123-4"));
            library.AddItem(new Book("Маленький принц", "Антуан де Сент-Экзюпери", 112, "Сказка", "978-5-17-101234-5")); 

            library.AddItem(new Magazine("National Geographic", 1, new DateTime(2025, 3, 15)));
            library.AddItem(new Magazine("Наука и жизнь", 2, new DateTime(2025, 2, 10)));
            library.AddItem(new Magazine("Вокруг света", 3, new DateTime(2025, 5, 5)));
            library.AddItem(new Magazine("Forbes", 4, new DateTime(2025, 4, 12)));
            var mainViewModel = new MainViewModel(library);
            var mainWindow = new MainWindow();

            mainWindow.InitializeLibrary(library, mainViewModel);

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}