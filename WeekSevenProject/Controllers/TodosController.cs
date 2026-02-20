using Microsoft.AspNetCore.Mvc;
using WeekSevenProject.Data;
using WeekSevenProject.Models;

namespace WeekSevenProject.Controllers
{
    public class TodosController : Controller
    {
        private readonly TodoDbContext context;
        public TodosController(TodoDbContext todoDbContext)
        {
            context = todoDbContext;
        }

        public IActionResult Todos()
        {
            var todos = context.Todos.ToList();

            return View(todos);
        }

        public IActionResult AddEditTodo(int? id)
        {
            if(id !=null)
            {
                var todo = context.Todos.FirstOrDefault(t => t.Id == id);
                return View(todo);
            }
            return View();
        }

        public IActionResult AddEditTodoSubmit(Todo todo)
        {
            context.Todos.Add(todo);
            context.SaveChanges();

            return RedirectToAction("Todos");
        }

        public IActionResult DeleteTodo(int id)
        {

            return RedirectToAction("Todos");
        }
    }


    
}
