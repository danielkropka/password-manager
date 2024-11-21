using System.Security.Principal;

namespace Password_Manager.Library
{
    public class UserIdentifier
    {
        public static string GetUserIdentifier()
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            return identity.User.Value;
        }
    }
}
