using System.Text.Json.Serialization;
using corr.integration.common;

namespace corr.integration.domain;

public class ModelError
{
    public string FieldID { get; set; }
    public string TextID { get; set; }

    public ModelError(string fieldID, string textID)
    {
        FieldID = fieldID;
        TextID = textID;
    }
}

public class SyncEntityDto: IPlantEntity
{   
    private List<ModelError> _errors;
    public object ActionCode { get; set; }
    public List<ModelError> Errors
    { 
        get
        {
            if (_errors == null)
            {
                _errors = new List<ModelError>();
            }
            return _errors;
        }
        set => _errors = value;
        
    }

    public List<ExternalIDDto> ExternalID { get; set; }

}

public class ExternalIDDto
{
    [JsonIgnore]
    public int SystemValue { get; set; }

    public string Party { get; set; }
    public string ID { get; set; }

}
public class AddressDto : SyncEntityDto
{
    public string Name { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string Zip { get; set; }
    public string Phone { get; set; }

    public int AddressLink { get; set; }
    public string AddressID { get; set; }
    public object Fax { get; set; }
    public string Email { get; set; }
}

public class ContactDto : SyncEntityDto
{
    public string Salutation { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Fax { get; set; }
    public string EMail { get; set; }
    public string Mobile { get; set; }
    public int? RoleLink { get; set; }
    public string Role { get; set; }
    public bool? IsDefault { get; set; }
    public int? ContactLink { get; set; }

    public NotificationsContainerDto Notifications { get; set; }
}

public class NotificationDto
{
    public string Event { get; set; }
}

public class NotificationsContainerDto
{
    public List<NotificationDto> Notification { get; set; }
    public List<NotificationDto> PrimaryNotification { get; set; }
}