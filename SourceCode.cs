// hi this is just the source code

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
namespace StopSkiddingGetOffDnSpyYouChud
{
class Program
{
private static readonly HttpClient client = new HttpClient();
static async Task Main(string[] args)
{
Console.Title = "catalog grabber";
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("thingys catalog grabber");
Console.ResetColor();
Console.Write("type title id here ");
string bigdih = Console.ReadLine()?.Trim();
if (string.IsNullOrEmpty(bigdih))
{
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("cant be enpty");
return;
}
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine($"\nattempting it on '{bigdih}'");
try
{
string lu = $"https://{bigdih}.playfabapi.com/Client/LoginWithCustomID";
var lb = new
{
TitleId = bigdih,
CustomId = Guid.NewGuid().ToString(),
CreateAccount = true
};
var lginc = new StringContent(JsonConvert.SerializeObject(lb), Encoding.UTF8, "application/json");
HttpResponseMessage lgres = await client.PostAsync(lu, lginc);
string lgrs = await lgres.Content.ReadAsStringAsync();
if (!lgres.IsSuccessStatusCode)
{
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"\nfail to get the catlaog 😢😢😢");
Console.WriteLine($"details {lgrs}");
return;
}
JObject lgj = JObject.Parse(lgrs);
string st = lgj["data"]?["SessionTicket"]?.ToString();
if (string.IsNullOrEmpty(st))
{
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"\nfail to get the catlaog 😢😢😢");
Console.WriteLine("details missing session ticket");
return;
}
string SkidFuckYou = $"https://{bigdih}.playfabapi.com/Client/GetCatalogItems";
var FatahhSkid = new { CatalogVersion = (string)null };
string OkBroSTOPSKIDDING = JsonConvert.SerializeObject(FatahhSkid);
var UrABigSkid = new HttpRequestMessage(HttpMethod.Post, SkidFuckYou);
UrABigSkid.Content = new StringContent(OkBroSTOPSKIDDING, Encoding.UTF8, "application/json");
UrABigSkid.Headers.Add("X-Authorization", st);
HttpResponseMessage response = await client.SendAsync(UrABigSkid);
string rsstr = await response.Content.ReadAsStringAsync();
if (!response.IsSuccessStatusCode)
{
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"\nfail to get the catlaog 😢😢😢");
Console.WriteLine($"details {rsstr}");
return;
}
JObject rwj = JObject.Parse(rsstr);
JToken ctli = rwj["data"]?["Catalog"];
if (ctli == null || !ctli.HasValues)
{
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("\nconnection worked but no dlc found 😢😢");
return;
}
string usp = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
string dlp = Path.Combine(usp, "Downloads");
string ffp = Path.Combine(dlp, "DLC.json");
string fmj = JsonConvert.SerializeObject(rwj, Newtonsoft.Json.Formatting.Indented);
await File.WriteAllTextAsync(ffp, fmj, Encoding.UTF8);
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("got it");
Console.WriteLine($"catalog saved at {ffp}");
}
catch (Exception ex)
{
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"\nok bigboi error {ex.Message}");
}
finally
{
Console.ResetColor();
Console.WriteLine("\npress any key to close it up 😠");
Console.ReadKey();
}
}
}
}
