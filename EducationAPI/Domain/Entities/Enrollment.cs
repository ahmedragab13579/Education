using System;

namespace Domain.Entities
{
    public class Enrollment
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid CourseId { get; private set; }
        public DateTime EnrollmentDate { get; private set; }
        public bool IsActive { get; private set; }

        private Enrollment() { } // For EF Core

        public Enrollment(Guid userId, Guid courseId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));

            if (courseId == Guid.Empty)
                throw new ArgumentException("CourseId cannot be empty.", nameof(courseId));

            Id = Guid.NewGuid();
            UserId = userId;
            CourseId = courseId;
            EnrollmentDate = DateTime.UtcNow;
            IsActive = true;
        }

        public void RevokeAccess()
        {
            IsActive = false;
        }
    }
}
