using Studim.Api.Domain;
using Studim.Api.Features.Address;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Curator;
using Studim.Api.Features.User;

namespace Studim.Api.Features.Student;

public static class StudentMapper
{
    #region Student Mappings

    public static Domain.Student ToDomain(
        this StudentCreateRequest request, long userId) 
        => Domain.Student.CreateFromInvitation(
            userId: userId,
            dateOfBirth: request.DateOfBirth,
            firstName: request.FirstName,
            lastName: request.LastName);

    public static StudentResponse ToResponse(
        this Domain.Student student)
        => new(
            student.Id,
            student.DateOfBirth,
            student.CuratorId,
            student.FirstName,
            student.LastName);

    public static StudentDetailResponse ToDetailResponse(
        this Domain.Student student)
        => new(
            student.Id,
            student.FirstName,
            student.LastName,
            student.DateOfBirth,
            student.User!.ToResponse(),
            student.Curator?.ToResponse(),
            student.Status,
            student.StatusChangedAt,
            student.CreatedAt,
            student.UpdatedAt);

    public static StudentListItem ToListItem(
        this Domain.Student student)
        => new(
            student.Id,
            student.DateOfBirth,
            student.User!.ToResponse(),
            student.Curator?.ToResponse(),
            student.Contacts.Select(c => c.ToListItem()).ToList(),
            student.Addresses.Select(c => c.ToListItem()).ToList(),
            student.Status,
            student.FirstName,
            student.LastName);

    #endregion

    #region Student Status Mappings

    public static StudentStatusUpdateResponse ToStatusUpdateResponse(
        this Domain.Student student,
        StudentStatus previousStatus,
        IReadOnlyList<StudentStatus> allowedNextStatuses)
        => new(
            StudentId: student.Id,
            PreviousStatus: previousStatus,
            CurrentStatus: student.Status,
            AllowedNextStatuses: allowedNextStatuses);

    public static StudentStatusHistoryItem ToHistoryItem(
        this StudentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.CreatedAt);

    #endregion
}
