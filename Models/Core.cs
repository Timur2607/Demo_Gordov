using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Core
    {
        public static DemoEntities Context = new DemoEntities();
        public static User AppUser;
    }
}
