namespace YukiAssignmentBlog.Application.Interfaces
{
    public interface ICommandHandler<in TCommand, TResult>
    {
        Task<TResult> HandleAsync(TCommand command);
    }
}
