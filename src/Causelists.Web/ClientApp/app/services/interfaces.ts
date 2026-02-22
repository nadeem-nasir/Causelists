/* News interface */
export interface INews {
    newsId: number;
    newsTitle: string;
    newsShort: string;
    newsFull: string;
    newsPublished: boolean;
    newsStartDateUtc: string;
    newsEndDateUtc: string;
    newsCreatedOnUtc: string;
}

/* Using in notifications service */
export interface Predicate<T> {
    (item: T): boolean
}

/*user and authentications service, login etc */

export interface IUserTokenResponse
{
    code: string;
    message: string;
    data: IUserToken;
}

export interface IUserToken
{
    access_token: string;
    expires_in: number;
    tokey_type: string;
    refresh_token:string
}

export interface IUserRefreshToken 
{
    grantType: string;
    refreshToken: string;
}
//CurrentUserInfo
export interface ICurrentUserInfo
{
    currentUserFullName: string;
    currentUserName: string;
    currentUserEmail: string;
    currentUserId: number;
    currentUserExpiryDateTime: string;
    isCurrentUserExpiry: boolean;
    isCurrentUserCorporateClient: boolean;
    isCurrentUserLawyersOrClerk: boolean;
    isDisplayPurchaseMessage: boolean;
}
//end CurrentUserInfo
export interface IUpdateUserPurchaseInfo
{
    securityCode: string;
}
/* */


/*News Letters Subscriptions*/
export interface INewsLetterSubscription{
    newsLetterSubscriptionId: number;
    newsLetterSubscriptionEmail: string;
    //newsLetterSubscriptionGuid: string;
    newsLetterSubscriptionActive: boolean;
    newsLetterSubscriptionCreatedOnUTC: string;
}

/*Courts*/
export interface ICourts {
    courtId: number;
    courtName: string;
    courtCityId: number;
    totalCount: number;
    courtCity: ICity;
    courtCityName: string;
}
/*City */
export interface ICity{
    cityId: number;
    cityName: string;
    citySortId: number;

}
/*Clerck*/
export interface IClerck {
    clerckId: number;
    clerckName: string;
    clerckEmail: IEmail;
    clerckPhone: IPhone;
    password: string;
    confirmPassword: string;
}

export interface IClerckResetPassword
{
    clerckId: number;
    password: string;
    confirmPassword: string;
}

/*Client**/
export interface IClient {
    clientId: number;
    clientName: string;
    clientDescriptions: string;
    clientAddress: IAddress;
    clientPhone: IPhone;
    clientPhone2: IPhone;
    clientEmail: IEmail;
    clientTypeId: number;
    totalCount: number;
    clientDepartment: IClientDepartment[];
}

export interface SelectItem
{
    label: string;
    value: any;
}

/* Lawyer profile*/
export interface ILawyerProfile
{
    lawyerId: number ;
    identityUserId: number;
    lawyerName: string;
    lawyerQualifications :string;
    lawyerServices: string;
    lawyerExperience :string;
    lawyerFBUrl: string;
    lawyerTwitter :string;
    lawyerProfilePictureId: number;
    lawyerAddressId:number;
    lawyerEmailId: number;
    lawyerPhoneId: number;
    lawyerProfilePictureUrl: string;
    lawyerEmail :string;
    lawyerPhone: string;
    availableCity: SelectItem[];
    selectedLawyerCity: SelectItem[] ;
}

export interface ICaseStatus
{

    caseStatusId: number;
    caseStatusName:string
}
/* 
 styleClass?: string;
*/

/*end Lawyer profile */

export interface IEmail {
    emailId: number;
    emailValue: string;
}
export interface IAddress {
    addressId: number;
    addressCompleteDetail: string;

}
export interface IPhone {
    phoneId: number;
    phoneNumber: string;
}


export interface ICase
{

    caseName: string;
    caseCourtName: string;
    caseProceeding: string;
    casePreviousDate: string;
    caseNextDate: string;
    caseCreationDate: string;
    caseDescriptions: string;
    caseSettledAmount: number;
    caseRemainingAmount: number;
    caseShelfNumber: string;
    caseOppositCounselPhone: string;
    caseOppositCounselName: string;
    caseIsSensitive: boolean,
    caseReminderDateTime: string;
    caseStatusId: number;
    caseClientId: number;
    caseCourtId: number;
    caseClerckId: number;
    caseId: number;
    totalCount: number;
    caseClientDepartmentId: number;
    caseCourt: ICourts;
    caseClient: IClient;
}

export interface ICauseList
{
    srNo: number;
    caseId: number;
    casePreviousDate: string;
    caseName: string;
    caseCourtName: string;
    caseProceeding: string;
    caseNextDate: string;
    caseNewNextDate: string;

}

/* to do list */

export interface IToDoList
{
    toDoListId: number;
    toDoListName: string;
    toDoListDescriptions: string;
    toDoListReminderDateTime: string;
    toDoListDeletedDateTime: string;
}
/*end of to-do-list */

/*ClientDepartment */
export interface IClientDepartment
{
    clientDepartmentId: number;
    clientId: number;
    departmentContactPerson: string;
    departmentName: string;
    departmentEmail: string;
    departmentPhone: string;
    departmentPhone2: string;
    departmentDescription: string;
}
/* ClientDepartment*/
/*Count of Cases*/
export interface ICaseCount{
    total: number;
    monthly: number;
    weekly: number;
}
/*Clients with pending amounts*/
export interface IClientsWithPendingAmount{
    caseId: number;
    caseName: string;
    caseNextDate: string;
    caseRemainingAmount: number;
    caseProceeding: string;
    casePreviousDate: string;
    clientName: string;
    clientId: number;
    lawyerId: number;
    caseNextAmount: number;
}

/* Change or transfer court for  cases*/
export interface ICaseChangeCourt
{
    currentSelectedCourt: ICourts;
    newSelectedCourt: ICourts;
    selectedCaseList: ICase[];

}

export interface ICorporateDepartment {
    corporateDepartmentId: number;
    corporateClientId: number;
    corporateDepartmentName: string;
    corporateDepartmentDescription: string;
    corporateDepartmentContactPerson: string;
    corporateDepartmentContact: ICorporateDepartmentContact[];
}

export interface ICorporateDepartmentContact{
    corporateDepartmentContactId: number;
    corporateDepartmentId: number;
    corporateDepartmentEmail: string;
    corporateDepartmentPhone: string;
}
//ICourts

/*History */

export interface ICaseHearingHistory
{
    caseHearingId: number;
    caseId: number;
    caseHearingDate: string;
    caseCourtName: string;
    caseProceeding: string;
    caseHearingDateFormated: Date;
}

export interface ICaseNotes
{
    caseId: number;
    noteId: number;
    noteDescriptions: string;
    //files: FormData;
    //noteCreationDate: string;
    noteFiles: FormData;
}

/*case schedule and schedule type  */

export interface ICaseSchedule
{
    caseScheduleId: number;
    caseScheduleTypeId: number;
    caseDepartmentId: number;
    caseScheduleClientId: number;
}

export interface ICaseScheduleType {
    caseScheduleTypeId: number;
    caseScheduleTypeName: string;
    caseScheduleTypeValue: number;
}

export interface IOrganization
{
    organizationId: number;
    organizationName: string;
    organizationSortId: number;
}
/*end case schedule  */