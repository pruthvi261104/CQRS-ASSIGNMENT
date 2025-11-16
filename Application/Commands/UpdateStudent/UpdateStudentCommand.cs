using MediatR;

namespace Assignment1CQRS.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id,string Name,string address,int age):IRequest<int>
    {

    }
}
