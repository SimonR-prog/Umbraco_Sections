using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco_Sections.Factories;
using Umbraco_Sections.Models.Requests;

namespace Umbraco_Sections.Controllers.Api;

public class ContactFormController : UmbracoApiController
{
    private readonly ILogger _logger;
    private readonly IContactService _contactService;
    private readonly ContactFactory _contactFactory;

    public ContactFormController(ILogger<ContactFormController> logger, IContactService contactService, ContactFactory contactFactory)
    {
        _logger = logger;
        _contactService = contactService;
        _contactFactory = contactFactory;
    }


    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromForm] ContactRequestForm requestForm)
    {
        if (!string.IsNullOrEmpty(requestForm.Honeypot) || requestForm == null)
        { 
            if (!string.IsNullOrEmpty(requestForm?.Honeypot))
            {
                _logger.LogInformation("The incoming request was null.");
            }
            else
            {
                _logger.LogInformation("The incoming request was null.");
            }

            return BadRequest("Request is null.");
        }

        var request = _contactFactory.Create(requestForm);

        var result = await _contactService.AddContactMessage(request);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpPut("respond")]
    public async Task<IActionResult> Respond(ResponseRequestForm requestForm)
    {
        if (requestForm == null)
        {
            _logger.LogInformation("The incoming request was null.");
            return BadRequest("Request is null.");
        }

        var result = await _contactService.RespondToContactMessage(requestForm);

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
        var result = await _contactService.GetAllContactRequests();

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAContactRequest(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            _logger.LogInformation("Id sent to get a contact request is null or empty.");
            return BadRequest("Id sent to get a contact request is null or empty.");
        }

        var result = await _contactService.GetAContactRequest(id);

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
        var result = await _contactService.DeleteContactRequest(id);

        if (!result.Success)
        {
            _logger.LogInformation(result.Message);
            return BadRequest(result.Message);
        }

        return Ok();
    }
}
