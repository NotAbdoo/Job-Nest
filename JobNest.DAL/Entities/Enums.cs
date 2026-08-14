namespace JobNest.DAL.Entities
{
    public enum UserRole
    {
        JobSeeker = 1,
        Employer = 2,
        Admin = 3
    }

    public enum JobType
    {
        FullTime = 1,
        PartTime = 2,
        Contract = 3,
        Remote = 4,
        Hybrid = 5
    }

    public enum ExperienceLevel
    {
        EntryLevel = 1,
        MidLevel = 2,
        Senior = 3,
        Executive = 4
    }

    public enum ApplicationStatus
    {
        Pending = 1,
        Reviewed = 2,
        Interviewing = 3,
        Accepted = 4,
        Rejected = 5
    }
}
