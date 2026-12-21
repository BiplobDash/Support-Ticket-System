
namespace SupportTicketSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; private set; } = null!;
        public string UserName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PhoneNumber {  get; private set; } = null!;
        public string PasswordHash {  get; private set; } = null!;
        public UserRole Role { get; private set; }

        public User() : base(Guid.NewGuid()) { }

    }
}
