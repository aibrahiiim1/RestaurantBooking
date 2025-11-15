using System.Security.Cryptography;
using System.Text;

namespace RestaurantBooking.UI.Controllers
{
    public class clsPasswordHashing
    {
        public static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                return BitConverter.ToString(hashBytes).Replace("-","").ToLower();
            }
        }
    }
}
