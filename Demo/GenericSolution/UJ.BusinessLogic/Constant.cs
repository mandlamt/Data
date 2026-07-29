using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{
    public class Constants
    {
        public const string Success = "Success";
        public const string Error = "Error";
        public const string Failure = "Failure";
        public const string FriendlyError = "An error has occured, developer has been notified";
    }

    public enum Suite
    {
        Active = 0,
        Inactive = 1,
        Deleted = 2,
    }
}
