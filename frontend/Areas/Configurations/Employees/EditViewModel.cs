using frontend.Infrastructure;
using System;
using System.ComponentModel.DataAnnotations;
using backend.Services.Shared;

namespace frontend.Areas.Configurations.Employees
{
    [TypeScriptModule("Employees")]
    public class EditViewModel
    {
        public EditViewModel()
        {
        }

        public Guid? Id { get; set; }
        [Display(Name = "Mail")]
        public string Mail { get; set; }
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "FirstName")]
        public string FirstName { get; set; }
        [Display(Name = "LastName")]
        public string LastName { get; set; }
        [Display(Name = "Role")]
        public string Role { get; set; }
        public string ToJson()
        {
            return Infrastructure.JsonSerializer.ToJsonCamelCase(this);
        }

        public void SetUser(UserDetailDTO userDetailDTO)
        {
            if (userDetailDTO != null)
            {
                Id = userDetailDTO.Id;
                Mail = userDetailDTO.Mail;
                Password = userDetailDTO.Password;
                FirstName = userDetailDTO.FirstName;
                LastName = userDetailDTO.LastName;
                Role = userDetailDTO.Role;
            }
        }

        public AddOrUpdateUserCommand ToAddOrUpdateUserCommand()
        {
            return new AddOrUpdateUserCommand
            {
                Id = Id,
                Mail = Mail,
                //Password = Password,
                FirstName = FirstName,
                LastName = LastName,
                Role = Role
            };
        }
    }
}