using CleanArchitecture.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public class UserAccount : BaseEntities
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Username { get; private set; }

        [MaxLength(250)]
        public string Password { get; private set; }

        private UserAccount() { }

        public static UserAccount Create(string username, string password)
        {
            return new UserAccount { Username = username, Password = password };
        }

        public void Update(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public void SoftDelete(int? deletedBy, DateTime deletedDate)
        {
            Deleted = true;
            DeletedBy = deletedBy;
            DeletedDate = deletedDate;
        }
    }
}
