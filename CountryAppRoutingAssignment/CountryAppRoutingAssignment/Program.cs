using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var countries = new Dictionary<int, string>
{
    [1] = "United States",
    [2] = "Canada",
    [3] = "United Kingdom",
    [4] = "India",
    [5] = "Japan"
};

app.Map("countries", async(context) =>
{
    foreach (KeyValuePair<int, string> country in countries)
    {
        await context.Response.WriteAsync($"{country.Key}, {country.Value} \n");
    }
});

app.Map("countries/{countryID:int:range(1,100)}", async (context) =>
{
    int countryID = int.Parse(context.Request.RouteValues["countryID"]?.ToString() ?? "0");
    if (countries.ContainsKey(countryID))
    {
        await context.Response.WriteAsync(countries[countryID]);
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("[No Country]");
    }
    
});
app.Map("countries/{countryID:int:min(101)}", async (context) =>
{
    context.Response.StatusCode = 400;
    await context.Response.WriteAsync("The CountryID should be between 1 and 100");
});
app.Run();
