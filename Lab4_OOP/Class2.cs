using System;
using System.Collections.Generic;

namespace Lab4_OOP
{
    struct Comment
    {
        public string Author;
        public string Text;
        public DateTime Date;

        public Comment(string author, string text)
        {
            Author = author;
            Text = text;
            Date = DateTime.Now;
        }
    }

    class Post
    {
        public DateTime Date;
        public string Text;
        public int Likes;

        public List<Comment> Comments = new List<Comment>();
        public List<string> LikedUsers = new List<string>();

        public Post(string text)
        {
            Text = text;
            Date = DateTime.Now;
            Likes = 0;
        }

        public void Show()
        {
            Console.WriteLine($"Дата: {Date:dd.MM.yyyy HH:mm:ss}");
            Console.WriteLine($"Текст: {Text}");
            Console.WriteLine($"Лайки: {Likes}");
            Console.WriteLine($"Коментарі: {Comments.Count}");

            foreach (Comment comment in Comments)
            {
                Console.WriteLine(
                    $"{comment.Author}: {comment.Text} " +
                    $"({comment.Date:dd.MM.yyyy HH:mm})");
            }

            Console.WriteLine("000000000000000000");
        }

        public void AddLike(string nickname)
        {
            if (LikedUsers.Contains(nickname))
            {
                Console.WriteLine("Ви вже поставили лайк!");
                return;
            }

            LikedUsers.Add(nickname);
            Likes++;

            Console.WriteLine("Лайк додано!");
        }

        public void AddComment(string author, string text)
        {
            Comments.Add(new Comment(author, text));
            Console.WriteLine("Коментар додано!");
        }
    }

    class User
    {
        public string Name;
        public string Email;
        public string Nickname;

        public List<Post> Posts = new List<Post>();

        public User(string name, string email, string nickname)
        {
            Name = name;
            Email = email;
            Nickname = nickname;
        }

        public void CreatePost(string text)
        {
            Posts.Add(new Post(text));
        }

        public void DeletePost(int index)
        {
            if (index >= 0 && index < Posts.Count)
            {
                Posts.RemoveAt(index);
                Console.WriteLine("Пост видалено!");
            }
            else
            {
                Console.WriteLine("Пост не знайдено!");
            }
        }

        public void ShowLastFive()
        {
            Console.WriteLine($"\nКористувач: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Нікнейм: {Nickname}");

            if (Posts.Count == 0)
            {
                Console.WriteLine("Публікацій немає.");
                return;
            }

            int limit = Math.Max(0, Posts.Count - 5);

            for (int i = Posts.Count - 1; i >= limit; i--)
            {
                Console.WriteLine($"Пост №{i + 1}");
                Posts[i].Show();
            }
        }

        public void ShowAllPosts()
        {
            if (Posts.Count == 0)
            {
                Console.WriteLine("Публікацій немає.");
                return;
            }

            for (int i = 0; i < Posts.Count; i++)
            {
                Console.WriteLine($"Пост №{i + 1}");
                Posts[i].Show();
            }
        }
    }

    internal class Class2
    {
        static User[] users =
        {
            new User("Ілля", "illia@example.com", "@illia"),
            new User("Олександр", "alex@example.com", "@alex"),
            new User("Анна", "anna@example.com", "@anna")
        };

        static bool initialized = false;

        static void Initialize()
        {
            if (initialized)
                return;

            users[0].CreatePost("Вітаю всіх!");
            users[0].CreatePost("Вивчаю програмування.");

            users[1].CreatePost("Мій перший пост.");
            users[1].CreatePost("Сьогодні гарна погода.");
            users[1].CreatePost("Люблю комп'ютерні ігри.");
            users[1].CreatePost("Вивчаю мову C#.");
            users[1].CreatePost("Гарного всім дня!");
            users[1].CreatePost("Працюю над новим проєктом.");

            users[2].CreatePost("Люблю подорожувати.");
            users[2].CreatePost("Читаю цікаву книгу.");

            initialized = true;
        }

        static User? SelectUser(User? excluded = null)
        {
            Console.WriteLine("\nКористувачі:");

            for (int i = 0; i < users.Length; i++)
            {
                if (users[i] != excluded)
                {
                    Console.WriteLine(
                        $"{i + 1}. {users[i].Name} " +
                        $"({users[i].Nickname})");
                }
            }

            Console.Write("Оберіть користувача: ");

            if (int.TryParse(Console.ReadLine(), out int number)
                && number >= 1 && number <= users.Length
                && users[number - 1] != excluded)
            {
                return users[number - 1];
            }

            Console.WriteLine("Невірний вибір!");
            return null;
        }

        static Post? SelectPost(User user)
        {
            if (user.Posts.Count == 0)
            {
                Console.WriteLine("Публікацій немає.");
                return null;
            }

            user.ShowAllPosts();

            Console.Write("Введіть номер поста: ");

            if (int.TryParse(Console.ReadLine(), out int number)
                && number >= 1 && number <= user.Posts.Count)
            {
                return user.Posts[number - 1];
            }

            Console.WriteLine("Пост не знайдено!");
            return null;
        }

        public static void Run()
        {
            Initialize();

            User? current = SelectUser();

            if (current == null)
                return;

            while (true)
            {
                Console.WriteLine("\nСоціальна мережа");
                Console.WriteLine($"Ви увійшли як {current.Nickname}");
                Console.WriteLine("1. Переглянути останні 5 постів");
                Console.WriteLine("2. Поставити лайк");
                Console.WriteLine("3. Написати коментар");
                Console.WriteLine("4. Створити власний пост");
                Console.WriteLine("5. Видалити власний пост");
                Console.WriteLine("6. Переглянути власні пости");
                Console.WriteLine("7. Змінити користувача");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        {
                            User? other = SelectUser(current);
                            other?.ShowLastFive();
                            break;
                        }

                    case "2":
                        {
                            User? other = SelectUser(current);

                            if (other != null)
                            {
                                Post? post = SelectPost(other);
                                post?.AddLike(current.Nickname);
                            }

                            break;
                        }

                    case "3":
                        {
                            User? other = SelectUser(current);

                            if (other != null)
                            {
                                Post? post = SelectPost(other);

                                if (post != null)
                                {
                                    Console.Write("Введіть коментар: ");
                                    string text = Console.ReadLine() ?? "";

                                    if (!string.IsNullOrWhiteSpace(text))
                                    {
                                        post.AddComment(
                                            current.Nickname, text);
                                    }
                                }
                            }

                            break;
                        }

                    case "4":
                        {
                            Console.Write("Введіть текст поста: ");
                            string text = Console.ReadLine() ?? "";

                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                current.CreatePost(text);
                                Console.WriteLine("Пост створено!");
                            }

                            break;
                        }

                    case "5":
                        {
                            if (current.Posts.Count == 0)
                            {
                                Console.WriteLine("Публікацій немає.");
                                break;
                            }

                            current.ShowAllPosts();

                            Console.Write("Номер поста для видалення: ");

                            if (int.TryParse(
                                Console.ReadLine(), out int number))
                            {
                                current.DeletePost(number - 1);
                            }

                            break;
                        }

                    case "6":
                        current.ShowAllPosts();
                        break;

                    case "7":
                        {
                            User? selected = SelectUser();

                            if (selected != null)
                                current = selected;

                            break;
                        }

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}