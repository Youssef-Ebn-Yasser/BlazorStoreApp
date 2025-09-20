using ClothingStore.Models;
using DataAccessLayer;
using DataAccessLayer.Models;

namespace ClothingStore.Controllers;

public class LoginAndRegistrationController : Controller
{
    ClothingStoreContext _context;
    public LoginAndRegistrationController(ClothingStoreContext context)
    {
              _context = context;
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // Handle login logic
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegistrationViewModel model)
    {

        Person person = new Person();
        person.FirstName = model.FirstName;
        person.LastName = model.LastName;
        person.Email = model.Email;
        person.DateOfBirth = model.BirthDate;
       person.Governrate = model.Government;
        person.Street = model.StreetAddress;
        person.City = model.City;
        person.FullName=model.FirstName+model.LastName;
        person.Gender = model.Gender;
        person.NationalId = model.nationalId;
        person.CountryId = 9;


        _context.People.Add(person);

        Phone phone1 = new Phone();

        phone1.PersonId = person.NationalId;
        phone1.PhoneNumber = model.PhoneNumber1;

        _context.Phones.Add(phone1);


		Phone phone2 = new Phone();
		phone2.PersonId = model.nationalId;
		phone2.PhoneNumber = model.PhoneNumber1;

        _context.Phones.Add(phone2);


        Admin admin = new Admin();
        admin.UserName = model.Username;
        admin.Password = model.Password;
        admin.PersonId = model.nationalId;



        admin.AdminTypeId =1;

        _context.Admins.Add(admin);
        _context.SaveChanges();


		// Handle login logic
		return RedirectToAction("Index", "Home");
    }
}
