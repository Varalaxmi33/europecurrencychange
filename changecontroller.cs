using Microsoft.AspNetCore.Mvc;

namespace ChangeCalculatorAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChangeController : ControllerBase
{
    public class ChangeRequest
    {
        public decimal AmountGiven { get; set; }
        public decimal ProductPrice { get; set; }
    }

    [HttpPost]
    public IActionResult Calculate(ChangeRequest request)
    {
        if (request.ProductPrice > request.AmountGiven)
            return BadRequest("Amount given must be greater than product price.");

        int change = (int)((request.AmountGiven - request.ProductPrice) * 100);

        var denominations = new (string Name, int Value)[]
        {
            ("£50",5000),
            ("£20",2000),
            ("£10",1000),
            ("£5",500),
            ("£2",200),
            ("£1",100),
            ("50p",50),
            ("20p",20),
            ("10p",10),
            ("5p",5),
            ("2p",2),
            ("1p",1)
        };

        var result = new List<object>();

        foreach (var d in denominations)
        {
            int count = change / d.Value;

            if (count > 0)
            {
                result.Add(new
                {
                    denomination = d.Name,
                    count
                });

                change %= d.Value;
            }
        }

        return Ok(result);
    }
}
