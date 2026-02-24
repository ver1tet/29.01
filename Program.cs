using ConsoleApp24;
using ConsoleApp24.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

using var db = new MoviesContext();
db.Database.EnsureCreated();

User? currentUser = null;

while (true)
{
    Console.Clear();
    if (currentUser == null)
    {
        Console.WriteLine("1. Регистрация\n2. Авторизация\n0. Выход");
        var choice = Console.ReadLine();
        if (choice == "1") Register();
        else if (choice == "2") Login();
        else if (choice == "0") break;
    }
    else
    {
        Console.WriteLine($"--- Профиль: {currentUser.Username} ---");
        Console.WriteLine("1. Добавить фильм\n2. Мои фильмы\n3. Удалить свой фильм\n4. Редактировать профиль\n5. Выход из аккаунта");
        var choice = Console.ReadLine();
        if (choice == "1") AddMovie();
        else if (choice == "2") ShowMyMovies();
        else if (choice == "3") DeleteMovie();
        else if (choice == "4") EditProfile();
        else if (choice == "5") currentUser = null;
    }
}

void Register()
{
    Console.Write("Username: "); string name = Console.ReadLine()!;
    Console.Write("Email: "); string email = Console.ReadLine()!;
    Console.Write("Password: "); string pass = Console.ReadLine()!;

    db.Users.Add(new User { Username = name, Email = email, Password = pass });
    db.SaveChanges();
    Console.WriteLine("Успешно! Нажмите клавишу..."); Console.ReadKey();
}

void Login()
{
    Console.Write("Username: "); string name = Console.ReadLine()!;
    Console.Write("Password: "); string pass = Console.ReadLine()!;

    currentUser = db.Users.FirstOrDefault(u => u.Username == name && u.Password == pass);
    if (currentUser == null) Console.WriteLine("Ошибка входа!");
    else Console.WriteLine("Добро пожаловать!");
    Console.ReadKey();
}

void AddMovie()
{
    Console.Write("Название фильма: "); string title = Console.ReadLine()!;
    Console.Write("Год: "); int year = int.Parse(Console.ReadLine()!);
    Console.Write("Описание: "); string desc = Console.ReadLine()!;

    db.Movies.Add(new Movie
    {
        Title = title,
        ReleaseYear = year,
        Description = desc,
        UserId = currentUser!.Id
    });
    db.SaveChanges();
    Console.WriteLine("Фильм добавлен!"); Console.ReadKey();
}

void ShowMyMovies()
{
    var movies = db.Movies.Where(m => m.UserId == currentUser!.Id).ToList();
    foreach (var m in movies) Console.WriteLine($"[{m.Id}] {m.Title} ({m.ReleaseYear})");
    Console.ReadKey();
}

void DeleteMovie()
{
    Console.Write("Введите ID фильма для удаления: ");
    int id = int.Parse(Console.ReadLine()!);

    var movie = db.Movies.FirstOrDefault(m => m.Id == id && m.UserId == currentUser!.Id);

    if (movie != null)
    {
        db.Movies.Remove(movie);
        db.SaveChanges();
        Console.WriteLine("Удалено.");
    }
    else Console.WriteLine("Фильм не найден или он не ваш!");
    Console.ReadKey();
}

void EditProfile()
{
    Console.Write("Новый Username (оставьте пустым чтобы не менять): ");
    string newName = Console.ReadLine()!;
    if (!string.IsNullOrEmpty(newName)) currentUser!.Username = newName;

    Console.Write("Новый Email: ");
    string newEmail = Console.ReadLine()!;
    if (!string.IsNullOrEmpty(newEmail)) currentUser!.Email = newEmail;

    db.Users.Update(currentUser!);
    db.SaveChanges();
    Console.WriteLine("Данные обновлены!"); Console.ReadKey();
}