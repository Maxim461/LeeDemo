using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.Context;
using AvaloniaApplication1.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System;

namespace AvaloniaApplication1;

public partial class RegistrationWindow : Window
{
    public RegistrationWindow()
    {
        InitializeComponent();
    }

    private void ButtonClick1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void ButtonClick2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (TextBoxLogin.Text != null && TextBlockPassword.Text != null)
        {
            ForleeContext context = new ForleeContext();

            User users = new User()
            {
                Id = 1,
                Name = TextBoxLogin.Text,
                Password = TextBoxPassword.Text,
                Familia = TextBoxFamilia.Text,
                Pochta = TextBoxPochta.Text,
                Data = null
            };

            context.Users.Add(users);
            context.SaveChanges();

        }
    }

    
}