using Microsoft.AspNetCore.Mvc;
using ProjectLedger.api.Dtos;
using ProjectLedger.api.Interfaces;

namespace ProjectLedger.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpenseController : ControllerBase
{
    private readonly IExpensesService _service;

    public ExpenseController(IExpensesService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public ActionResult<List<ExpenseResponse>> GetAll()
    {
        return _service.GetAll();
    }

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var result = _service.GetById(id);
        if (result == null)
        {
            return NotFound();
        }
        
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Post(CreateExpenseRequest createExpenseRequest)
    {
        var result = _service.Create(createExpenseRequest);
        if (result.error != null)
        {
            return BadRequest(result.error);
        }
        return CreatedAtAction(nameof(Get), new { id = result.response!.Id }, result.response);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var result = _service.Delete(id);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
    
}