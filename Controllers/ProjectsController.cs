using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Projects
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge(); //this means the user isnt logged in!
            }

            //filter projects to show only the ones where the user is included
            var userProjects = await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Members)
                 .Where(p =>
                 p.OwnerId == userId ||
                 p.Members.Any(m => m.Id == userId)
                 ).ToListAsync();


            return View(userProjects);
        }

        // GET: Projects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Members)
                .Include(p => p.TaskItems)
                .ThenInclude(t => t.AssignedUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // GET: Projects/Create
        public IActionResult Create()
        {
            var allUsers = _context.Users.Select(u => new
            {
                Id = u.Id,
                FullName = $"{u.FirstName} {u.LastName}"
            }).ToList();
            ViewData["AllUsers"] = new SelectList(allUsers, "Id", "FullName");
            return View();
        }

        // POST: Projects/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description")] Project project, string[] selectedMembers)
        {
            // Assign current user
            project.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Match the selected users to the actual users
            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");
            ModelState.Remove("Members"); // Manual process

            if (ModelState.IsValid)
            {
                if (project.Members == null)
                {
                    project.Members = new List<ApplicationUser>();
                }
                if (selectedMembers != null)
                {
                    foreach (var userId in selectedMembers)
                    {
                        var user = await _context.Users.FindAsync(userId);
                        if (user != null)
                        {
                            project.Members.Add(user);
                        }
                    }
                }

                _context.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var allUsers = _context.Users.Select(u => new
            {
                Id = u.Id,
                FullName = $"{u.FirstName} {u.LastName}"
            }).ToList();
            ViewData["AllUsers"] = new SelectList(allUsers, "Id", "FullName");
            return View(project);
        }

        // GET: Projects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            //changed to get the user in the project
            var project = await _context.Projects.
                Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == id); //gets the first item that matches( like find in js)

            if (project == null)
            {
                return NotFound();
            }
            //get the ids from the members to show which users have already been added to the project
            var projectMembersId = project.Members.Select(m => m.Id).ToArray();

            //still need all the users
            var allUsers = _context.Users.Select(u => new { u.Id, FullName=u.FirstName +" "+u.LastName }).ToList();
            //add all the users to the list. projectMembersId highlights the selected ones
            ViewData["AllUsers"] = new MultiSelectList(allUsers, "Id", "FullName", projectMembersId);
            return View(project);
        }

        // POST: Projects/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,OwnerId")] Project project, string[] selectMembers)
        {
            if (id != project.Id)
            {
                return NotFound();
            }
            ModelState.Remove("Members");
            ModelState.Remove("Owner");

            if (ModelState.IsValid)
            {
                //find the current project
                var currentProject = await _context.Projects
                  .Include(p => p.Members)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if(currentProject == null)
                {
                    return NotFound();
                }
                currentProject.Name = project.Name;
                currentProject.Description = project.Description;
                //members clear adding manually like we did with the create
                currentProject.Members.Clear();
                if (selectMembers != null)
                {
                    foreach (var userId in selectMembers)
                    {
                        var user = await _context.Users.FindAsync(userId);
                        if (user != null)
                        {
                            currentProject.Members.Add(user);
                        }
                    }
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
                
            }
            var allUsers = _context.Users.Select(u => new { u.Id, FullName = u.FirstName+" "+ u.LastName }).ToList();
            ViewData["AllUsers"] = new MultiSelectList(_context.Users, "Id", "FullName", selectMembers);
            return View(project);
        }

        // GET: Projects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _context.Projects
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjectExists(int id)
        {
            return _context.Projects.Any(e => e.Id == id);
        }
    }
}
