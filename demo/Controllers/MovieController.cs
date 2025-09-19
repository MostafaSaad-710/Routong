using demo.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Mime;

namespace demo.Controllers
{
    //MVC Controller
    public class MovieController : Controller
    {
        // Action: Public non-static method (To use this method we must create an object from MovieController)
        // Actually, I don’t create the object manually because CLR will do this for me.
        // But CLR cannot create any object unless I allow it.
        // I allow CLR to create the object by using services like (AddControllersWithViews).
        // When I use AddControllersWithViews, I allow CLR to create objects from any class that matches controller rules.


        //Actions : Have special return types
        // ActionResult

        //public string GetMovie(int id)
        //{
        //    return $"Get Movie with id {id} ya hamada";
        //}
        //public string AddMovie(int id)
        //{
        //    return $"Add Movie with id {id} ya hamada";
        //}

        //public ContentResult GetMovie(int id)
        //{
        //    var contantResult = new ContentResult()
        //    {
        //        Content = $"Get Movie with id {id} ya hamada",
        //        ContentType = "text/html" ,
        //        StatusCode = 200
        //    };
        //    return contantResult;
        //}


        //public ContentResult GetMovie(int id)
        //{
        //    var contantResult = new ContentResult()
        //    {
        //        Content = $"Get Movie with id {id} ya hamada",
        //        ContentType = "object/pdf",
        //        StatusCode = 200
        //    };
        //    return contantResult;
        //}

        //public RedirectResult GetMovie(int id)
        //{
        //    var redirectResult = new RedirectResult("https://www.google.com/");

        //    return redirectResult;
        //}

        //public RedirectToActionResult GetMovie(int id)
        //{
        //    var redirectToActionResult = new RedirectToActionResult("AddMovie" , "Movie" ,new { id = 133});

        //    return redirectToActionResult;
        //}

        //[ActionName ("GetMovie")]
        //public IActionResult GetMovieByIdWithCategoryDramaAndPoster(int id)
        //{
        //    if (id == 1)
        //    {
        //        //return new ContentResult() { Content = "Get Movie With Id: {id}", ContentType = "text/html"};
        //        return Content($"Get Movie With Id: {id}", "text/html");
        //        ;

        //    }
        //    else if (id == 2)
        //    {
        //        //return new ContentResult() { Content = "Get Movie With Id: {id}", ContentType = "abject/pdf" };
        //        return Content($"Get Movie With Id: {id}", "object/pdf");

        //    }
        //    else if (id == 3)
        //    {
        //        //return new RedirectResult(url: "https://www.google.com/");
        //        return Redirect(url: "https://www.google.com/");
        //    }
        //    else
        //    {
        //        //return new RedirectToActionResult(actionName: "AddMovie", controllerName: "Movie", new { id = 133 });
        //        return RedirectToAction(actionName: "AddMovie", controllerName: "Movie", new { id = 133 });

        //    }
        //}            


        //public string AddMovie(int id)
        //{
        //    return $"Add Movie with id {id} ya hamada";
        //}

        // Actions Paraneter Binding
        // 1.Form
        // 2. Segment
        // 3. Query Params
        // 4. Files

        //public IActionResult GetMovie(int id)
        //{
        //    return Content($"Get Movie With Id: {id}", "text/html");
        //}

        public IActionResult GetMovie(Movie movie)
        {
            return Content($"Get Movie With Id: {movie.Id} , Name: {movie.Name}", "text/html");
        }
    }  
}
