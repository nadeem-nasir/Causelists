using Causelists.Common.AppSettings;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System.Data;

namespace Causelists.Repository
{

    public static class MyDapper
    {
       
        public static IDbConnection CreateConnection(string connectionString)
        {
           return new SqlConnection(connectionString);
            
        }
    }



    //private readonly string _connectionString;

    //public MyDapper(string connectionString)
    //{
    //    _connectionString = connectionString;
    //}

    //public class MyDapperBase
    //{
    //    private readonly IOptions<AppSettings> _appSettings;

    //    public static string Connection;

    //    public MyDapperBase(IOptions<AppSettings> appSettings)
    //    {
    //        Connection = appSettings.Value.DataBaseSettings.DefaultConnectionString;

    //    }

    //    public static Func<DbConnection> ConnectionFactory = () => new SqlConnection(Connection);

    public static class SqlSelectText
    {

        public static string CitySelect = "SELECT * FROM   City";
        public static string OrganizationSelect = "SELECT * FROM   Organization";
        public static string OrganizationLawyerSelect = "SELECT * FROM   OrganizationLawyer";
        public static string ClerckSelect = "SELECT * FROM   Clerck";
        public static string CaseSelect = "SELECT * FROM   Case";
        public static string NotePictureSelect = "SELECT * FROM   NotePicture";
        public static string ClientSelect = "SELECT * FROM   Client";
        public static string NoteSelect = "SELECT * FROM   Note";
        public static string ClientTypeSelect = "SELECT * FROM   ClientType";
        public static string CaseTypeSelect = "SELECT * FROM   CaseType";
        public static string TypeOfCaseSelect = "SELECT * FROM   TypeOfCase";
        public static string ToDoListSelect = "SELECT * FROM   ToDoList";
        public static string PhoneSelect = "SELECT * FROM   Phone";
        public static string EmailSelect = "SELECT * FROM   Email";
        public static string CourtSelect = "SELECT * FROM   Court";
        public static string CaseStatusSelect = "SELECT * FROM   CaseStatus";
        public static string PhoneTypeSelect = "SELECT * FROM   PhoneType";
        public static string LawyerCourtSelect = "SELECT * FROM   LawyerCourt";
        public static string LawyerCitySelect = "SELECT * FROM   LawyerCity";
        public static string PictureSelect = "SELECT * FROM   Picture";
        public static string LegalFormSelect = "SELECT * FROM   LegalForm";
        public static string NewsSelect = "SELECT * FROM   News";
        public static string NewsLetterSubscriptionSelect = "SELECT * FROM   NewsLetterSubscription";
        public static string CountrySelect = "SELECT * FROM   Country";
        public static string ProvinceSelect = "SELECT * FROM   Province";
        public static string LawyerToDoListSelect = "SELECT * FROM   LawyerToDoList";
        public static string AddressSelect = "SELECT * FROM   Address";
        public static string CaseHearingHistorySelect = "SELECT * FROM   CaseHearingHistory";
        public static string CasePaymentSelect = "SELECT * FROM   CasePayment";
        public static string LawyerSelect = "SELECT * FROM   Lawyer";
        public static string LawyerCaseSelect = "SELECT * FROM   LawyerCase";


    }

}

    
    //public abstract class BaseRepository
    //{
    //    private readonly string _ConnectionString;

    //    protected BaseRepository(string connectionString)
    //    {
    //        _ConnectionString = connectionString;
    //    }

    //    protected async Task<T> WithConnection<T>(Func<IDbConnection, Task<T>> getData)
    //    {
    //        try
    //        {
    //            using (var connection = new SqlConnection(_ConnectionString))
    //            {
    //                await connection.OpenAsync(); // Asynchronously open a connection to the database
    //                return await getData(connection); // Asynchronously execute getData, which has been passed in as a Func<IDBConnection, Task<T>>
    //            }
    //        }
    //        catch (TimeoutException ex)
    //        {
    //            throw new Exception(String.Format("{0}.WithConnection() experienced a SQL timeout", GetType().FullName), ex);
    //        }
    //        catch (SqlException ex)
    //        {
    //            throw new Exception(String.Format("{0}.WithConnection() experienced a SQL exception (not a timeout)", GetType().FullName), ex);
    //        }
    //    }
    //}


//public static class ConnectionString
//{
//    public static string Connection = "";// ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
//}