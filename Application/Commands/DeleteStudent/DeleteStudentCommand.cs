using MediatR;
namespace Assignment1CQRS.Application.Commands.DeleteStudent
{
    public record DeleteStudentCommand(int Id):IRequest<int>
    {
    }
}
