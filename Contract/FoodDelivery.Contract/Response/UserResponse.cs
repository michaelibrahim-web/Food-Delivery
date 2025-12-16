using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Contract.Response
{
    public class UserResponse
    {
        public UserResponse()
        {
            
        }
        public UserResponse(string Username, string Email, string FirstName, string LastName, string Role, string Location,int Id)
        {
            this.Id = Id;
            this.Username = Username;
            this.Email = Email;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Role = Role;
            this.Location = Location;
        }
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}
