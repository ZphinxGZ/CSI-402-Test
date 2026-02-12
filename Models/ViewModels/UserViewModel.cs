namespace StudentApp.Models.ViewModels
{
    public class UserViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        // table data
        public List<UserViewModel> Users { get; set; } = new();
    }
}
