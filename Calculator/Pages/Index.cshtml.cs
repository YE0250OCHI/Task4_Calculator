using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Calculator.Pages;

public class IndexModel : PageModel
{
    public bool IsCalced { get; set; } = false;

    [BindProperty]
    public double Value1 { get; set; }

    [BindProperty]
    public double Value2 { get; set; }
    public string Result { get; set; } = "";

    public void OnGet() { }

    public void OnPostSum() =>
        Calc((x, y) => x + y);

    public void OnPostDiff() =>
        Calc((x, y) => x - y);

    public void OnPostProduct() =>
        Calc((x, y) => x * y);

    public void OnPostQuotient()
    {
        if(Value2 == 0)
        {
            Result = "0除算です！！！";
            IsCalced = true;
            return;
        }
        Calc((x, y) => x / y);
    }

    private void Calc(Func<double, double, double> func)
    {
        var result = func(Value1, Value2);
        Result = result.ToString();
        IsCalced = true;
    }

}
