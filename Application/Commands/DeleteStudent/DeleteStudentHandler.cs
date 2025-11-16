
using Assignment1CQRS.Application.Queries.GetAllStudents;
using Assignment1CQRS.Data;
using Assignment1CQRS.Models;
using MediatR;
namespace Assignment1CQRS.Application.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, int>
    {
        private readonly AppDbContext _context;

        public DeleteStudentHandler(AppDbContext context) { 
          _context = context;
        }

        public async Task<int> Handle(DeleteStudentCommand request,CancellationToken cancellationToken)
        {
            var student=await _context.Students.FindAsync(request.Id,cancellationToken);

            if (student == null) return 0;

            _context.Students.Remove(student);

            await _context.SaveChangesAsync();

            return student.Id;
         }

    }
    
}
