using System;
using System.Collections.Generic;
using System.Text;

namespace Aniver.EFCore
{
    public static class AppConfig
    {
        public static string GetConnectionString()
        {
            return "server=localhost;database=vaquinha;user=root;password=98071011;";

        }
    }
}
