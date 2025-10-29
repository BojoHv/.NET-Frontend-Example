using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyPCStore_2101561075.Areas.Identity.Data
{
    public class ApplicationUser
    {
        [PersonalData]
        [Column(TypeName = "navchar(100)")]
        public string FirstName { get; set; }
        [PersonalData]
        [Column(TypeName = "navchar(100)")]
        public string LastName { get; set; }
    }
}
