

namespace Modulo.Models
{
    public class SenhaResetToken
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public bool Used { get; set; }

        public User User { get; set; }
    }
}