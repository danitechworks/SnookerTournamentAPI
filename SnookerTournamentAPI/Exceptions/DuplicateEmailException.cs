namespace SnookerTournamentAPI.Exceptions
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base($"A player with the email '{email}' already exists.") {}
    }
}