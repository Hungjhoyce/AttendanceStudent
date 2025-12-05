using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace AttendanceStudent.Models
{
    public class Admin : IdentityUser<Guid>
    {
        public virtual List<Notification> Notifications { get; set; }
            = new List<Notification>();
    }
}
