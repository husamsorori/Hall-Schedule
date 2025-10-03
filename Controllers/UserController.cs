using Hall_Schedule.Data;
using Hall_Schedule.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hall_Schedule.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public UserController(ApplicstionDbContext context)
        {
            _context = context;
        }
        // GET: UserController
        public async Task<IActionResult> Index()
        {
            return View(await _context.Userses.ToListAsync());
        }

        // GET: Buildings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var building = await _context.Userses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (building == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(building);
        }

        // GET: Buildings/Create
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(User_Login model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Userses
                    .FirstOrDefaultAsync(u => u.User_name == model.User_name);

                if (user != null && user.Password == model.Password)
                {
                    HttpContext.Session.SetString("UserType", user.User_type);
                    HttpContext.Session.SetString("UserName", user.User_name);
                    var userType = HttpContext.Session.GetString("UserType");
                    var userName = HttpContext.Session.GetString("UserName");
                    if(userType == "1")
                    {
                        //ViewBag.UserName = userName;
                        return RedirectToAction("Index", "FacultyMembers");

                    }
                    else if(userType == "2")
                    {
                        return RedirectToAction("Privacy", "Home");
                       
                    }

                  
                }
                else
                {
                    ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة.");
                }
            }

            return View(model); 
        }


        public IActionResult Login()
        {
            return View();
        }

       

        // POST: Buildings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,User_name,Password, User_type")] Users building)
        {
            if (ModelState.IsValid)
            {
                _context.Add(building);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(building);
        }

        // GET: Buildings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var building = await _context.Userses.FindAsync(id);
            if (building == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(building);
        }

        // POST: Buildings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,NumberOfFloors,NumberOfHalls,Address")] Users building)
        {
            if (id != building.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(building);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BuildingExists(building.Id))
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(building);
        }

        // GET: Buildings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var building = await _context.Buildings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (building == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(building);
        }

        // POST: Buildings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var building = await _context.Buildings.FindAsync(id);
            if (building != null)
            {
                _context.Buildings.Remove(building);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BuildingExists(int id)
        {
            return _context.Buildings.Any(e => e.Id == id);
        }
    }
}
