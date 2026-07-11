namespace FitRoute.Models
{
    public enum RoleType
    {
        SystemAdmin = 1,
        GymAdmin = 2,
        Trainer = 3,
        Receptionist = 4,
        Member = 5
    }

    public enum GymStatus
    {
        PendingApproval = 1,
        ApprovedWaitingSubscription = 2,
        Active = 3,
        Suspended = 4,
        Rejected = 5
    }

    public enum ApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }

    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        PendingReview = 4
    }
}