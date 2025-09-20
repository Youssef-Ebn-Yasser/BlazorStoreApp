using System;
using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Models
{

        public class RegistrationViewModel
        {
            [Required]

            public string nationalId { get; set; }
            public string FirstName { get; set; }

            [Required]
            public string LastName { get; set; }

            [Required]
            public string Username { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            [Required]
            public string Country { get; set; }

            [Required]
            public string StreetAddress { get; set; }

            [Required]
            public string City { get; set; }

            [Required]
            public string Government { get; set; }

            [Required]
            public string Gender { get; set; }

            [Required]
            public DateTime BirthDate { get; set; }

            [Required]
            public string SelectedCountry { get; set; }

            [Required]
            public string AdminType { get; set; }
            [Required]
            public string PhoneNumber1 { get; set; }
            public string PhoneNumber2 { get; set; }


    }
}
