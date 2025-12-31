using Studim.Api.Domain;
using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.GetStatus;
using Studim.Api.Features.Student.Update;
using Studim.Api.Features.Student.UpdateStatus;

namespace Studim.Api.Features.Student;

public static class StudentMapper
{
    #region Student ToDomain

    public static Domain.Student ToDomain(
        this CreateStudentRequest request, 
        long invitationId) 
        => Domain.Student.CreateFromInvitation(
            email: request.Email, 
            firstName: request.FirstName, 
            lastName: request.LastName, 
            invitationId: invitationId);
    
    #endregion
    
    #region Student ToResponse
    
    public static CreateStudentResponse ToResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);

    public static GetStudentResponse ToGetResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);

    public static UpdateStudentResponse ToUpdateResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);
    
    #endregion
    
    #region Student Status History ToDomain
    public static StudentStatusHistory ToDomain(
        this UpdateStatusRequest request, 
        long studentId, 
        StudentStatus previousStatus) 
        => StudentStatusHistory.Create(
            studentId: studentId, 
            fromStatus: previousStatus, 
            toStatus: request.Status, 
            comment: request.Comment);
    #endregion
    
    #region Student Status History ToResponse
    public static UpdateStatusResponse ToResponse(
        this Domain.Student student,
        StudentStatus previousStatus,
        IReadOnlyList<StudentStatus> allowedNextStatuses)
        => new(
            StudentId: student.Id,
            PreviousStatus: previousStatus,
            CurrentStatus: student.Status,
            AllowedNextStatuses: allowedNextStatuses);
    
    public static StatusHistoryResponse ToResponse(
        this StudentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.Comment,
            history.CreatedAt);
    
    #endregion
}