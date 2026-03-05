public class Program
{
    [Flags]
   public enum Permissions
    {
        None = 0,
Read = 1,
Write = 2,
Delete = 4,
Publish = 8,
Admin = 16
    }

    static void Main()
    {
        Permissions NormalUser = Permissions.Read | Permissions.Write;
        Permissions AdminUser = Permissions.Read | Permissions.Write | Permissions.Delete | Permissions.Publish | Permissions.Admin;

        Console.WriteLine("Can normal user delete?");
        CheckPermission(NormalUser, Permissions.Delete);

        Console.WriteLine("Can admin publish");
        CheckPermission(AdminUser, Permissions.Publish);

        Console.WriteLine("Can normal user read?");
        CheckPermission(NormalUser, Permissions.Read);


        void CheckPermission(Permissions userPermissions, Permissions requiredPermission)
        {
            if (userPermissions.HasFlag(requiredPermission))
            {
                Console.WriteLine("Access Granted");
            }
            else
            {
                Console.WriteLine("Access Denied");
            }
        }
    }
}