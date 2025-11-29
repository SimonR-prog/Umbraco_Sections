

using Umbraco_Sections.Models.Result;

namespace Umbraco_Sections.Services;

public class ContactService
{

    public async Task<ContactResult> AddContactMessage()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

    public async Task<ContactResult> AddResponseMessage()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

    public async Task<ContactResult> GetAllContactMessages()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

    public async Task<ContactResult> GetAContactMessage()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

    public async Task<ContactResult> UpdateContactMessage()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

    public async Task<ContactResult> DeleteContactMessage()
    {
        try
        {
            return ContactResult.Ok();
        }
        catch (Exception ex)
        {
            return ContactResult.Error(ex.Message);
        }
    }

}
