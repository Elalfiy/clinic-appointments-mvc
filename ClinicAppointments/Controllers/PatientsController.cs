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
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            return View(await _context.Patients.ToListAsync());
        }


        public async Task<IActionResult> Details(int? id)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.PatientId == id);

            if (patient == null)
                return NotFound();

return View(patient);
        }


        public IActionResult Create()
        {
            return View();
        }

     

        [HttpPost]

        public async Task<IActionResult> Create(Patient patient)
        {
                 _context.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
          
        }


        public async Task<IActionResult> Edit(int? id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
                return NotFound();

return View(patient);
        }

        [HttpPost]
    
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
               _context.Update(patient);
               await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(m => m.PatientId == id);

            if (patient == null)
                return NotFound();

return View(patient);
        }

        [HttpPost]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

      
    }
}
