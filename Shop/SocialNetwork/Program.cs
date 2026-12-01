internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        User olena = new User("Олена Коваль", "olena@mail.com", "@olena");
        User ivan = new User("Іван Петренко", "ivan@mail.com", "@ivan");
        User maria = new User("Марія Шевченко", "maria@mail.com", "@maria");

        Console.WriteLine("Користувачі соцмережі:");
        PrintUser(olena);
        PrintUser(ivan);
        PrintUser(maria);
        Console.WriteLine();

        // Іван має 7 постів з різними датами
        for (int i = 1; i <= 7; i++)
            ivan.AddPost(new Post("Пост Івана номер " + i, DateTime.Now.AddDays(-(8 - i))));

        PrintHeader("1. Олена дивиться останні 5 постів Івана");
        List<Post> lastPosts = ivan.GetLastPosts(5);
        PrintPosts(lastPosts);

        Post target = lastPosts[0]; // найновіший пост Івана

        PrintHeader("2. Олена і Марія ставлять лайки та пишуть коментарі до найновішого поста Івана");
        olena.Like(target);
        maria.Like(target);
        olena.AddComment(target, "Класний пост!");
        maria.AddComment(target, "Повністю згодна з Оленою");
        PrintPost(target);

        PrintHeader("3. Олена створює собі новий пост");
        Post newPost = olena.CreatePost("Мій перший пост у цій мережі");
        PrintPosts(olena.Posts);

        PrintHeader("4. Олена видаляє свій пост");
        bool deleted = olena.DeletePost(newPost.Id);
        Console.WriteLine(deleted ? "Пост видалено." : "Пост не знайдено.");
        Console.WriteLine("Постів у Олени тепер: " + olena.Posts.Count);
        Console.WriteLine();

        PrintHeader("5. Останні 5 постів Івана після лайків і коментарів");
        PrintPosts(ivan.GetLastPosts(5));
    }

    static void PrintHeader(string text)
    {
        Console.WriteLine("=== " + text + " ===");
        Console.WriteLine();
    }

    static void PrintUser(User user)
    {
        Console.WriteLine($"{user.Name}, {user.Email}, {user.Nickname}");
    }

    static void PrintPost(Post post)
    {
        Console.WriteLine($"[Пост #{post.Id}] Дата: {post.CreatedAt.ToString("dd.MM.yyyy HH:mm")}");
        Console.WriteLine($"Текст: {post.Text}");
        Console.WriteLine($"Лайків: {post.Likes}");
        Console.WriteLine($"Коментарів: {post.Comments.Count}");
        foreach (Comment comment in post.Comments)
            Console.WriteLine($"   - {comment.Author}: {comment.Text} ({comment.CreatedAt.ToString("dd.MM.yyyy HH:mm")})");
        Console.WriteLine();
    }

    static void PrintPosts(List<Post> posts)
    {
        if (posts.Count == 0)
        {
            Console.WriteLine("Постів немає.");
            Console.WriteLine();
            return;
        }

        foreach (Post post in posts)
            PrintPost(post);
    }
}

class User
{
    public string Name { get; }
    public string Email { get; }
    public string Nickname { get; }
    public List<Post> Posts { get; } = new List<Post>();

    public User(string name, string email, string nickname)
    {
        Name = name;
        Email = email;
        Nickname = nickname;
    }

    public void AddPost(Post post)
    {
        Posts.Add(post);
    }

    // Створити собі новий пост
    public Post CreatePost(string text)
    {
        Post post = new Post(text, DateTime.Now);
        Posts.Add(post);
        return post;
    }

    // Видалити свій пост за номером
    public bool DeletePost(int postId)
    {
        for (int i = 0; i < Posts.Count; i++)
        {
            if (Posts[i].Id == postId)
            {
                Posts.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // Останні N постів (від найновішого)
    public List<Post> GetLastPosts(int count)
    {
        List<Post> sorted = new List<Post>(Posts);
        sorted.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

        if (sorted.Count > count)
            sorted.RemoveRange(count, sorted.Count - count);

        return sorted;
    }

    // Лайк поста іншого користувача
    public void Like(Post post)
    {
        post.Likes++;
    }

    // Коментар до поста іншого користувача
    public void AddComment(Post post, string text)
    {
        post.Comments.Add(new Comment(Nickname, text, DateTime.Now));
    }
}

class Post
{
    private static int _nextId = 1;

    public int Id { get; }
    public DateTime CreatedAt { get; }
    public string Text { get; }
    public int Likes { get; set; }
    public List<Comment> Comments { get; } = new List<Comment>();

    public Post(string text, DateTime createdAt)
    {
        Id = _nextId++;
        Text = text;
        CreatedAt = createdAt;
        Likes = 0;
    }
}

struct Comment
{
    public string Author;
    public string Text;
    public DateTime CreatedAt;

    public Comment(string author, string text, DateTime createdAt)
    {
        Author = author;
        Text = text;
        CreatedAt = createdAt;
    }
}
