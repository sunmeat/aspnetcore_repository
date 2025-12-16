using Microsoft.EntityFrameworkCore;

namespace mvc.Repository
{
    // конкретний репозиторій для роботи з даними студентів.
    // реалізує інтерфейс IRepository для абстракції доступу до БД.
    public class StudentRepository : IRepository
    {
        // поле зберігає контекст БД (Entity Framework), який інжектується через DI.
        // потрібне для виконання всіх операцій з базою даних (читання, запис, тощо).
        // readonly — щоб контекст не можна було випадково замінити після створення репозиторію.
        private readonly StudentContext _context;

        public StudentRepository(StudentContext context)
        {
            _context = context; // зберігає переданий контекст бази даних
        }

        public async Task<List<Student>> GetStudentList()
        {
            return await _context.Students.ToListAsync(); // повертає список усіх студентів
        }

        public async Task<Student> GetStudent(int id)
        {
            // знаходить студента за ідентифікатором, може повернути null, якщо не знайдено
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                throw new InvalidOperationException($"Студента з айді {id} не знайдено.");
            return student;
        }

        public async Task Create(Student c)
        {
            await _context.Students.AddAsync(c); // додає нового студента до контексту
        }

        public void Update(Student c)
        {
            _context.Entry(c).State = EntityState.Modified; // позначає сутність як змінену
        }

        public async Task Delete(int id)
        {
            Student? c = await _context.Students.FindAsync(id); // шукає студента для видалення
            if (c != null)
                _context.Students.Remove(c); // видаляє знайденого студента
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync(); // зберігає всі зміни в базі даних
        }
    }
}