using ExamApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ExamApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public UserRole Role { get; private set; }
        public UserStatus Status { get; private set; }
        public DateTime? EmailVerifiedAt { get; private set; }
        public int FailedLoginAttempts { get; private set; }
        public DateTime? LockedUntil { get; private set; }
        public bool IsLocked =>
                         LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private User()
        {
        } 
        public User(string fullName, string email, string passwordHash, UserRole role)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            if (!Enum.IsDefined(role))
            {
                throw new ArgumentException("Invalid user role.", nameof(role));
            }

            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            Status = UserStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }
        public void VerifyEmail()
        {
            if(Status !=UserStatus.Pending)
            {
                throw new InvalidOperationException("Only pending users can verify their email.");
            }

            var now = DateTime.UtcNow;
            
            EmailVerifiedAt = now;
            Status = UserStatus.Active;
            UpdatedAt = now;
        }

        public void RecordFailedLoginAttempt()
        {
            if (IsLocked)
            {
                throw new InvalidOperationException("User account is locked.");
            }

            if (LockedUntil.HasValue)
            {
                LockedUntil = null;
                FailedLoginAttempts = 0;
            }

            FailedLoginAttempts++;

            var now = DateTime.UtcNow;
            UpdatedAt = now;

            if (FailedLoginAttempts >= 5)
            {
                LockedUntil = now.AddMinutes(15);
            }
        }

        public void RecordSuccessfulLogin()
        {
            EnsureCanLogin();
            FailedLoginAttempts = 0;
            LockedUntil = null;
            UpdatedAt = DateTime.UtcNow;          
        }      

        public void EnsureCanLogin()
        {
            if(Status!=UserStatus.Active)
            {
                throw new InvalidOperationException("User account is not active.");
            }
            if (IsLocked)
            {
                throw new InvalidOperationException("User account is locked.");
            }
        }

        public void ChangePassword(string newPasswordHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newPasswordHash);

            PasswordHash = newPasswordHash;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
