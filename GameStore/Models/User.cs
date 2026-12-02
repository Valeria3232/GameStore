namespace GameStore.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } // Имя
        public string Email { get; set; } // Почта
        public string Password { get; set; } // Пароль (для лабы пока так)
        public string Role { get; set; } // Роль (Admin или User)
    }
}
