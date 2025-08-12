using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASMPART1DTB
{
    internal class CurrentUser
    {
        public static string EmployeeName { get; set; }
        public static string Role { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        // Hàm để xóa thông tin khi đăng xuất
        public static void Clear()
        {
            EmployeeName = null;
            Role = null;
        }


    }
}
