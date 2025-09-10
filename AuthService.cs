namespace BookManagerApp.Services
{
    public static class AuthService
    {
        private const string AdminPassword = "preran"; // change this

        public static bool LoginAsAdmin()
        {
        

            Console.Write("Enter Admin Password: ");
            string pwd = Console.ReadLine();
            return pwd == AdminPassword;
        }
    }
}
