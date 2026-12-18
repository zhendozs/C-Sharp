using WebLabsV06.Models;
namespace WebLabsV06.Services;

// Каталог книг (данные хранятся в памяти)
public static class BookCatalog
{
    public static readonly List<Book> All = new()
    {
        new Book { Id = 1, Title = "Мастер и Маргарита", Author = "М. Булгаков", Genre = "Классика", Price = 450, Description = "Дьявол приезжает в Москву 1930-х, а параллельно разворачивается история Пилата." },
        new Book { Id = 2, Title = "Преступление и наказание", Author = "Ф. Достоевский", Genre = "Классика", Price = 390, Description = "Психологический роман о студенте, совершившем убийство, и его расплате." },
        new Book { Id = 3, Title = "Евгений Онегин", Author = "А. Пушкин", Genre = "Классика", Price = 320, Description = "Роман в стихах о любви, дружбе и несостоявшемся счастье." },
        new Book { Id = 4, Title = "1984", Author = "Дж. Оруэлл", Genre = "Фантастика", Price = 410, Description = "Антиутопия о тоталитарном обществе, где следят за каждым шагом." },
        new Book { Id = 5, Title = "Дюна", Author = "Ф. Герберт", Genre = "Фантастика", Price = 690, Description = "Борьба домов за пустынную планету, на которой добывают пряность." },
        new Book { Id = 6, Title = "Понедельник начинается в субботу", Author = "А. и Б. Стругацкие", Genre = "Фантастика", Price = 380, Description = "Весёлая повесть о сотрудниках института чародейства и волшебства." },
        new Book { Id = 7, Title = "Убийство в «Восточном экспрессе»", Author = "А. Кристи", Genre = "Детектив", Price = 350, Description = "Пуаро расследует убийство в поезде, застрявшем в снегах." },
        new Book { Id = 8, Title = "Собака Баскервилей", Author = "А. Конан Дойл", Genre = "Детектив", Price = 340, Description = "Холмс и Ватсон разгадывают тайну семейного проклятия." },
        new Book { Id = 9, Title = "Чистый код", Author = "Р. Мартин", Genre = "Программирование", Price = 1290, Description = "Практические приёмы написания понятного и поддерживаемого кода." },
        new Book { Id = 10, Title = "Грокаем алгоритмы", Author = "А. Бхаргава", Genre = "Программирование", Price = 990, Description = "Иллюстрированное введение в алгоритмы и структуры данных." }
    };

    public static IEnumerable<string> Genres => All.Select(b => b.Genre).Distinct();
    public static Book Find(int id) => All.FirstOrDefault(b => b.Id == id);
}
