namespace VentusTechExam.Domain.Exceptions;

public class DuplicateTaskTitleException : DomainException
{
    public DuplicateTaskTitleException(string title) 
        : base($"No se permiten tareas con el mismo título ('{title}') para un mismo usuario.")
    {
    }
}
