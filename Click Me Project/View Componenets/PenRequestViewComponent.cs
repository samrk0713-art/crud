using Microsoft.AspNetCore.Mvc;

namespace Click_Me_Project.View_Componenets
{
    public class PenRequestViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string TypeOfData)
        {
            try
            {
                switch (TypeOfData)
                {
                    case "DisplayPage":
                        return View("_GiveMeMyPen");


                }

            }
            catch (Exception ex)
            {

            }
            return View();
        }

    }
}
