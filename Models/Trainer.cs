namespace G_NET106_MVC_03.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
