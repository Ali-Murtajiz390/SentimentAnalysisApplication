using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
public class IndexModel : PageModel
{
    private readonly MLService _mlService;

    public IndexModel(MLService mlService)
    {
        _mlService = mlService;
    }

    [BindProperty]
    public string InputText { get; set; }

    public string Result { get; set; }

    public void OnPost()
    {
        if (!string.IsNullOrEmpty(InputText))
        {
            Result = _mlService.Predict(InputText);
        }
    }
}