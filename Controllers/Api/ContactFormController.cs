using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco_Sections.Models.Requests;

namespace Umbraco_Sections.Controllers.Api;

public class ContactFormController : UmbracoApiController
{
    private readonly ILogger _logger;
    private readonly IContactService _contactService;

    public ContactFormController(ILogger<ContactFormController> logger, IContactService contactService)
    {
        _logger = logger;
        _contactService = contactService;
    }


    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromForm] ContactRequest request)
    {
        if (request == null)
        {
            _logger.LogInformation("The incoming request was null.");
            return BadRequest("Request is null.");
        }

        var result = await _contactService.AddContactMessage(request);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpPut("respond")]
    public async Task<IActionResult> Respond(AddResponseRequest request)
    {
        var result = await _contactService.GetAllContactMessages(request);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAllContactRequests()
    {
        var result = await _contactService.GetAllContactMessages(request);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAllContactRequests(string id)
    {
        var result = await _contactService.GetAllContactMessages(id);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromForm] AddResponseRequest request)
    {
        var result = await _contactService.GetAllContactMessages(request);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContactMessage(string id)
    {
        var result = await _contactService.GetAllContactMessages(id);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }
}
