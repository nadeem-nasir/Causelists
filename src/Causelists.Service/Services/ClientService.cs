using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;
using System.Linq;
using Causelists.Common;

namespace Causelists.Service.Services
{
    public class ClientService : ServiceBase, IClientService
    {

        private readonly IClientRepository _clientRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IPhoneRepository _phoneRepository;
        private readonly ILawyerClientRepository _lawyerClientRepository;
        private readonly IClientDepartmentRepository _clientDepartmentRepository;
        #region const
        public ClientService(IClientRepository clientRepository,
            IEmailRepository emailRepository,
            IAddressRepository addressRepository,
            IPhoneRepository phoneRepository,
            ILawyerClientRepository lawyerClientRepository,
            IClientDepartmentRepository clientDepartmentRepository)
        {
            this._clientRepository = clientRepository;
            this._emailRepository = emailRepository;
            this._addressRepository = addressRepository;
            this._phoneRepository = phoneRepository;
            this._lawyerClientRepository = lawyerClientRepository;
            this._clientDepartmentRepository = clientDepartmentRepository;
        }
        #endregion

        #region lawyer methods
        public async Task<dto.RepositoryActionResult<dto.Client>> DeleteClientAsync(int id)
        {
            try
            {

                var result = await _clientRepository.DeleteAsync(id);
                if (result > 0)
                {
                    return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }
        public async Task<IEnumerable<dto.ClientsWithPendingAmounts>> GetClientsWithPendingAmounts(int Id)
        {
            return await _clientRepository.GetClientsWithPendingAmounts(Id);
        }
        public async Task<IEnumerable<dto.Client>> GetClientAllAsync(int lawyerId)
        {
            return await _clientRepository.GetAllAsync(lawyerId);
        }

        public async Task<dto.Client> GetClientByIdAsync(int id)
        {
            return await _clientRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Client>> GetAllAsync(int clientTypeId, int lawyerId)
        {
            return await _clientRepository.GetAllAsync(clientTypeId, lawyerId);
        }

        public async Task<IEnumerable<dto.Client>> GetClientWhereAsync(object filters)
        {
            try
            {
                return await _clientRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Client> GetClientByUserIdAsync(int userId)
        {
            try
            {
                var result = await _clientRepository.GetWhereAsync("WHERE IdentityUserId = @IdentityUserId ", new { IdentityUserId = userId });
                if (result != null)
                {
                    return result.FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<IEnumerable<dto.ClientDepartment>> GetClientDepartmentByClientIdAsync(int clientId)
        {
            return await _clientDepartmentRepository.GetWhereAsync("WHERE ClientId = @ClientId", new { ClientId = clientId });
        }



        //ClientDepartmentByClientId
        public async Task<int?> InsertClientAsync(dto.Client client)
        {
            try
            {
                //dulicate email, phone bug fixed
                if (client.ClientAddress != null)
                {
                    int? addressId = await _addressRepository.InsertAsync(client.ClientAddress);
                    client.ClientAddress.AddressId = addressId.Value;
                    client.ClientAddressId = addressId.Value;
                }
                if (client.ClientEmail != null && !string.IsNullOrEmpty(client.ClientEmail.EmailValue))
                {
                    var emailId = await _emailRepository.InsertAsync(client.ClientEmail);
                    client.ClientEmail.EmailId = emailId.Value;
                    client.ClientEmailId = emailId.Value;
                }
                if (client.ClientPhone != null && !string.IsNullOrEmpty(client.ClientPhone.PhoneNumber))
                {
                    var phoneId = await _phoneRepository.InsertAsync(client.ClientPhone);
                    client.ClientPhone.PhoneId = phoneId.Value;
                    client.ClientPhoneId = phoneId.Value;
                }
                //phone2
                if (client.ClientPhone2 != null && !string.IsNullOrEmpty(client.ClientPhone2.PhoneNumber))
                {
                    var phoneId = await _phoneRepository.InsertAsync(client.ClientPhone2);
                    client.ClientPhone2.PhoneId = phoneId.Value;
                    client.ClientPhoneId2 = phoneId.Value;
                }
                //end phone2
                var clientId = await _clientRepository.InsertAsync(client);
                //  if (client.ClientTypeId == (int)ClientsType.PrivateClients)
                if (client.IdentityUserId == null)
                {
                    var result = await _lawyerClientRepository.InsertAsync(new dto.LawyerClient { LawyerId = client.LawyerId, ClientId = clientId.Value });
                    if (client.ClientDepartment.Count > 0)
                    {
                        foreach (var dep in client.ClientDepartment)
                        {
                            dep.ClientId = clientId.Value;
                        }
                        await this._clientDepartmentRepository.InsertAsync(client.ClientDepartment);
                    }
                }
                return clientId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> InsertClientDepartmentAsync(dto.ClientDepartment clientDepartment)
        {
            try
            {
                return await _clientDepartmentRepository.InsertAsync(clientDepartment);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.Client>> UpdateClientAsync(dto.Client client)
        {
            try
            {
                var toUpdate = await _clientRepository.GetByIdAsync(client.ClientId);

                if (toUpdate == null)
                {
                    return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.NotFound);
                }
                toUpdate.ClientName = client.ClientName;
                toUpdate.ClientDescriptions = client.ClientDescriptions;
                toUpdate.ClientTypeId = client.ClientTypeId;
                if (client.ClientEmail != null)
                {
                    if (toUpdate.ClientEmailId.HasValue && toUpdate.ClientEmailId > 0)
                    {
                        client.ClientEmail.EmailId = toUpdate.ClientEmailId.Value;
                        client.ClientEmailId = toUpdate.ClientEmailId.Value;
                        await _emailRepository.UpdateAsync(client.ClientEmail);
                    }
                    else
                    {
                        toUpdate.ClientEmailId = await _emailRepository.InsertAsync(client.ClientEmail);
                    }
                }

                if (client.ClientPhone != null)
                {
                    if (toUpdate.ClientPhoneId.HasValue && toUpdate.ClientPhoneId > 0)
                    {
                        client.ClientPhone.PhoneId = toUpdate.ClientPhone.PhoneId;
                        client.ClientPhoneId = toUpdate.ClientPhone.PhoneId;
                        await _phoneRepository.UpdateAsync(client.ClientPhone);
                    }
                    else
                    {
                        toUpdate.ClientPhoneId = await _phoneRepository.InsertAsync(client.ClientPhone);
                    }
                }

                //phone2
                if (client.ClientPhone2 != null)
                {
                    if (toUpdate.ClientPhoneId2.HasValue && toUpdate.ClientPhoneId2 > 0)
                    {
                        client.ClientPhone2.PhoneId = toUpdate.ClientPhone2.PhoneId;
                        client.ClientPhoneId2 = toUpdate.ClientPhone2.PhoneId;
                        await _phoneRepository.UpdateAsync(client.ClientPhone2);
                    }
                    else
                    {
                        toUpdate.ClientPhoneId2 = await _phoneRepository.InsertAsync(client.ClientPhone2);
                    }
                }
                //end phone2
                if (client.ClientAddress != null)
                {

                    if (toUpdate.ClientAddressId.HasValue && toUpdate.ClientAddressId.Value > 0)
                    {
                        client.ClientAddressId = toUpdate.ClientAddressId;
                        await _addressRepository.UpdateAsync(client.ClientAddress);
                    }
                    else
                    {
                        toUpdate.ClientAddressId = await _addressRepository.InsertAsync(client.ClientAddress);
                    }
                }

                var result = await _clientRepository.UpdateAsync(toUpdate);
                if (client.ClientDepartment.Count > 0)
                {
                    var newDep = client.ClientDepartment.Where(d => d.ClientDepartmentId <= 0).ToList();
                    var toUpdateDep = client.ClientDepartment.Where(d => d.ClientDepartmentId > 0).ToList();

                    if (newDep.Count() > 0)
                    {
                        foreach (var dep in newDep)
                        {
                            dep.ClientId = client.ClientId;

                        }
                        await this._clientDepartmentRepository.InsertAsync(newDep.ToList());
                    }
                    if (toUpdateDep.Count() > 0)
                    {
                        foreach (var dep in toUpdateDep)
                        {
                            dep.ClientId = client.ClientId;
                        }
                        await this._clientDepartmentRepository.UpdateAsync(toUpdateDep.ToList());
                    }
                }
                //update or insert department
                //Todo delete the department??
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Client>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Client>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _clientRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.Client>> GetListPagedAsync(int lawyerId, int pageNumber, int pageSize)
        {
            try
            {
                return await _clientRepository.GetListPagedAsync(lawyerId, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<dto.Client> GetclientByPhoneNumberAsync(int lawyerId, string phoneNumber1, string phoneNumber2)
        {
            try
            {
                return await _clientRepository.GetclientByPhoneNumberAsync(lawyerId, phoneNumber1, phoneNumber2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<dto.Client> GetclientDepartmentByPhoneNumberAsync(int lawyerId, int clientId, string phoneNumber1, string phoneNumber2)
        {
            try
            {
                return await _clientRepository.GetclientDepartmentByPhoneNumberAsync(lawyerId, clientId, phoneNumber1, phoneNumber2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
