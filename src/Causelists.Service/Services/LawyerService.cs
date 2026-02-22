using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;
using System.Linq;
namespace Causelists.Service.Services
{
    public class LawyerService : ILawyerService
    {
        private readonly ILawyerRepository _lawyerRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IPhoneRepository _phoneRepository;
        private readonly IPictureRepository _pictureRepository;
        private readonly ICityRepository _cityRepository;
        private readonly ILawyerCityRepository _lawyerCityRepository;
        #region const
        public LawyerService(ILawyerRepository lawyerRepository,
            IEmailRepository emailRepository,
            IAddressRepository addressRepository,
            IPhoneRepository phoneRepository,
            IPictureRepository pictureRepository, ICityRepository cityRepository, ILawyerCityRepository lawyerCityRepository)
        {
            this._lawyerRepository = lawyerRepository;
            this._emailRepository = emailRepository;
            this._addressRepository = addressRepository;
            this._phoneRepository = phoneRepository;
            this._pictureRepository = pictureRepository;
            this._cityRepository = cityRepository;
            this._lawyerCityRepository = lawyerCityRepository;
        }
        #endregion

        #region lawyer methods
        public async Task<dto.RepositoryActionResult<dto.Lawyer>> DeleteLawyerAsync(int id)
        {
            try
            {
                var lawyer = await _lawyerRepository.GetByIdAsync(id);
                if (lawyer != null)
                {
                    await _lawyerRepository.DeleteAsync(id);

                    return  new dto.RepositoryActionResult<dto.Lawyer>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Lawyer>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Lawyer>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }


        public async Task<IEnumerable<dto.Lawyer>> GetLawyerAllAsync()
        {
            return await _lawyerRepository.GetAllAsync();
        }

        public async Task<dto.Lawyer> GetLawyerByIdAsync(int id)
        {
            return await _lawyerRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.LawyerShortProfile>> GetLawyersNearToExpireDate(int remainingDays)
        {
            return await _lawyerRepository.GetLawyersNearToExpireDate(@"SELECT l.LawyerId, l.IdentityUserId, l.LawyerName, u.Username ,
                        u.Email , u.ExpiryDateTime, DATEDIFF(dd, GETDATE(), u.ExpiryDateTime) 
                        as RemainingDays
                          FROM  Lawyer l 
                          INNER JOIN IdentityUser  u on l.IdentityUserId = u.Id
                          Where DATEDIFF(dd, GETDATE(), u.ExpiryDateTime) = @RemainingDays", new { RemainingDays  = remainingDays });

        }

        public async Task<IEnumerable<dto.Lawyer>> GetLawyerWhereAsync(object filters)
        {
            try
            {
                return await _lawyerRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertLawyerAsync(dto.Lawyer lawyer)
        {
            try
            {
                if (lawyer.LawyerEmail != null && !string.IsNullOrEmpty(lawyer.LawyerEmail.EmailValue))
                {
                    var emailId = await _emailRepository.InsertAsync(lawyer.LawyerEmail);
                    lawyer.LawyerEmailId = emailId;
                }
                if (lawyer.LawyerPhone != null && !string.IsNullOrEmpty(lawyer.LawyerPhone.PhoneNumber))
                {
                    var phoneId = await _phoneRepository.InsertAsync(lawyer.LawyerPhone);
                    lawyer.LawyerPhoneId = phoneId;
                }
                return await _lawyerRepository.InsertAsync(lawyer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateLawyerAsync(dto.Lawyer lawyer)
        {
            try
            {
                return await _lawyerRepository.UpdateAsync(lawyer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.LawyerProfile>> UpdateLawyerProfileAsync(dto.LawyerProfile lawyerProfile)
        {
            try
            {
                //Email
                if (lawyerProfile.LawyerEmailId.HasValue && lawyerProfile.LawyerEmailId > 0)
                {
                     await _emailRepository.UpdatePartialAsync("UPDATE Email SET EmailValue = @EmailValue  WHERE EmailId= @EmailId", 
                         new
                         {
                             EmailValue = lawyerProfile.LawyerEmail,
                             EmailId = lawyerProfile.LawyerEmailId
                         });
                }
                else
                {
                    lawyerProfile.LawyerEmailId = await _emailRepository.InsertAsync(new dto.Email {EmailValue = lawyerProfile.LawyerEmail});
                }
                //Phone
                if (lawyerProfile.LawyerPhoneId.HasValue && lawyerProfile.LawyerPhoneId > 0)
                {
                    await _phoneRepository.UpdatePartialAsync("UPDATE Phone SET PhoneNumber = @PhoneNumber, PhoneTypeId= @PhoneTypeId WHERE PhoneId = @PhoneId",
                        new
                        {
                            PhoneNumber= lawyerProfile.LawyerPhone,
                            PhoneTypeId=1 ,
                            PhoneId = lawyerProfile.LawyerPhoneId
                        });
                }
                else
                {
                    lawyerProfile.LawyerPhoneId =  await _phoneRepository.InsertAsync(new dto.Phone { PhoneNumber = lawyerProfile.LawyerPhone, PhoneTypeId= 1});
                }

                //Address

                if (lawyerProfile.LawyerAddressId.HasValue && lawyerProfile.LawyerAddressId > 0)
                {

                   await  _addressRepository.UpdatePartialAsync("UPDATE Address SET AddressCompleteDetail = @AddressCompleteDetail, AddressSpecialInfo = @AddressSpecialInfo Where AddressId = @AddressId",
                       new
                       {
                           AddressCompleteDetail = lawyerProfile.LawyerAddress.AddressCompleteDetail ,
                           AddressSpecialInfo = lawyerProfile.LawyerAddress.AddressSpecialInfo,
                           AddressId = lawyerProfile.LawyerAddressId
                       });
                }
                else
                {
                    lawyerProfile.LawyerAddressId = await _addressRepository.InsertAsync(lawyerProfile.LawyerAddress);
                }

                //City          
                if(lawyerProfile.SelectedLawyerCity.Count() > 0)
                {
                   await  _lawyerCityRepository.DeleteQueryAsync("DELETE FROM LawyerCity WHERE LawyerId =@LawyerId", new { LawyerId= lawyerProfile.LawyerId});
                    var toInsert = new List<dto.LawyerCity>();
                    foreach (var item in lawyerProfile.SelectedLawyerCity)
                    {
                        toInsert.Add(new dto.LawyerCity {  CityId = int.Parse( item.value), LawyerId= lawyerProfile.LawyerId });
                    }
                    await _lawyerCityRepository.InsertAsync(toInsert);
                }
                //Lawyer 
                var @sql = @"UPDATE Lawyer SET 
                            LawyerName = @LawyerName, 
                            LawyerQualifications=@LawyerQualifications,
                            LawyerServices = @LawyerServices, 
                            LawyerExperience = @LawyerExperience,
                            LawyerAddressId = @LawyerAddressId, 
                            LawyerEmailId = @LawyerEmailId,
                            LawyerPhoneId = @LawyerPhoneId, 
                            LawyerFBUrl = @LawyerFBUrl, 
                            LawyerTwitter = @LawyerTwitter WHERE LawyerId =@LawyerId";
                var updateResult =  await _lawyerRepository.UpdateLawyerPartial(sql, new
                {
                    LawyerName = lawyerProfile.LawyerName,
                    LawyerQualifications = lawyerProfile.LawyerQualifications,
                    LawyerServices = lawyerProfile.LawyerServices,
                    LawyerExperience = lawyerProfile.LawyerExperience,
                    LawyerAddressId = lawyerProfile.LawyerAddressId,
                    LawyerEmailId = lawyerProfile.LawyerEmailId,
                    LawyerPhoneId = lawyerProfile.LawyerPhoneId,
                    LawyerFBUrl = lawyerProfile.LawyerFBUrl,
                    LawyerTwitter = lawyerProfile.LawyerTwitter,
                    LawyerId = lawyerProfile.LawyerId
                });
                if(updateResult > 0)
                {
                    return new dto.RepositoryActionResult<dto.LawyerProfile>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.LawyerProfile>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.LawyerProfile>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }
        public async Task<IEnumerable<dto.Lawyer>> SearchLawyer(string city)
        {
            try
            {
                return await this._lawyerRepository.SearchLawyer(city);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region profile
        public async Task<dto.LawyerProfile> GetLawyerProfileAsync(int identityUserId)
        {
            try
            {
                var result = await _lawyerRepository.GetLawyerProfile(" WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = identityUserId });
                if(result== null)
                {
                    return null;
                }
                var profileInfo = result?.FirstOrDefault();
                
                //set picture, address, email, phone etc
                
                //TODO: insert picture in folder. becuase of error in andriod app
                //if(profileInfo.LawyerProfilePictureId.HasValue && profileInfo.LawyerProfilePictureId.Value > 0)
                //{
                //   var profilePictureBinary =  await _pictureRepository.GetByIdAsync(profileInfo.LawyerProfilePictureId.Value);
                //    profileInfo.LawyerProfilePictureUrl = string.Format("data:{0};base64,{1}", profilePictureBinary.PictureMimeType,  System.Convert.ToBase64String(profilePictureBinary.PicturePictureBinary));
                //}

                if (profileInfo.LawyerEmailId.HasValue && profileInfo.LawyerEmailId.Value> 0)
                {
                  var email =  await  _emailRepository.GetByIdAsync(profileInfo.LawyerEmailId.Value);
                    profileInfo.LawyerEmail = email.EmailValue;
                }
                if(profileInfo.LawyerPhoneId.HasValue && profileInfo.LawyerPhoneId.Value > 0)
                {
                    var phone = await _phoneRepository.GetByIdAsync(profileInfo.LawyerPhoneId.Value);
                    profileInfo.LawyerPhone = phone.PhoneNumber;
                }
                if(profileInfo.LawyerAddressId.HasValue && profileInfo.LawyerAddressId.Value > 0 )
                {
                    var address = await _addressRepository.GetByIdAsync(profileInfo.LawyerAddressId.Value);
                    profileInfo.LawyerAddress.AddressCompleteDetail = address.AddressCompleteDetail;
                    profileInfo.LawyerAddress.AddressSpecialInfo = address.AddressSpecialInfo;
                    profileInfo.LawyerAddress.AddressCityId = address.AddressCityId;
                }
                else
                {
                    profileInfo.LawyerAddress.AddressCompleteDetail = string.Empty;
                    profileInfo.LawyerAddress.AddressSpecialInfo = string.Empty;
                }
                var availableCity = await _cityRepository.GetAllAsync();

                var selectedLawyerCity = await this._lawyerCityRepository.GetWhereAsync("Where LawyerId = @LawyerId", new { LawyerId  = identityUserId });
                if (availableCity.Count()  > 0)
                {
                    var availableCitySelect = availableCity.Select(a => new dto.SelectItem() { Label = a.CityName, value = a.CityId.ToString() }).ToList(); ;
                    profileInfo.AvailableCity.AddRange(availableCitySelect);
                }

                if (selectedLawyerCity.Count() > 0)
                {
                    var lawyerCity = availableCity.Where(x => selectedLawyerCity.Any(c => c.CityId == x.CityId)).ToList();
                    profileInfo.SelectedLawyerCity.AddRange(lawyerCity.Select(a => new dto.SelectItem() { Label = a.CityName, value = a.CityId.ToString() }).ToList());
                }
                //set City
                return profileInfo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int> InsertOrUpdateLawyerProfilePictureAsync(dto.Picture profilePicture, int identityUserId)
        {
            try
            {
                var lawyerProfileList = await _lawyerRepository.GetLawyerProfile(" WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = identityUserId });
                var lawyerProfile = lawyerProfileList.FirstOrDefault();
                int? retVal = 0;
                if (lawyerProfile.LawyerProfilePictureId.HasValue && lawyerProfile.LawyerProfilePictureId > 0)
                {
                    profilePicture.PictureId = lawyerProfile.LawyerProfilePictureId.Value;
                    //only update the picture
                    retVal = await this._pictureRepository.UpdateAsync(profilePicture);
                }
                else
                {
                    retVal = await this._pictureRepository.InsertAsync(profilePicture);
                    if (retVal.HasValue)
                    {
                        profilePicture.PictureId = retVal.Value;
                       await _lawyerRepository.UpdateLawyerPartial("UPDATE Lawyer SET LawyerProfilePictureId = @LawyerProfilePictureId WHERE LawyerId = @LawyerId",
                       new { LawyerProfilePictureId = retVal.Value, LawyerId = lawyerProfile.LawyerId });
                    }
                }
                return profilePicture.PictureId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
