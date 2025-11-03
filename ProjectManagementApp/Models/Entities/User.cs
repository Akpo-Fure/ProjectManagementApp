namespace ProjectManagementApp.Models.Entities;

    public class User
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string Password { get; set; }

        public required DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
  

    public static User Create(string name, string email, string hashedPassword)
        {
            var now = DateTime.Now;
            return new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                Password = hashedPassword,
                CreatedAt = now,
                UpdatedAt = now
            };
       }

 };
