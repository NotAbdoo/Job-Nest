namespace JobNest.DAL.Entities
{
    public class UserSkill
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int SkillId { get; set; }
        public Skill? Skill { get; set; }

        public int ExperienceYears { get; set; } = 1;
    }
}
