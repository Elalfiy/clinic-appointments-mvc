using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mvc_Hosptail.Data;
using Mvc_Hosptail.Models;

namespace Mvc_Hosptail.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            return View(await _context.Doctors.ToListAsync());
        }


        public async Task<IActionResult> Details(int? id)
        {
            var doctor = await _context.Doctors .FirstOrDefaultAsync(m => m.DoctorId == id);

            if (doctor == null)
                return NotFound();

return View(doctor);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]        
       
        public async Task<IActionResult> Create([Bind("DoctorId,Name,Specialty")] Doctor doctor)
        {
         
       
                _context.Add(doctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
        
        }


        public async Task<IActionResult> Edit(int? id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
                return NotFound();

return View(doctor);
        }

    
        [HttpPost]

        public async Task<IActionResult> Edit(int id, [Bind("DoctorId,Name,Specialty")] Doctor doctor)
        {     
            _context.Update(doctor);
             await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
        }

   
        public async Task<IActionResult> Delete(int? id)
        {
            var doctor = await _context.Doctors .FirstOrDefaultAsync(m => m.DoctorId == id);

            if (doctor == null)
                return NotFound();

return View(doctor);
        }

    
        [HttpPost]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
    }
}
