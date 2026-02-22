using System;
using System.Collections.Generic;
using System.Text;

namespace Causelists.Common
{

    public enum UserTypes
    {
        Lawyers = 1,
        CorporateClients = 2,
        Clerks= 5
    }
    
    public enum UserChannel
    {
        WebSite = 1,
        Andriod = 2,
        Iphone = 3
    }

    public enum UserRoles
    { 
        Lawyers = 1,
        Clients= 2,
        Clerks= 3,
        CorporateClient = 4,
        Administrator=5,
        Support =6,
        GeneralPublic =7,
        OppositeCounsel = 8,
        Marketing = 9
    }

    public enum ClientsType
    {
        CorporateClient = 1,
        PrivateClients = 2
    }

    public enum PhoneTypes
    {
        Mobile = 1,
        Landline=2,
        OfficeLandline=3,
        OfficeMobile=4

    }
    public enum SecurityCodeTypes
    {
       FreeFor1Months = 1,
       ValidFor3Months = 3,
       ValidFor6Months= 6,
       ValidFor12Months = 12
    }
}

public enum CaseScheduleType
{
    After15days = 15,
    After30days=30,
    After45days=45,
    After60days= 60,
    After90days=90,

}

public enum UserDeviceType
{
    Andriod = 1,
    Iphone = 2
}
 
public enum NotificationsTypes
{
    MobileNotification = 1,
    SMS = 2,
    Email = 3
}

public enum NotificationsTextKey
{
    AccountCreationText = 1,
    CaseCreationText = 2, 
    CaseNextDateText = 3,
    CaseFeeRemainderText = 4,
}
