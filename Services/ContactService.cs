using Json.Patch;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Factories;
using Umbraco_Sections.Models.Domain;
using Umbraco_Sections.Models.Requests;
using Umbraco_Sections.Models.Result;
using Umbraco_Sections.Models.ViewModels;
using Umbraco_Sections.Services.Interfaces;

namespace Umbraco_Sections.Services;

public class ContactService
{
    private readonly IContactRepository _contactRepository;
    private readonly ILogger<ContactService> _logger;
    private readonly IEncryptionService _encryptionService;
    private readonly IContactMailjetService _contactMailjetService;
    private readonly ContactMessageViewModelFactory _viewModelFactory;

    public ContactService(IContactRepository contactRepository, ILogger<ContactService> logger, IEncryptionService encryptionService = null, IContactMailjetService contactMailjetService = null, ContactMessageViewModelFactory viewModelFactory = null)
    {
        _contactRepository = contactRepository;
        _logger = logger;
        _encryptionService = encryptionService;
        _contactMailjetService = contactMailjetService;
        _viewModelFactory = viewModelFactory;
    }

    public async Task<ServiceResult> AddContactRequest(ContactRequest request)
    {
        try
        {
            if (request == null)
            {
                throw new Exception("Incoming request is null.");
            }
            




            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }

    public async Task<ServiceResult> AddResponseMessage()
    {
        try
        {
            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }

    public async Task<ServiceResult<IEnumerable<ContactMessageViewModel>>> GetAllContactRequests()
    {
        try
        {
            var entities = _contactRepository.GetAllAsync();

            var content = entities.Content.


            return ServiceResult<IEnumerable<ContactMessageViewModel>>.Ok(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult<IEnumerable<ContactMessageViewModel>>.Error(ex.Message, new List<ContactMessageViewModel>());
        }
    }

    public async Task<ServiceResult> GetAContactRequest()
    {
        try
        {
            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateContactRequest()
    {
        try
        {
            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteContactRequest(string id)
    {
        try
        {
            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }

    public async Task<ServiceResult> RespondToContactMessage()
    {
        /*
         *  Take in the response.
         *  Get the contact information.
         *  Put together the EmailContactResponse
         *  Send email.
         *  Update the responded to true.
         */

        try
        {
            return ServiceResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return ServiceResult.Error(ex.Message);
        }
    }
}
