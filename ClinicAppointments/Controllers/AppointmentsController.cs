using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mvc_Hosptail.Data;
using Mvc_Hosptail.Models;

namespace Mvc_Hosptail.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Appointments.Include(a => a.Doctor).Include(a => a.Patient);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(m => m.AppointmentId == id);

            if (appointment == null)
                return NotFound();

return View(appointment);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var doctoer = _context.Doctors.ToList();
            var patient = _context.Patients.ToList();

            ViewModel_for_Appointment viewModel_For_Appointment = new ViewModel_for_Appointment()
            {
                Doctors = doctoer,
                Patients = patient

            };
            return View(viewModel_For_Appointment);
        }






        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            var doctor = await _context.Doctors.FindAsync(appointment.DoctorId);
            var patient = await _context.Patients.FindAsync(appointment.PatientId);

            if (doctor == null || patient == null)
                return RedirectToAction("Create");

            _context.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        //geet
        public async Task<IActionResult> Edit(int id)
        {

            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound();

var doctoer =await _context.Doctors.ToListAsync();
            var patient = await _context.Patients.ToListAsync();

            ViewModel_for_Appointment viewModel_For_Appointment = new ViewModel_for_Appointment()
            {
                Doctors = doctoer,
                Patients = patient,

                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,

                Notes = appointment.Notes,
                Date = appointment.Date,
                
            };
            return View(viewModel_For_Appointment);

        }



        [HttpPost]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            var appointments = await _context.Appointments.FindAsync(id);

            if (appointments == null)
                return NotFound();

appointments.Date = appointment.Date;
            appointments.PatientId = appointment.PatientId;
            appointments.Notes = appointment.Notes;
            appointments.DoctorId = appointment.DoctorId;

            _context.Update(appointments);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
       
        }

   

        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(m => m.AppointmentId == id);

            if (appointment == null)
                return NotFound();

return View(appointment);
        }


        [HttpPost]

        public async Task<IActionResult> Delete(Appointment app)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(m => m.AppointmentId == app.AppointmentId);

            if (appointments == null)
                return NotFound();

_context.Appointments.Remove(appointments);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }


    }
}
