using MediatR;

namespace Assignment1CQRS.Application.Commands.CreateStudent
{
    public record CreateStudentCommand(int Id,string Name,string address,int age):IRequest<int>
    {


    }
}
