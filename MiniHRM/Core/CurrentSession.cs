using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniHRM.Models;

namespace MiniHRM.Core
{
    public static class CurrentSession
    {
        public static User? LoggedInUser { get; set; }
        public static bool IsAdmin => LoggedInUser?.Role == "Admin";
    }
}
