namespace UserManagementAPI.Models
{
    public class User
    {
        required public string Username { get; set; }   // Unique identifier for the user
        public int UserAge { get; set; }       // Age of the user
    }
}
